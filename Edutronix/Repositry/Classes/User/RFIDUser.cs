using DataAccess.MSSQL_Data;
using DataModel.DTO.Request.RFID;
using DataModel.DTO.Request.User;
using DataModel.Model.User;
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
        protected DataReturn _data;
        private static TimeZoneInfo INDIAN_ZONE = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

        public RFIDUser(ApplicationDbContext db, IConfiguration configuration)
        {
            _db = db;
            secretKey = configuration.GetValue<string>("ApiSettings:Secret");
            _data = new();
        }

        public async Task<DataReturn> rfidSend(SendRFIDReqDTO sendRFIDReqDTO)
        {
            try
            {
                //var response = await _db.rfids.Where(m => m.RF_ID == sendRFIDReqDTO.RF_ID).FirstOrDefaultAsync();

                var response = await (from rfid in _db.rfids
                                      where rfid.RF_ID == sendRFIDReqDTO.RF_ID
                                      from RFDevice in _db.rfidDevices
                                      where RFDevice.ClientId == sendRFIDReqDTO.ClientId && RFDevice.Enabled
                                      select new
                                      {
                                          rfid,
                                          RFDevice
                                      }).FirstOrDefaultAsync();
                if (response == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Invalid Request.";
                    _data.Result = null;
                    return _data;
                }

                if (response.rfid == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Invalid ID";
                    _data.Result = null;
                    return _data;
                }
                if (response.RFDevice == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Invalid Device";
                    _data.Result = null;
                    return _data;
                }

                _data.IsSuccess = true;
                _data.Message = "Success.";
                _data.Result = response;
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
        public async Task<DataReturn> addRFID(Guid LoginId, AddRFIDReqDTO addRFIDReqDTO)
        {
            try
            {
                var user = await _db.user_Logins.Where(m => m.LOGIN_ID == addRFIDReqDTO.LOGIN_ID).FirstOrDefaultAsync();
                if (user == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "User does not exist.";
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


    }
}
