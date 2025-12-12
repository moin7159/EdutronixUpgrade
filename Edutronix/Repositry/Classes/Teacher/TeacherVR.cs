using DataAccess.MSSQL_Data;
using DataModel.DTO.Request.VR;
using DataModel.DTO.Response.VR;
using DataModel.Model.User;
using DataModel.Model.VRDevice;
using Edutronix.Repositry.Interface.Teacher;
using Edutronix.SignalR;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace Edutronix.Repositry.Classes.Teacher
{
    public class TeacherVR : ITeacherVR
    {
        private readonly ApplicationDbContext _db;
        protected DataReturn _data;
        private static TimeZoneInfo INDIAN_ZONE = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
        string date = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, INDIAN_ZONE).ToString("dd/M/yyyy");
        string time = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, INDIAN_ZONE).ToString("hh:mm tt");
        private readonly IHubContext<VRMessage> _hub;
        protected SignalrMessage _message;
        public TeacherVR(ApplicationDbContext db, IHubContext<VRMessage> hub)
        {
            _db = db;
            _hub = hub;
            this._data = new();
            this._message = new();
        }
        public async Task<DataReturn> vrList(Guid id)
        {
            try
            {
                var vrList = await (from vr in _db.device_Masters
                                    join sch in _db.school_Masters on vr.SCHOOL_ID equals sch.SCHOOL_ID
                                    join teach in _db.teacher_Masters on sch.SCHOOL_ID equals teach.SCHOOL_ID
                                    where teach.LOGIN_ID == id && teach.VRMode == true
                                    select new VRListDTO
                                    {
                                        UniqueId = vr.UniqueId,
                                        UserName = vr.UserName,
                                        SchoolName = sch.SchoolName,
                                        Name = vr.Name,
                                        Status = vr.Status,
                                        LastSeen = vr.LastSeen,
                                        IsAssigned = vr.IsAssigned,
                                        IsOnline = vr.IsOnline,
                                    }).OrderBy(m => m.IsOnline).ThenBy(m => m.UserName).ToListAsync();

                if (vrList == null || !vrList.Any())
                {
                    _data.IsSuccess = false;
                    _data.Message = "Student Not Found";
                    _data.Result = null;
                    return _data;
                }

                _data.IsSuccess = true;
                _data.Message = "Success.";
                _data.Result = vrList;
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

        public async Task<DataReturn> createGroup(Guid id)
        {
            try
            {
                VRGroup vRGroup = await _db.VRGroups.Where(m => m.CreatedByTEACHER_ID == id && m.IsActive == true).FirstOrDefaultAsync();

                if (vRGroup != null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Active Group is Allready Exist for this Teacher";
                    _data.Result = null;
                    return _data;
                }
                vRGroup = new();
                vRGroup.CreatedByTEACHER_ID = id;
                vRGroup.StartDate = date;
                vRGroup.StartTime = time;
                vRGroup.EndTDate = "0";
                vRGroup.EndTime = "0";
                vRGroup.IsActive = true;

                _db.VRGroups.Add(vRGroup);
                await _db.SaveChangesAsync();

                _data.IsSuccess = true;
                _data.Message = "Group Created";
                _data.Result = new { GroupId = vRGroup.GroupId };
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
        public async Task<bool> vrMode(Guid id)
        {
            return await _db.teacher_Masters.Where(m => m.LOGIN_ID == id).Select(m => m.VRMode).FirstOrDefaultAsync();
        }

        public async Task<DataReturn> vrAssign(VrAssignReqDTO vrAssignReqDTO)
        {
            try
            {
                var vrSession = await (
                                    from teach in _db.teacher_Masters
                                    where teach.LOGIN_ID == vrAssignReqDTO.TEACHER_ID && teach.VRMode == true

                                    join device in _db.device_Masters
                                        .Where(d => d.UniqueId == vrAssignReqDTO.UniqueId && d.IsAssigned == false && d.IsOnline == true)
                                        on teach.SCHOOL_ID equals device.SCHOOL_ID
                                        into deviceGroup
                                    from device in deviceGroup.DefaultIfEmpty()

                                    join stud in _db.student_Masters
                                        .Where(s => s.LOGIN_ID == vrAssignReqDTO.STUDENT_ID)
                                        on teach.SCHOOL_ID equals stud.SCHOOL_ID
                                        into studGroup
                                    from stud in studGroup.DefaultIfEmpty()

                                    join session in _db.VRSessions
                                        .Where(s => s.IsActive == true)
                                        on stud.LOGIN_ID equals session.STUDENT_ID
                                        into sessionGroup
                                    from session in sessionGroup.DefaultIfEmpty()

                                    join grp in _db.VRGroups
                                        .Where(g => g.GroupId == vrAssignReqDTO.GroupId)
                                        on 1 equals 1 // dummy key since not related directly
                                        into grpGroup
                                    from grp in grpGroup.DefaultIfEmpty()

                                    select new
                                    {
                                        teach,
                                        device,
                                        stud,
                                        session,
                                        grp
                                    }
                                ).FirstOrDefaultAsync();

                // Null and validity checks
                if (vrSession == null || vrSession.teach == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Teacher's VR mode disabled or not found.";
                    _data.Result = null;
                    return _data;
                }
                if (vrSession.device == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "VR Offline, Already Assigned, or Invalid VR ID.";
                    _data.Result = null;
                    return _data;
                }
                if (vrSession.stud == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Invalid Student ID.";
                    _data.Result = null;
                    return _data;
                }
                if (vrSession.session != null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Student already has an active session.";
                    _data.Result = null;
                    return _data;
                }
                if (vrSession.grp == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Invalid Group.";
                    _data.Result = null;
                    return _data;
                }


                VRSession addSession = new VRSession();

                addSession.DeviceId = vrSession.device.DeviceId;
                addSession.STUDENT_ID = vrAssignReqDTO.STUDENT_ID;
                addSession.TEACHER_ID = vrAssignReqDTO.TEACHER_ID;
                addSession.StartDate = date;
                addSession.StartTime = time;
                addSession.EndTDate = "0";
                addSession.EndTime = "0";
                addSession.IsActive = true;
                addSession.VRGroups.Add(vrSession.grp);

                await _db.VRSessions.AddAsync(addSession);


                vrSession.device.IsAssigned = true;

                _db.device_Masters.Attach(vrSession.device);
                _db.Entry(vrSession.device).Property(m => m.IsAssigned).IsModified = true;

                await _db.SaveChangesAsync();

                _message.Code = 100;
                _message.Action = "DISPLAY";
                _message.From = "SERVER";
                _message.Message = $"Welcome: {vrSession.stud.FirstName} {vrSession.stud.SurName}";
                _message.Data = "";


                await _hub.Clients.Client(vrSession.device.ClientId).SendAsync("ReceiveMessage", _message);

                _data.IsSuccess = true;
                _data.Message = "VR Device Assigned to Student";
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

        public async Task<DataReturn> listGroup(Guid id)
        {
            try
            {
                var myGroup = await (from grp in _db.VRGroups
                                     where grp.CreatedByTEACHER_ID == id && grp.IsActive == true
                                     select new GroupRespDTO
                                     {
                                         GroupId = grp.GroupId,
                                         CreatedByTEACHER_ID = grp.CreatedByTEACHER_ID,
                                         StartDate = grp.StartDate,
                                         StartTime = grp.StartTime,
                                         Sessions = grp.VRSessions.Where(m => m.IsActive == true).Select(s => new SessionRespDTO
                                         {
                                             SessionId = s.SessionId,
                                             STUDENT_ID = s.STUDENT_ID,
                                             StudentName = _db.student_Masters.Where(m => m.LOGIN_ID == s.STUDENT_ID).Select(m => m.FirstName + " " + m.SurName).FirstOrDefault(),
                                             DeviceId = _db.device_Masters.Where(m => m.DeviceId == s.DeviceId).Select(m => m.UniqueId).FirstOrDefault(),
                                             StartDate = s.StartDate,
                                             StartTime = s.StartTime,
                                         }).ToList()
                                     }
                                ).ToListAsync();

                if (myGroup == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Group is Not Exist for this Teacher";
                    _data.Result = null;
                    return _data;
                }

                _data.IsSuccess = true;
                _data.Message = "Success.";
                _data.Result = myGroup;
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
