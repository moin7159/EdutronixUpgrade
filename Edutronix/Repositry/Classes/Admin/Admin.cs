using DataAccess.MSSQL_Data;
using DataModel.DTO.Request.Admin;
using DataModel.DTO.Request.Professional;
using DataModel.DTO.Response.Admin;
using DataModel.DTO.Response.Professional;
using DataModel.Model.User;
using Edutronix.Helper;
using Edutronix.Repositry.Interface.Admin;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace Edutronix.Repositry.Classes.Admin
{
    public class Admin : IAdmin
    {
        private readonly ApplicationDbContext _db;
        private static TimeZoneInfo INDIAN_ZONE = TimeZoneHelper.IndianZone;
        public Admin(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<DataReturn> adminProflList()
        {
            var _data = new DataReturn();
            try
            {
                var profList = await (from prof in _db.professional_Masters
                                      join login in _db.user_Logins on prof.LOGIN_ID equals login.LOGIN_ID
                                      select new ProfessionalProfileDTO
                                      {
                                          LOGIN_ID = prof.LOGIN_ID,
                                          USER_ID = login.USER_ID,
                                          FirstName = prof.FirstName,
                                          MiddleName = prof.MiddleName,
                                          SurName = prof.SurName,
                                          Gender = prof.Gender,
                                          Address = prof.Address,
                                          City = prof.City,
                                          State = prof.State,
                                          Pin = prof.Pin,
                                          Contact = login.CONTACT,
                                          AlternateContact = prof.Contact,
                                          Email = login.EMAIL,
                                          AlternateEmail = prof.Email,
                                          DOB = prof.DOB,
                                          Qualification = prof.Qualification,
                                          Profession = prof.Profession,
                                          RegDate = prof.RegDate,
                                          Designation = prof.Designation,
                                          Organization = prof.Organization,
                                          Status = prof.Status,
                                          Photo = "/" + prof.Photo,
                                      }).OrderBy(m => m.USER_ID).ToListAsync();

                if (profList == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Professional Not Found";
                    _data.Result = null;
                    return _data;
                }

                _data.IsSuccess = true;
                _data.Message = "Success.";
                _data.Result = profList;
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

        public async Task<DataReturn> adminProflListByProfession(string profession)
        {
            var _data = new DataReturn();
            try
            {
                var profList = await (from prof in _db.professional_Masters
                                      join login in _db.user_Logins on prof.LOGIN_ID equals login.LOGIN_ID
                                      where prof.Profession == profession
                                      select new ProfessionalProfileDTO
                                      {
                                          LOGIN_ID = prof.LOGIN_ID,
                                          USER_ID = login.USER_ID,
                                          FirstName = prof.FirstName,
                                          MiddleName = prof.MiddleName,
                                          SurName = prof.SurName,
                                          Gender = prof.Gender,
                                          Address = prof.Address,
                                          City = prof.City,
                                          State = prof.State,
                                          Pin = prof.Pin,
                                          Contact = login.CONTACT,
                                          AlternateContact = prof.Contact,
                                          Email = login.EMAIL,
                                          AlternateEmail = prof.Email,
                                          DOB = prof.DOB,
                                          Qualification = prof.Qualification,
                                          Profession = prof.Profession,
                                          RegDate = prof.RegDate,
                                          Designation = prof.Designation,
                                          Organization = prof.Organization,
                                          Status = prof.Status,
                                          Photo = "/" + prof.Photo,
                                      }).OrderBy(m => m.USER_ID).ToListAsync();

                if (profList == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Professional Not Found";
                    _data.Result = null;
                    return _data;
                }

                _data.IsSuccess = true;
                _data.Message = "Success.";
                _data.Result = profList;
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

        public async Task<DataReturn> adminProfProfile(Guid Id)
        {
            var _data = new DataReturn();
            try
            {
                var teacherProfile = await (from prof in _db.professional_Masters
                                            join login in _db.user_Logins on prof.LOGIN_ID equals login.LOGIN_ID
                                            where prof.LOGIN_ID == Id

                                            select new ProfessionalProfileDTO
                                            {
                                                LOGIN_ID = prof.LOGIN_ID,
                                                USER_ID = login.USER_ID,
                                                FirstName = prof.FirstName,
                                                MiddleName = prof.MiddleName,
                                                SurName = prof.SurName,
                                                Gender = prof.Gender,
                                                Address = prof.Address,
                                                City = prof.City,
                                                State = prof.State,
                                                Pin = prof.Pin,
                                                Contact = login.CONTACT,
                                                AlternateContact = prof.Contact,
                                                Email = login.EMAIL,
                                                AlternateEmail = prof.Email,
                                                DOB = prof.DOB,
                                                Qualification = prof.Qualification,
                                                Profession = prof.Profession,
                                                RegDate = prof.RegDate,
                                                Designation = prof.Designation,
                                                Organization = prof.Organization,
                                                Status = prof.Status,
                                                Photo = "/" + prof.Photo,

                                            }).FirstOrDefaultAsync();


                if (teacherProfile == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Profession Not Found";
                    _data.Result = null;
                    return _data;
                }

                _data.IsSuccess = true;
                _data.Message = "Success.";
                _data.Result = teacherProfile;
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

        public async Task<DataReturn> adminUpdateProf(ProfessionalUpdateDTO professionalUpdateDTO)
        {
            var _data = new DataReturn();
            try
            {
                var profFromDb = (from p in _db.professional_Masters
                                  where p.LOGIN_ID == professionalUpdateDTO.LOGIN_ID
                                  select p).FirstOrDefault();

                if (profFromDb == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Professional Not Found";
                    _data.Result = null;
                    return _data;
                }

                profFromDb.FirstName = professionalUpdateDTO.FirstName ?? profFromDb.FirstName;
                profFromDb.MiddleName = professionalUpdateDTO.MiddleName ?? profFromDb.MiddleName;
                profFromDb.SurName = professionalUpdateDTO.SurName ?? profFromDb.SurName;
                profFromDb.Gender = professionalUpdateDTO.Gender ?? profFromDb.Gender;
                profFromDb.Address = professionalUpdateDTO.Address ?? profFromDb.Address;
                profFromDb.City = professionalUpdateDTO.City ?? profFromDb.City;
                profFromDb.State = professionalUpdateDTO.State ?? profFromDb.State;
                profFromDb.Pin = professionalUpdateDTO.Pin ?? profFromDb.Pin;
                profFromDb.Contact = professionalUpdateDTO.AlternateContact ?? profFromDb.Contact;
                profFromDb.Email = professionalUpdateDTO.AlternateEmail ?? profFromDb.Email;
                profFromDb.DOB = professionalUpdateDTO.DOB ?? profFromDb.DOB;
                profFromDb.Qualification = professionalUpdateDTO.Qualification ?? profFromDb.Qualification;
                profFromDb.Profession = professionalUpdateDTO.Profession ?? profFromDb.Profession;
                profFromDb.Organization = professionalUpdateDTO.Organization ?? profFromDb.Organization;

                _db.Entry(profFromDb).State = EntityState.Modified;
                await _db.SaveChangesAsync();

                _data.IsSuccess = true;
                _data.Message = "Professional Profile Updated Successfully.";
                _data.Result = "Professional Profile Updated Successfully.";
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

        public async Task<DataReturn> adminProfPhotoUpload(Guid professionalLoginId, IFormFile file)
        {
            var _data = new DataReturn();
            try
            {
                var profFromDb = (from p in _db.professional_Masters
                                  where p.LOGIN_ID == professionalLoginId
                                  select p).FirstOrDefault();


                if (profFromDb == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Professional Not Found";
                    _data.Result = null;
                    return _data;
                }
                var uid = Regex.Replace(DateTime.Now.ToString(), "[/+= :]", "");
                var ServerPath = "Uploads/" + uid + "_" + professionalLoginId + ".jpg";
                var ext = Path.GetExtension(file.FileName).ToLower().ToString();

                if (ext != ".jpg" && ext != ".jpeg" && ext != ".png")
                {
                    _data.IsSuccess = false;
                    _data.Message = "Invalid image format. must be jpg/jpeg/png";
                    _data.Result = null;
                    return _data;
                }

                using (var ms = new MemoryStream())
                {
                    file.CopyTo(ms);
                    var fileBytes = ms.ToArray();
                    MyImage mi = new MyImage();
                    if (mi.Compressimage(ServerPath, "", fileBytes))
                    {
                        profFromDb.Photo = ServerPath;
                        _db.Entry(profFromDb).State = EntityState.Modified;
                        await _db.SaveChangesAsync();

                        _data.IsSuccess = true;
                        _data.Message = "Photo Uploaded Successfully.";
                        _data.Result = "Photo Uploaded Successfully.";
                        return _data;
                    }
                    else
                    {
                        _data.IsSuccess = false;
                        _data.Message = "Internel Server Error.";
                        _data.Result = null;
                        return _data;
                    }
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

        public async Task<DataReturn> studActReqList()
        {
            var _data = new DataReturn();
            try
            {
                var studActReq = await (from studAct in _db.studentActivations
                                        where studAct.Status == "REQUEST_CREATED"
                                        join login in _db.user_Logins on studAct.STUDENT_LOGIN_ID equals login.LOGIN_ID
                                        join stud in _db.student_Masters on studAct.STUDENT_LOGIN_ID equals stud.LOGIN_ID
                                        join school in _db.school_Masters on stud.SCHOOL_ID equals school.SCHOOL_ID
                                        join classes in _db.class_Masters on stud.CLASS_ID equals classes.CLASS_ID into classesObj
                                        from c in classesObj.DefaultIfEmpty()
                                        join sess in _db.sessions_Masters on stud.SESSION_ID equals sess.SESSIONS_ID into sessObj
                                        from se in sessObj.DefaultIfEmpty()

                                        from loginReq in _db.user_Logins.Where(m => m.LOGIN_ID == studAct.ReqBy_ID)

                                        from teach in _db.teacher_Masters.Where(m => m.LOGIN_ID == studAct.ReqBy_ID).DefaultIfEmpty()

                                        select new StudActReqListDTO
                                        {
                                            REQUEST_ID = studAct.REQUEST_ID,
                                            STUDENT_LOGIN_ID = studAct.STUDENT_LOGIN_ID,
                                            USER_ID = login.USER_ID,
                                            StudentName = stud.FirstName + " " + stud.FatherName + " " + stud.SurName,
                                            SchoolName = school.SchoolName,
                                            ClassName = c.ClassName,
                                            CLASS_ID = stud.CLASS_ID,
                                            LEVEL_ID = se.LEVEL_ID,
                                            SESSION_ID = stud.SESSION_ID,
                                            Session = se.AcademicYear,
                                            ReqBy_ID = studAct.ReqBy_ID,
                                            ReqBy_UserId = loginReq.USER_ID,
                                            ReqBy_Name = teach == null ? school.SchoolName : teach.FirstName + " " + teach.SurName,
                                            ReqBy_Role = loginReq.ROLE,
                                            ReqOn = studAct.ReqOn,
                                            ActionBy_ID = studAct.ActionBy_ID,
                                            ActionOn = studAct.ActionOn,
                                            Status = studAct.Status,
                                            Comment = studAct.Comment,
                                        }).OrderBy(m => m.REQUEST_ID).ThenByDescending(m => m.Status).ToListAsync();

                if (studActReq == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Request Not Found";
                    _data.Result = null;
                    return _data;
                }

                _data.IsSuccess = true;
                _data.Message = "Success.";
                _data.Result = studActReq;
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
        public async Task<DataReturn> studActReqAll()
        {
            var _data = new DataReturn();
            try
            {
                var studActReq = await (from studAct in _db.studentActivations
                                        join login in _db.user_Logins on studAct.STUDENT_LOGIN_ID equals login.LOGIN_ID
                                        join stud in _db.student_Masters on studAct.STUDENT_LOGIN_ID equals stud.LOGIN_ID
                                        join school in _db.school_Masters on stud.SCHOOL_ID equals school.SCHOOL_ID
                                        join classes in _db.class_Masters on stud.CLASS_ID equals classes.CLASS_ID into classesObj
                                        from c in classesObj.DefaultIfEmpty()
                                        join sess in _db.sessions_Masters on stud.SESSION_ID equals sess.SESSIONS_ID into sessObj
                                        from se in sessObj.DefaultIfEmpty()

                                        from loginReq in _db.user_Logins.Where(m => m.LOGIN_ID == studAct.ReqBy_ID)

                                        from teach in _db.teacher_Masters.Where(m => m.LOGIN_ID == studAct.ReqBy_ID).DefaultIfEmpty()

                                        select new StudActReqListDTO
                                        {
                                            REQUEST_ID = studAct.REQUEST_ID,
                                            STUDENT_LOGIN_ID = studAct.STUDENT_LOGIN_ID,
                                            USER_ID = login.USER_ID,
                                            StudentName = stud.FirstName + " " + stud.FatherName + " " + stud.SurName,
                                            SchoolName = school.SchoolName,
                                            ClassName = c.ClassName,
                                            CLASS_ID = stud.CLASS_ID,
                                            LEVEL_ID = se.LEVEL_ID,
                                            SESSION_ID = stud.SESSION_ID,
                                            Session = se.AcademicYear,
                                            ReqBy_ID = studAct.ReqBy_ID,
                                            ReqBy_UserId = loginReq.USER_ID,
                                            ReqBy_Name = teach == null ? school.SchoolName : teach.FirstName + " " + teach.SurName,
                                            ReqBy_Role = loginReq.ROLE,
                                            ReqOn = studAct.ReqOn,
                                            ActionBy_ID = studAct.ActionBy_ID,
                                            ActionOn = studAct.ActionOn,
                                            Status = studAct.Status,
                                            Comment = studAct.Comment,
                                        }).OrderBy(m => m.REQUEST_ID).ThenByDescending(m => m.Status).ToListAsync();
                if (studActReq == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Request Not Found";
                    _data.Result = null;
                    return _data;
                }

                _data.IsSuccess = true;
                _data.Message = "Success.";
                _data.Result = studActReq;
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
        public async Task<DataReturn> teachActReqList()
        {
            var _data = new DataReturn();
            try
            {
                var studActReq = await (from TeachAct in _db.teacherActivations
                                        where TeachAct.Status == "REQUEST_CREATED"
                                        join login in _db.user_Logins on TeachAct.TEACHER_LOGIN_ID equals login.LOGIN_ID
                                        join teach in _db.teacher_Masters on TeachAct.TEACHER_LOGIN_ID equals teach.LOGIN_ID
                                        join school in _db.school_Masters on teach.SCHOOL_ID equals school.SCHOOL_ID

                                        from loginReq in _db.user_Logins.Where(m => m.LOGIN_ID == TeachAct.ReqBy_ID)

                                        select new TeachActReqListDTO
                                        {
                                            REQUEST_ID = TeachAct.REQUEST_ID,
                                            TEACHER_LOGIN_ID = TeachAct.TEACHER_LOGIN_ID,
                                            USER_ID = login.USER_ID,
                                            TeacherName = teach.FirstName + " " + teach.MiddleName + " " + teach.SurName,
                                            SchoolName = school.SchoolName,
                                            ReqBy_ID = TeachAct.ReqBy_ID,
                                            ReqBy_UserId = loginReq.USER_ID,
                                            ReqBy_Name = school.SchoolName,
                                            ReqBy_Role = loginReq.ROLE,
                                            ReqOn = TeachAct.ReqOn,
                                            ActionBy_ID = TeachAct.ActionBy_ID,
                                            ActionOn = TeachAct.ActionOn,
                                            Status = TeachAct.Status,
                                            Comment = TeachAct.Comment,
                                        }).OrderBy(m => m.REQUEST_ID).ThenByDescending(m => m.Status).ToListAsync();

                //var studActReq = await _db.teacherActivations.Where(m => m.Status == "REQUEST_CREATED").ToListAsync();
                if (studActReq == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Request Not Found";
                    _data.Result = null;
                    return _data;
                }

                _data.IsSuccess = true;
                _data.Message = "Success.";
                _data.Result = studActReq;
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
        public async Task<DataReturn> teachActReqAll()
        {
            var _data = new DataReturn();
            try
            {
                var studActReq = await (from TeachAct in _db.teacherActivations
                                        join login in _db.user_Logins on TeachAct.TEACHER_LOGIN_ID equals login.LOGIN_ID
                                        join teach in _db.teacher_Masters on TeachAct.TEACHER_LOGIN_ID equals teach.LOGIN_ID
                                        join school in _db.school_Masters on teach.SCHOOL_ID equals school.SCHOOL_ID

                                        from loginReq in _db.user_Logins.Where(m => m.LOGIN_ID == TeachAct.ReqBy_ID)

                                        select new TeachActReqListDTO
                                        {
                                            REQUEST_ID = TeachAct.REQUEST_ID,
                                            TEACHER_LOGIN_ID = TeachAct.TEACHER_LOGIN_ID,
                                            USER_ID = login.USER_ID,
                                            TeacherName = teach.FirstName + " " + teach.MiddleName + " " + teach.SurName,
                                            SchoolName = school.SchoolName,
                                            ReqBy_ID = TeachAct.ReqBy_ID,
                                            ReqBy_UserId = loginReq.USER_ID,
                                            ReqBy_Name = school.SchoolName,
                                            ReqBy_Role = loginReq.ROLE,
                                            ReqOn = TeachAct.ReqOn,
                                            ActionBy_ID = TeachAct.ActionBy_ID,
                                            ActionOn = TeachAct.ActionOn,
                                            Status = TeachAct.Status,
                                            Comment = TeachAct.Comment,
                                        }).OrderBy(m => m.REQUEST_ID).ThenByDescending(m => m.Status).ToListAsync();
                //var studActReq = await _db.teacherActivations.ToListAsync();
                if (studActReq == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Request Not Found";
                    _data.Result = null;
                    return _data;
                }

                _data.IsSuccess = true;
                _data.Message = "Success.";
                _data.Result = studActReq;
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
        public async Task<DataReturn> studentActivation(Guid adminId, StudActReqDTO studActReqDTO)
        {
            var _data = new DataReturn();
            try
            {
                var studentFromDb = await (
                    from req in _db.studentActivations
                    where req.STUDENT_LOGIN_ID == studActReqDTO.LOGIN_ID && req.REQUEST_ID == studActReqDTO.REQUEST_ID

                    from stud in _db.student_Masters
                    where stud.LOGIN_ID == studActReqDTO.LOGIN_ID && stud.CLASS_ID == req.CLASS_ID && stud.SESSION_ID == req.SESSIONS_ID

                    select new { stud, req }).FirstOrDefaultAsync();

                if (studentFromDb.stud == null || studentFromDb.req == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Invalid Request, Class / Division / Session not match.";
                    _data.Result = null;
                    return _data;
                }

                studentFromDb.stud.Status = "REGISTERED";
                _db.student_Masters.Attach(studentFromDb.stud);
                _db.Entry(studentFromDb.stud).Property(x => x.Status).IsModified = true;

                studentFromDb.req.Status = "REQUEST_COMPLETED";
                studentFromDb.req.ActionBy_ID = adminId;
                studentFromDb.req.ActionOn = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, INDIAN_ZONE).ToString("dd/MM/yyyy hh:mm tt");
                studentFromDb.req.Comment = "STUDENT_REGISTERED";

                _db.studentActivations.Attach(studentFromDb.req);
                _db.Entry(studentFromDb.req).Property(x => x.Status).IsModified = true;
                _db.Entry(studentFromDb.req).Property(x => x.ActionBy_ID).IsModified = true;
                _db.Entry(studentFromDb.req).Property(x => x.ActionOn).IsModified = true;
                _db.Entry(studentFromDb.req).Property(x => x.Comment).IsModified = true;

                await _db.SaveChangesAsync();

                _data.IsSuccess = true;
                _data.Message = "Student REGISTERED.";
                _data.Result = "Student REGISTERED.";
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
        public async Task<DataReturn> teacherActivation(Guid adminId, StudActReqDTO studActReqDTO)
        {
            var _data = new DataReturn();
            try
            {
                var teacherFromDb = await (
                    from req in _db.teacherActivations
                    where req.TEACHER_LOGIN_ID == studActReqDTO.LOGIN_ID && req.REQUEST_ID == studActReqDTO.REQUEST_ID

                    from teach in _db.teacher_Masters
                    where teach.LOGIN_ID == studActReqDTO.LOGIN_ID

                    select new { teach, req }).FirstOrDefaultAsync();

                if (teacherFromDb.teach == null || teacherFromDb.req == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Invalid Request, Teacher Not Found.";
                    _data.Result = null;
                    return _data;
                }

                teacherFromDb.teach.Status = "REGISTERED";
                _db.teacher_Masters.Attach(teacherFromDb.teach);
                _db.Entry(teacherFromDb.teach).Property(x => x.Status).IsModified = true;

                teacherFromDb.req.Status = "REQUEST_COMPLETED";
                teacherFromDb.req.ActionBy_ID = adminId;
                teacherFromDb.req.ActionOn = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, INDIAN_ZONE).ToString("dd/MM/yyyy hh:mm tt");
                teacherFromDb.req.Comment = "STUDENT_REGISTERED";

                _db.teacherActivations.Attach(teacherFromDb.req);
                _db.Entry(teacherFromDb.req).Property(x => x.Status).IsModified = true;
                _db.Entry(teacherFromDb.req).Property(x => x.ActionBy_ID).IsModified = true;
                _db.Entry(teacherFromDb.req).Property(x => x.ActionOn).IsModified = true;
                _db.Entry(teacherFromDb.req).Property(x => x.Comment).IsModified = true;

                await _db.SaveChangesAsync();

                _data.IsSuccess = true;
                _data.Message = "Teacher REGISTERED.";
                _data.Result = "Teacher REGISTERED.";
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
