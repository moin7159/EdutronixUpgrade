using DataAccess.MSSQL_Data;
using DataModel.DTO.Request.RFID;
using DataModel.DTO.Request.User;
using DataModel.DTO.Response.Admin;
using DataModel.Model.RFID;
using DataModel.Model.User;
using Edutronix.Helper;
using Edutronix.Repositry.Interface.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Edutronix.Repositry.Classes.User
{
    public class RFIDUser : IRFIDUser
    {
        private readonly ApplicationDbContext _db;
        private string secretKey;
        private static TimeZoneInfo INDIAN_ZONE = TimeZoneHelper.IndianZone;
        private const int DuplicateSecondsThreshold = 60;
        public RFIDUser(ApplicationDbContext db, IConfiguration configuration)
        {
            _db = db;
            secretKey = configuration.GetValue<string>("ApiSettings:Secret");
        }

        public async Task<DataReturn> rfidSend(SendRFIDReqDTO sendRFIDReqDTO)
        {
            var _data = new DataReturn();
            var scanTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, INDIAN_ZONE);


            try
            {
                //var card = await _db.rfids.Include(c => c.LOGIN_ID).FirstOrDefaultAsync(c => c.RF_ID == sendRFIDReqDTO.RF_ID);

                var card = await _db.rfids.FirstOrDefaultAsync(c => c.RF_ID == sendRFIDReqDTO.RF_ID);
                if (card == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Invalid RFID";
                    _data.Result = null;
                    return _data;
                }

                var rfidDevice = await _db.rfidDevices.FirstOrDefaultAsync(d => d.ClientId == sendRFIDReqDTO.ClientId);

                var myEmployee = await (from u in _db.user_Logins
                                        join e in _db.employees on u.LOGIN_ID equals e.LOGIN_ID
                                        where u.LOGIN_ID == card.LOGIN_ID
                                        select new EmployeeProfileDTO()
                                        {
                                            LOGIN_ID = u.LOGIN_ID,
                                            USER_ID = u.USER_ID,
                                            FirstName = e.FirstName,
                                            MiddleName = e.MiddleName,
                                            SurName = e.SurName,
                                            Gender = e.Gender,
                                            Address = e.Address,
                                            City = e.City,
                                            State = e.State,
                                            Pin = e.Pin,
                                            Contact = u.CONTACT,
                                            Email = u.EMAIL,
                                            DOB = e.DOB,
                                            Designation = e.Designation,
                                            Status = e.Status,
                                            Photo = e.Photo

                                        }
                                      ).FirstOrDefaultAsync();

                var lastScan = await _db.rFIDLogs
                               .Where(x => x.LOGIN_ID == card.LOGIN_ID)
                               .OrderByDescending(x => x.ScanTime)
                               .FirstOrDefaultAsync();

                if (lastScan != null &&
                    (scanTime - lastScan.ScanTime).TotalSeconds < DuplicateSecondsThreshold)
                {
                    // Ignore noise, but we still return current status
                    var state = await GetCurrentStateAsync(card.LOGIN_ID);

                    _data.IsSuccess = false;
                    _data.Message = "Duplicate Scan: " + state + " || " + myEmployee.FirstName + " " + myEmployee.SurName;
                    _data.Result = null;
                    return _data;

                }

                var log = new RFIDLogs
                {
                    LOGIN_ID = myEmployee.LOGIN_ID,
                    UserRFID = card.Id,
                    DeviceId = rfidDevice.DeviceId,
                    ScanTime = scanTime
                };
                _db.rFIDLogs.Add(log);
                await _db.SaveChangesAsync();

                var openSession = await _db.attendanceSessions
                                .Where(s => s.LOGIN_ID == myEmployee.LOGIN_ID && s.OutTime == null)
                                .OrderByDescending(s => s.InTime)
                                .FirstOrDefaultAsync();

                string action;

                if (openSession == null)
                {
                    // No open session → this is IN
                    var session = new AttendanceSession
                    {
                        LOGIN_ID = myEmployee.LOGIN_ID,
                        InTime = scanTime,
                        OutTime = null,
                        DurationMinutes = null
                    };
                    _db.attendanceSessions.Add(session);
                    action = "In";
                }
                else
                {
                    // There is an open session → this is OUT
                    if (scanTime <= openSession.InTime)
                    {
                        // invalid/out-of-order time, ignore
                        action = "OutIgnoredInvalidTime";
                    }
                    else
                    {
                        openSession.OutTime = scanTime;
                        openSession.DurationMinutes =
                            (int)(scanTime - openSession.InTime).TotalMinutes;
                        action = "Out";
                    }
                }

                await _db.SaveChangesAsync();


                var date = DateOnly.FromDateTime(scanTime); // based on server's UTC or convert to local
                await UpdateDailySummaryAsync(myEmployee.LOGIN_ID, date);

                // 6. Return info
                var currentState = await GetCurrentStateAsync(myEmployee.LOGIN_ID);

                _data.IsSuccess = true;
                _data.Message = "Status: " + currentState + " Action:" + action + " || " + myEmployee.FirstName + " " + myEmployee.SurName;
                _data.Result = null;
                return _data;


            }
            catch (Exception ex)
            {
                _data.IsSuccess = false;
                _data.Message = "Server Error." + ex.Message;
                _data.Result = null;
                return _data;
            }
        }

        private async Task<string> GetCurrentStateAsync(Guid employeeId)
        {
            var openSession = await _db.attendanceSessions
                .AnyAsync(s => s.LOGIN_ID == employeeId && s.OutTime == null);

            return openSession ? "IN" : "OUT";
        }

        private async Task UpdateDailySummaryAsync(Guid employeeId, DateOnly date)
        {
            var dayStart = date.ToDateTime(TimeOnly.MinValue);
            var dayEnd = date.ToDateTime(TimeOnly.MaxValue);

            var sessions = await _db.attendanceSessions
                .Where(s => s.LOGIN_ID == employeeId &&
                            s.InTime >= dayStart &&
                            s.InTime <= dayEnd)
                .ToListAsync();

            if (!sessions.Any())
            {
                // Upsert as Absent
                var absent = await _db.dailyAttendances
                    .FirstOrDefaultAsync(x => x.LOGIN_ID == employeeId && x.AttendanceDate == date);

                if (absent == null)
                {
                    _db.dailyAttendances.Add(new DailyAttendance
                    {
                        LOGIN_ID = employeeId,
                        AttendanceDate = date,
                        FirstInTime = null,
                        LastOutTime = null,
                        TotalMinutes = 0,
                        Status = "Absent"
                    });
                    await _db.SaveChangesAsync();
                }

                return;
            }

            var firstIn = sessions.Min(s => s.InTime);
            var lastOut = sessions
                .Where(s => s.OutTime != null)
                .Select(s => s.OutTime!.Value)
                .DefaultIfEmpty(firstIn)
                .Max();

            var totalMinutes = sessions
                .Where(s => s.OutTime != null)
                .Sum(s => s.DurationMinutes ?? (int)(s.OutTime!.Value - s.InTime).TotalMinutes);

            var status = GetStatusFromMinutes(totalMinutes);

            var summary = await _db.dailyAttendances
                .FirstOrDefaultAsync(x => x.LOGIN_ID == employeeId && x.AttendanceDate == date);

            if (summary == null)
            {
                summary = new DailyAttendance
                {
                    LOGIN_ID = employeeId,
                    AttendanceDate = date
                };
                _db.dailyAttendances.Add(summary);
            }

            summary.FirstInTime = firstIn;
            summary.LastOutTime = lastOut;
            summary.TotalMinutes = totalMinutes;
            summary.Status = status;

            await _db.SaveChangesAsync();
        }

        // Your business rules here
        private string GetStatusFromMinutes(int totalMinutes)
        {
            if (totalMinutes <= 0)
                return "Absent";

            if (totalMinutes < 4 * 60)
                return "ShortDay";   // < 4 hours

            if (totalMinutes < 8 * 60)
                return "HalfDay";    // 4–8 hours

            return "Present";        // >= 8 hours
        }


        public async Task<DataReturn> addRFID(Guid LoginId, AddRFIDReqDTO addRFIDReqDTO)
        {
            var _data = new DataReturn();
            try
            {
                var user = await _db.user_Logins.Where(m => m.LOGIN_ID == addRFIDReqDTO.LOGIN_ID).FirstOrDefaultAsync();
                if (user == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "User not exist.";
                    _data.Result = null;
                    return _data;
                }

                var rfid = await _db.rfids.Where(m => m.LOGIN_ID == addRFIDReqDTO.LOGIN_ID).FirstOrDefaultAsync();
                if (rfid != null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "RFID for User exist.";
                    _data.Result = null;
                    return _data;
                }

                DataModel.Model.User.RFIDUser newrfid = new DataModel.Model.User.RFIDUser();

                newrfid.LOGIN_ID = addRFIDReqDTO.LOGIN_ID;
                newrfid.USER_ID = user.USER_ID;
                newrfid.RF_ID = "NEW";
                newrfid.Access_level = addRFIDReqDTO.Access_level;
                newrfid.AddedBy = LoginId;
                newrfid.Status = "NOTACTIVE";
                await _db.rfids.AddAsync(newrfid);
                await _db.SaveChangesAsync();



                _data.IsSuccess = true;
                _data.Message = "Success.";
                _data.Result = null;
                return _data;
            }
            catch (Exception ex)
            {
                _data.IsSuccess = false;
                _data.Message = "Server Error." + ex.Message;
                _data.Result = null;
                return _data;
            }
        }

        public async Task<DataReturn> rfidLogin(RFIDLoginReqDTO rFIDLoginReqDTO)
        {
            var _data = new DataReturn();

            try
            {
                var check = await _db.rfidDevices.FirstOrDefaultAsync(m => m.UserName == rFIDLoginReqDTO.UserName && m.Password == rFIDLoginReqDTO.Password);

                if (check == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "RFID Device Not Found";
                    _data.Result = null;
                    return _data;
                }
                else
                {
                    var tokenHandler = new JwtSecurityTokenHandler();
                    var key = Encoding.ASCII.GetBytes(secretKey);

                    var tokenDescriptor = new SecurityTokenDescriptor
                    {
                        Subject = new ClaimsIdentity(new Claim[]
                        {
                    new Claim("UniqueID", check.UniqueID.ToString()),
                    new Claim(ClaimTypes.Role, "RFIDDEVICE"),
                    new Claim("USER_ID", check.UserName.ToString()),
                    new Claim("ClientId", check.ClientId.ToString()),
                        }),
                        Expires = DateTime.UtcNow.AddDays(7),
                        SigningCredentials = new(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
                    };

                    var token = tokenHandler.CreateToken(tokenDescriptor);
                    var myToken = tokenHandler.WriteToken(token);



                    _data.IsSuccess = true;
                    _data.Message = "Success.";
                    _data.Result = myToken;
                    return _data;
                }
            }
            catch (Exception ex)
            {
                _data.IsSuccess = false;
                _data.Message = "Server Error." + ex.Message;
                _data.Result = null;
                return _data;
            }


        }

        public async Task<DataReturn> assignRFID(AssignRFIDReqDTO assignRFIDReqDTO)
        {
            var _data = new DataReturn();
            try
            {

                var user = await _db.rfids.Where(m => m.USER_ID == assignRFIDReqDTO.USER_ID).FirstOrDefaultAsync();
                if (user == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Usr Nt Fnd";
                    _data.Result = null;
                    return _data;
                }
                var newRFID = await _db.rfids.Where(m => m.RF_ID == assignRFIDReqDTO.RF_ID).FirstOrDefaultAsync();
                if (newRFID != null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "RFID Used.";
                    _data.Result = null;
                    return _data;
                }
                var clientIDchq = await _db.rfidDevices.Where(m => m.ClientId == assignRFIDReqDTO.ClientId).FirstOrDefaultAsync();
                if (clientIDchq == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Device Invalid";
                    _data.Result = null;
                    return _data;
                }

                DataModel.Model.User.RFIDUser newrfid = new DataModel.Model.User.RFIDUser();

                user.RF_ID = assignRFIDReqDTO.RF_ID;
                user.Status = "ACTIVE";
                _db.Entry(user).State = EntityState.Modified;
                await _db.SaveChangesAsync();

                _data.IsSuccess = true;
                _data.Message = "RFID added to USER" + user.USER_ID;
                _data.Result = null;
                return _data;
            }
            catch (Exception ex)
            {
                _data.IsSuccess = false;
                _data.Message = "Server Error." + ex.Message;
                _data.Result = null;
                return _data;
            }
        }


    }
}
