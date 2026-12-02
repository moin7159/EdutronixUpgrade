using DataAccess.MSSQL_Data;
using DataModel.DTO.Request.VR;
using DataModel.DTO.Response.VR;
using DataModel.Model.User;
using DataModel.Model.VRDevice;
using Edutronix.Helper;
using Edutronix.Repositry.Interface.Teacher;
using Edutronix.SignalR;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;


namespace Edutronix.Repositry.Classes.Teacher
{
    public class TeacherVR : ITeacherVR
    {
        private readonly ApplicationDbContext _db;
        private static TimeZoneInfo INDIAN_ZONE = TimeZoneHelper.IndianZone;
        string date = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, INDIAN_ZONE).ToString("dd/M/yyyy");
        string time = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, INDIAN_ZONE).ToString("hh:mm tt");
        private readonly IHubContext<VRMessage> _hub;
        protected SignalrMessage _message;
        public TeacherVR(ApplicationDbContext db, IHubContext<VRMessage> hub)
        {
            _db = db;
            _hub = hub;
            this._message = new();
        }
        public async Task<DataReturn> vrList(Guid id)
        {
            var _data = new DataReturn();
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
        public async Task<DataReturn> groupHistory(Guid id)
        {
            var _data = new DataReturn();
            try
            {
                var results = await _db.VRGroups.Where(grp => grp.CreatedByTEACHER_ID == id).AsNoTracking().Select(grp => new
                {
                    GroupId = grp.GroupId,
                    GroupName = grp.GroupName,
                    StartDate = grp.StartDate,
                    StartTime = grp.StartTime,
                    EndTDate = grp.EndTDate,
                    EndTime = grp.EndTime,
                    IsActive = grp.IsActive
                }).ToListAsync();

                if (results == null || !results.Any())
                {
                    _data.IsSuccess = false;
                    _data.Message = "Group is Not Exist for this Teacher";
                    _data.Result = null;
                    return _data;
                }

                _data.IsSuccess = true;
                _data.Message = "Success.";
                _data.Result = results;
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
        public async Task<DataReturn> createGroup(VRCreateGrpReqDTO dto)
        {
            var _data = new DataReturn();
            try
            {
                VRGroup vRGroup = await _db.VRGroups.Where(m => m.CreatedByTEACHER_ID == dto.TEACHER_ID && m.IsActive == true).FirstOrDefaultAsync();

                if (vRGroup != null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Active Group is Allready Exist for this Teacher";
                    _data.Result = null;
                    return _data;
                }
                vRGroup = new();
                vRGroup.GroupName = dto.GroupName;
                vRGroup.CreatedByTEACHER_ID = dto.TEACHER_ID;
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
            var _data = new DataReturn();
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
            var _data = new DataReturn();
            try
            {

                var results = await (from grp in _db.VRGroups.Include(g => g.VRContents)
                                     where grp.CreatedByTEACHER_ID == id && grp.IsActive
                                     from s in _db.VRSessions.Where(x => x.IsActive && x.VRGroups.Any(g => g.GroupId == grp.GroupId))
                                         .DefaultIfEmpty()
                                     let student = s == null ? null : _db.student_Masters.FirstOrDefault(x => x.LOGIN_ID == s.STUDENT_ID)
                                     let device = s == null ? null : _db.device_Masters.FirstOrDefault(x => x.DeviceId == s.DeviceId)
                                     select new
                                     {
                                         grp,
                                         s,
                                         studentName = student == null ? null : string.IsNullOrEmpty(student.SurName) ? student.FirstName
                                                : student.FirstName + " " + student.SurName,
                                         deviceUniqueId = device == null ? null : device.UniqueId.ToString()
                                     }).ToListAsync();
                if (results == null || !results.Any())
                {
                    _data.IsSuccess = false;
                    _data.Message = "Group is Not Exist for this Teacher";
                    _data.Result = null;
                    return _data;
                }
                var myGroup = results.GroupBy(x => x.grp).Select(g => new GroupRespDTO
                {
                    GroupId = g.Key.GroupId,
                    GroupName = g.Key.GroupName,
                    CreatedByTEACHER_ID = g.Key.CreatedByTEACHER_ID,
                    StartDate = g.Key.StartDate,
                    StartTime = g.Key.StartTime,
                    IsActive = g.Key.IsActive,
                    VRContent = g.Key.VRContents.Select(c => new
                    {
                        ContentId = c.VRContentId,
                        Title = c.Title,
                        TypeId = c.TypeId,
                        Image = "/" + c.Image,
                        Path = "/" + c.Path
                    }).FirstOrDefault(),
                    Sessions = g.Where(x => x.s != null).Select(x => new SessionRespDTO
                    {
                        SessionId = x.s.SessionId,
                        STUDENT_ID = x.s.STUDENT_ID,
                        StudentName = x.studentName,
                        DeviceId = Guid.Parse(x.deviceUniqueId),
                        StartDate = x.s.StartDate,
                        StartTime = x.s.StartTime,
                        IsActive = x.s.IsActive,
                    }).ToList()
                }).ToList();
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
        public async Task<DataReturn> contAssign(ContAssignReqDTO dto)
        {
            var _data = new DataReturn();
            try
            {
                // 1. Single database trip to get everything needed for validation
                var data = await (from g in _db.VRGroups
                                  where g.GroupId == dto.GroupId && g.IsActive == true
                                  let teacher = _db.teacher_Masters.FirstOrDefault(t => t.LOGIN_ID == dto.TEACHER_ID && t.VRMode == true)
                                  let content = _db.VRContents.FirstOrDefault(c => c.VRContentId == dto.contentId && c.Status == "ACTIVE")
                                  let contentType = _db.contentTypeLists.FirstOrDefault(t => t.ContentType_ID == content.TypeId)
                                  select new
                                  {
                                      Group = g,
                                      Teacher = teacher,
                                      Content = content,
                                      ContentType = contentType,
                                      Sessions = g.VRSessions.Where(s => s.IsActive).ToList(),
                                      ClientIds = g.VRSessions.Where(s => s.IsActive)
                                        .Join(_db.device_Masters, s => s.DeviceId, d => d.DeviceId, (s, d) => d.ClientId)
                                        .ToList(),
                                      IsAlreadyAssigned = g.VRContents.Any()
                                  }).FirstOrDefaultAsync();


                // 2. Immediate Validations
                if (data?.Teacher == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Teacher's VR mode disabled or not found.";
                    return _data;
                }
                if (data?.Group == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Group Invalid or not active.";
                    _data.Result = null;
                    return _data;
                }
                if (data?.Content == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Content Invalid or not active.";
                    _data.Result = null;
                    return _data;
                }
                if (data.IsAlreadyAssigned)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Content already Assigned to this Group.";
                    _data.Result = new
                    {
                        Id = data.Content.VRContentId,
                        Title = data.Content.Title,
                        TypeId = data.Content.TypeId,
                        Type = data.ContentType.ContentType,
                        Image = "/" + data.Content.Image,
                        Path = "/" + data.Content.Path,
                    };
                    return _data;
                }
                if (!data.Sessions.Any())
                {
                    _data.IsSuccess = false;
                    _data.Message = "Group has no active student sessions.";
                    _data.Result = null;
                    return _data;
                }

                // 3. Perform Updates
                using var transaction = await _db.Database.BeginTransactionAsync();

                if (data.Group.VRContents == null)
                    data.Group.VRContents = new List<VRContent>();
                data.Group.VRContents.Add(data.Content);

                // We only need to load the sessions here because we are modifying them
                foreach (var session in data.Sessions)
                {
                    await _db.Entry(session).Collection(s => s.VRContents).LoadAsync();

                    if (!session.VRContents.Any(c => c.VRContentId == data.Content.VRContentId))
                    {
                        session.VRContents.Add(data.Content);
                    }

                }

                await _db.SaveChangesAsync();
                await transaction.CommitAsync();

                _message.Code = 101;
                _message.Action = "LOAD";
                _message.From = "SERVER";
                _message.Message = $"Load Content: {data.Content.VRContentId}";
                _message.Data = new
                {
                    ContentId = data.Content.VRContentId,
                    Title = data.Content.Title,
                    TypeId = data.Content.TypeId,
                    Type = data.ContentType.ContentType,
                    IsFile = data.ContentType.IsFile,
                    Image = "/" + data.Content.Image,
                    Path = "/" + data.Content.Path
                };


                if (data.ClientIds != null && data.ClientIds.Any())
                {
                    await _hub.Clients.Clients(data.ClientIds).SendAsync("ReceiveMessage", _message);
                }

                _data.IsSuccess = true;
                _data.Message = $"Content Assigned to Group: {data.Group.GroupName} ID: {data.Group.GroupId}";
                _data.Result = new
                {
                    ContentId = data.Content.VRContentId,
                    Title = data.Content.Title,
                    TypeId = data.Content.TypeId,
                    Type = data.ContentType.ContentType,
                    IsFile = data.ContentType.IsFile,
                    Image = "/" + data.Content.Image,
                    Path = "/" + data.Content.Path
                };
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
        public async Task<DataReturn> startSession(int groupId, Guid teacherId)
        {
            var _data = new DataReturn();
            try
            {
                var data = await (from g in _db.VRGroups
                                  where g.GroupId == groupId && g.CreatedByTEACHER_ID == teacherId && g.IsActive == true
                                  let teacher = _db.teacher_Masters.FirstOrDefault(t => t.LOGIN_ID == teacherId && t.VRMode == true)
                                  let content = _db.VRContents.FirstOrDefault(c => c.VRContentId == g.VRContents.FirstOrDefault().VRContentId && c.Status == "ACTIVE")
                                  let contentType = _db.contentTypeLists.FirstOrDefault(t => t.ContentType_ID == content.TypeId)
                                  select new
                                  {
                                      Group = g,
                                      Teacher = teacher,
                                      Content = content,
                                      ContentType = contentType,
                                      Sessions = g.VRSessions.Where(s => s.IsActive).ToList(),
                                      ClientIds = g.VRSessions.Where(s => s.IsActive)
                                   .Join(_db.device_Masters, s => s.DeviceId, d => d.DeviceId, (s, d) => d.ClientId)
                                   .ToList(),
                                      IsAlreadyAssigned = g.VRContents.Any()
                                  }).FirstOrDefaultAsync();


                // 2. Immediate Validations
                if (data == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Invalid group or teacher.";
                    return _data;
                }
                if (data?.Teacher == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Teacher's VR mode disabled or not found.";
                    return _data;
                }
                if (data?.Group == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Group Invalid or not active.";
                    _data.Result = null;
                    return _data;
                }
                if (data?.Content == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Content Invalid or not active.";
                    _data.Result = null;
                    return _data;
                }

                if (!data.IsAlreadyAssigned)
                {
                    _data.IsSuccess = false;
                    _data.Message = "No content assigned to this group.";
                    _data.Result = null;
                    return _data;
                }
                if (!data.Sessions.Any())
                {
                    _data.IsSuccess = false;
                    _data.Message = "Group has no active student sessions.";
                    _data.Result = null;
                    return _data;
                }


                _message.Code = 102;
                _message.Action = "RUN";
                _message.From = "SERVER";
                _message.Message = $"Start Content: {data.Content.VRContentId}";
                _message.Data = new
                {
                    ContentId = data.Content.VRContentId,
                    Title = data.Content.Title,
                    TypeId = data.Content.TypeId,
                    Type = data.ContentType.ContentType,
                    IsFile = data.ContentType.IsFile,
                    Image = "/" + data.Content.Image,
                    Path = "/" + data.Content.Path
                };


                if (data.ClientIds != null && data.ClientIds.Any())
                {
                    await _hub.Clients.Clients(data.ClientIds).SendAsync("ReceiveMessage", _message);
                }

                _data.IsSuccess = true;
                _data.Message = $"Session Started for Group: {data.Group.GroupName} ID: {data.Group.GroupId}";
                _data.Result = new
                {
                    ContentId = data.Content.VRContentId,
                    Title = data.Content.Title,
                    TypeId = data.Content.TypeId,
                    Type = data.ContentType.ContentType,
                    IsFile = data.ContentType.IsFile,
                    Image = "/" + data.Content.Image,
                    Path = "/" + data.Content.Path
                };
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
        public async Task<DataReturn> endSession(int groupId, Guid teacherId)
        {
            var _data = new DataReturn();
            try
            {
                var group = await _db.VRGroups
                    .Where(g => g.GroupId == groupId
                                && g.CreatedByTEACHER_ID == teacherId
                                && g.IsActive)
                    .Include(g => g.VRContents)
                    .Include(g => g.VRSessions.Where(s => s.IsActive))
                    .FirstOrDefaultAsync();

                if (group == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Invalid group or teacher.";
                    _data.Result = null;
                    return _data;
                }
                if (group.VRSessions.Count == 0)
                {
                    _data.IsSuccess = false;
                    _data.Message = "No active sessions are available";
                    _data.Result = null;
                    return _data;
                }
                var teacherExists = await _db.teacher_Masters
                    .AnyAsync(t => t.LOGIN_ID == teacherId && t.VRMode);

                if (!teacherExists)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Teacher's VR mode disabled or not found.";
                    _data.Result = null;
                    return _data;
                }

                var sessions = group.VRSessions.ToList();
                var deviceIds = sessions
                    .Select(s => s.DeviceId)
                    .Distinct()
                    .ToList();

                var devices = deviceIds.Count == 0
                    ? new List<Device_Master>()
                    : await _db.device_Masters
                        .Where(d => deviceIds.Contains(d.DeviceId))
                        .ToListAsync();

                foreach (var session in sessions)
                {
                    session.IsActive = false;
                    session.EndTDate = date;
                    session.EndTime = time;
                }

                foreach (var device in devices)
                {
                    device.IsAssigned = false;
                }

                group.VRContents.Clear();

                await _db.SaveChangesAsync();

                _message.Code = 100;
                _message.Action = "DISPLAY";
                _message.From = "SERVER";
                _message.Message = "Session Ended";
                _message.Data = "";

                var clientIds = devices
                    .Select(d => d.ClientId)
                    .Distinct()
                    .ToList();

                if (clientIds.Count > 0)
                {
                    await _hub.Clients.Clients(clientIds)
                        .SendAsync("ReceiveMessage", _message);
                }

                _data.IsSuccess = true;
                _data.Message = $"Session Ended for Group: {group.GroupName} ID: {group.GroupId}";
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
        public async Task<DataReturn> removeGroup(int groupId, Guid teacherId)
        {
            var _data = new DataReturn();
            try
            {
                var group = await _db.VRGroups
                    .Where(g => g.GroupId == groupId
                                && g.CreatedByTEACHER_ID == teacherId
                                && g.IsActive)
                    .Include(g => g.VRContents)
                    .Include(g => g.VRSessions.Where(s => s.IsActive))
                    .FirstOrDefaultAsync();

                if (group == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Invalid group or teacher.";
                    _data.Result = null;
                    return _data;
                }
                if (group.VRSessions.Count > 0)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Group Has Active Sessions. End all sessions before removing the group.";
                    _data.Result = null;
                    return _data;
                }
                var teacherExists = await _db.teacher_Masters
                    .AnyAsync(t => t.LOGIN_ID == teacherId && t.VRMode);

                if (!teacherExists)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Teacher's VR mode disabled or not found.";
                    _data.Result = null;
                    return _data;
                }

                group.IsActive = false;
                group.EndTime = time;
                group.EndTDate = date;

                await _db.SaveChangesAsync();

                _message.Code = 100;
                _message.Action = "DISPLAY";
                _message.From = "SERVER";
                _message.Message = "Group Removed";
                _message.Data = "";


                _data.IsSuccess = true;
                _data.Message = $"Group Removed: {group.GroupName} ID: {group.GroupId}";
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
        public async Task<DataReturn> historyByGroup(int groupId, Guid teacherId)
        {
            var _data = new DataReturn();
            try
            {
                var group = await _db.VRGroups
                    .AsNoTracking()
                    .Where(g => g.GroupId == groupId
                                && g.CreatedByTEACHER_ID == teacherId)
                    .Select(g => new GroupRespDTO
                    {
                        GroupId = g.GroupId,
                        GroupName = g.GroupName,
                        CreatedByTEACHER_ID = g.CreatedByTEACHER_ID,
                        StartDate = g.StartDate,
                        StartTime = g.StartTime,
                        IsActive = g.IsActive
                    })
                    .FirstOrDefaultAsync();

                if (group == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Group does not exist for this teacher.";
                    _data.Result = null;
                    return _data;
                }

                group.VRContent = await _db.VRContents.AsNoTracking()
                                    .Where(c => c.VRSessions.Any(s => s.VRGroups.Any(g => g.GroupId == groupId)))
                                    .Select(c => new
                                    {
                                        ContentId = c.VRContentId,
                                        c.Title,
                                        c.TypeId,
                                        Image = "/" + c.Image,
                                        Path = "/" + c.Path
                                    })
                                    .ToListAsync();

                group.Sessions = await (from s in _db.VRSessions.AsNoTracking()
                                        where s.VRGroups.Any(g => g.GroupId == groupId)
                                        join student in _db.student_Masters.AsNoTracking()
                                            on s.STUDENT_ID equals student.LOGIN_ID into studentJoin
                                        from student in studentJoin.DefaultIfEmpty()
                                        join device in _db.device_Masters.AsNoTracking()
                                            on s.DeviceId equals device.DeviceId into deviceJoin
                                        from device in deviceJoin.DefaultIfEmpty()
                                        select new SessionRespDTO
                                        {
                                            SessionId = s.SessionId,
                                            STUDENT_ID = s.STUDENT_ID,
                                            StudentName = student == null
                                                ? null
                                                : string.IsNullOrEmpty(student.SurName)
                                                    ? student.FirstName
                                                    : student.FirstName + " " + student.SurName,
                                            DeviceId = device.UniqueId,
                                            StartDate = s.StartDate,
                                            StartTime = s.StartTime,
                                            IsActive = s.IsActive
                                        }).ToListAsync();

                _data.IsSuccess = true;
                _data.Message = "Success.";
                _data.Result = group;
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
        public async Task<DataReturn> historyByStudent(Guid studentId, Guid teacherId)
        {
            var _data = new DataReturn();
            try
            {
                var sessions = await _db.VRSessions
                    .AsNoTracking()
                    .AsSplitQuery()
                    .Where(s => s.STUDENT_ID == studentId
                                && s.TEACHER_ID == teacherId
                                && s.VRGroups.Any(g =>
                                    g.CreatedByTEACHER_ID == teacherId))
                    .Include(s => s.VRGroups)
                    .Include(s => s.VRContents)
                    .ToListAsync();

                if (sessions.Count == 0)
                {
                    _data.IsSuccess = false;
                    _data.Message = "No VR session history found for this student.";
                    _data.Result = null;
                    return _data;
                }

                var deviceIds = sessions
                    .Select(s => s.DeviceId)
                    .Distinct()
                    .ToList();

                var devices = await _db.device_Masters
                    .AsNoTracking()
                    .Where(d => deviceIds.Contains(d.DeviceId))
                    .Select(d => new { d.DeviceId, d.UniqueId })
                    .ToDictionaryAsync(d => d.DeviceId, d => d.UniqueId);

                var student = await _db.student_Masters
                    .AsNoTracking()
                    .Where(s => s.LOGIN_ID == studentId)
                    .Select(s => new { s.FirstName, s.SurName })
                    .FirstOrDefaultAsync();

                var studentName = student == null
                    ? null
                    : string.IsNullOrEmpty(student.SurName)
                        ? student.FirstName
                        : student.FirstName + " " + student.SurName;

                var result = sessions.Select(session => new
                {
                    SessionId = session.SessionId,
                    STUDENT_ID = session.STUDENT_ID,
                    StudentName = studentName,
                    DeviceId = devices.TryGetValue(session.DeviceId, out var uniqueId)
                        ? (Guid?)uniqueId
                        : null,
                    session.StartDate,
                    session.StartTime,
                    session.EndTDate,
                    session.EndTime,
                    session.IsActive,
                    Groups = session.VRGroups
                        .Where(g => g.CreatedByTEACHER_ID == teacherId)
                        .Select(g => new
                        {
                            g.GroupId,
                            g.GroupName
                        })
                        .ToList(),
                    VRContent = session.VRContents
                        .Select(c => new
                        {
                            ContentId = c.VRContentId,
                            c.Title,
                            c.TypeId,
                            Image = "/" + c.Image,
                            Path = "/" + c.Path
                        })
                        .ToList()
                }).ToList();

                _data.IsSuccess = true;
                _data.Message = "Success.";
                _data.Result = result;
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
