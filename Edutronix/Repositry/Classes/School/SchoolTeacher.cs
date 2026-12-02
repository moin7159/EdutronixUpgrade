using DataAccess.MSSQL_Data;
using DataModel.DTO.Request.School;
using DataModel.DTO.Request.Teacher;
using DataModel.DTO.Response.School;
using DataModel.DTO.Response.Student;
using DataModel.DTO.Response.Teacher;
using DataModel.Model.Admin;
using DataModel.Model.Teacher;
using DataModel.Model.User;
using Edutronix.Helper;
using Edutronix.Repositry.Interface.School;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace Edutronix.Repositry.Classes.School
{
    public class SchoolTeacher : ISchoolTeacher
    {
        private readonly ApplicationDbContext _db;
        private static TimeZoneInfo INDIAN_ZONE = TimeZoneHelper.IndianZone;

        public SchoolTeacher(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<DataReturn> teacherList(Guid id)
        {
            var _data = new DataReturn();
            try
            {
                var teacherList = await (from tech in _db.teacher_Masters
                                         join login in _db.user_Logins on tech.LOGIN_ID equals login.LOGIN_ID
                                         join school in _db.school_Masters on tech.SCHOOL_ID equals school.SCHOOL_ID
                                         where school.LOGIN_ID == id
                                         select new TeacherListDTO
                                         {
                                             LOGIN_ID = tech.LOGIN_ID,
                                             USER_ID = login.USER_ID,
                                             FirstName = tech.FirstName,
                                             MiddleName = tech.MiddleName,
                                             SurName = tech.SurName,
                                             Contact = login.CONTACT,
                                             Email = login.EMAIL,
                                             Designation = tech.Designation,
                                             Status = tech.Status,
                                             Photo = "/" + tech.Photo,
                                         }).OrderBy(m => m.USER_ID).ToListAsync();

                if (teacherList == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Student Not Found";
                    _data.Result = null;
                    return _data;
                }

                _data.IsSuccess = true;
                _data.Message = "Success.";
                _data.Result = teacherList;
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
        public async Task<DataReturn> addTeacher(Guid LoginId, AddTeacherDTO addTeacherDTO)
        {
            var _data = new DataReturn();
            try
            {
                var user = _db.user_Logins.FirstOrDefault(m => m.EMAIL.ToLower() == addTeacherDTO.Email.ToLower() || m.CONTACT.ToLower() == addTeacherDTO.Contact.ToLower());
                var school = await _db.school_Masters.FirstOrDefaultAsync(m => m.LOGIN_ID == LoginId);
                var schoollogin = await _db.user_Logins.FirstOrDefaultAsync(m => m.LOGIN_ID == LoginId);

                if (user != null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Email or / and Contact allready Exist";
                    _data.Result = null;
                    return _data;
                }

                int _user_count = _db.user_Logins.Count(m => m.ROLE == "TEACHER") + 11;
                var user_id = school.SCHOOL_CODE + "_T_" + _user_count.ToString();

                Guid guid = Guid.NewGuid();

                User_Login login = new()
                {
                    USER_ID = user_id,
                    LOGIN_ID = guid,
                    EMAIL = addTeacherDTO.Email,
                    CONTACT = addTeacherDTO.Contact,
                    PASSWORD = Otp.RandomString(8),
                    MOBILE_VERIFIED = false,
                    STATUS = "NOTACTIVE",
                    ROLE = "TEACHER",
                    CHANGE_PASSWORD = false
                };
                Teacher_Master teacher = new Teacher_Master();
                teacher.LOGIN_ID = login.LOGIN_ID;
                teacher.SCHOOL_ID = school.SCHOOL_ID;
                teacher.Status = "NEW";
                teacher.FirstName = addTeacherDTO.FirstName;
                teacher.SurName = addTeacherDTO.SurName;

                await _db.user_Logins.AddAsync(login);
                await _db.teacher_Masters.AddAsync(teacher);
                _db.SaveChanges();

                Otp mail = new Otp();
                string subject = "User Registred with " + login.EMAIL + " on Smart Education App";
                string mailBody = "Dear User<br/><br/>You are Registred on Smart Education App for:<br/>Email: " + login.EMAIL + "<br/>Contact: " + login.CONTACT + "<br/>Role:" + login.ROLE + "<br/> You can Login using your registered Email ID/Contact No. Using Password: " + login.PASSWORD + "<br/>School: " + school.SchoolName + "<br/>Unique ID: " + login.USER_ID + "<br/>Status: " + login.STATUS + "<br/><br/>Kindly verify account with OTP and change default password upon first login<br/><br/>";
                string mailids = login.EMAIL + "," + schoollogin.EMAIL + ",moin.deshmukh1@gmail.com";
                mail.SendMailAsync(mailids, subject, mailBody);


                _data.IsSuccess = true;
                _data.Message = "Registration Successfull";
                _data.Result = "Teacher Added with User Id: " + login.USER_ID;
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
        public async Task<DataReturn> teacherProfile(Guid teachId, Guid schoolId)
        {
            var _data = new DataReturn();
            try
            {
                var teacherProfile = await (from school in _db.school_Masters
                                            where school.LOGIN_ID == schoolId
                                            from teach in _db.teacher_Masters.Include(m => m.Classes)
                                            join login in _db.user_Logins on teach.LOGIN_ID equals login.LOGIN_ID

                                            where teach.LOGIN_ID == teachId && teach.SCHOOL_ID == school.SCHOOL_ID
                                            select new TeacherProfileDTO
                                            {
                                                LOGIN_ID = teach.LOGIN_ID,
                                                USER_ID = login.USER_ID,
                                                School = school.SchoolName,
                                                FirstName = teach.FirstName,
                                                MiddleName = teach.MiddleName,
                                                SurName = teach.SurName,
                                                Gender = teach.Gender,
                                                DOB = teach.DOB,
                                                Address = teach.Address,
                                                City = teach.City,
                                                State = teach.State,
                                                Pin = teach.Pin,
                                                Contact = login.CONTACT,
                                                AlternateContact = teach.Contact,
                                                Email = login.EMAIL,
                                                AlternateEmail = teach.Email,
                                                JoiningDate = teach.JoiningDate,
                                                Qualification = teach.Qualification,
                                                Designation = teach.Designation,
                                                Salary = teach.Salary,
                                                IDNo = teach.IDNo,
                                                Status = teach.Status,
                                                Photo = "/" + teach.Photo,
                                                Classes = (ICollection<ClassByStudentDTO>)teach.Classes.Select(x => new ClassByStudentDTO
                                                {
                                                    CLASS_ID = x.CLASS_ID,
                                                    ClassName = x.ClassName,
                                                })
                                            }).FirstOrDefaultAsync();


                if (teacherProfile == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Teacher Not Found";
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
        public async Task<DataReturn> updateTeacher(Guid schoolId, TeacherUpdateDTO teacherUpdateDTO)
        {
            var _data = new DataReturn();
            try
            {
                var teacherFromDb = (from sch in _db.school_Masters
                                     where sch.LOGIN_ID == schoolId
                                     from t in _db.teacher_Masters
                                     where t.LOGIN_ID == teacherUpdateDTO.LOGIN_ID && t.SCHOOL_ID == sch.SCHOOL_ID
                                     select t).FirstOrDefault();

                if (teacherFromDb == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Teacher Not Found";
                    _data.Result = null;
                    return _data;
                }

                teacherFromDb.FirstName = teacherUpdateDTO.FirstName ?? teacherFromDb.FirstName;
                teacherFromDb.MiddleName = teacherUpdateDTO.MiddleName ?? teacherFromDb.MiddleName;
                teacherFromDb.SurName = teacherUpdateDTO.SurName ?? teacherFromDb.SurName;
                teacherFromDb.Gender = teacherUpdateDTO.Gender ?? teacherFromDb.Gender;
                teacherFromDb.Address = teacherUpdateDTO.Address ?? teacherFromDb.Address;
                teacherFromDb.City = teacherUpdateDTO.City ?? teacherFromDb.City;
                teacherFromDb.State = teacherUpdateDTO.State ?? teacherFromDb.State;
                teacherFromDb.Pin = teacherUpdateDTO.Pin ?? teacherFromDb.Pin;
                teacherFromDb.Contact = teacherUpdateDTO.AlternateContact ?? teacherFromDb.Contact;
                teacherFromDb.Email = teacherUpdateDTO.AlternateEmail ?? teacherFromDb.Email;
                teacherFromDb.DOB = teacherUpdateDTO.DOB ?? teacherFromDb.DOB;
                teacherFromDb.JoiningDate = teacherUpdateDTO.JoiningDate ?? teacherFromDb.JoiningDate;
                teacherFromDb.Qualification = teacherUpdateDTO.Qualification ?? teacherFromDb.Qualification;
                teacherFromDb.Designation = teacherUpdateDTO.Designation ?? teacherFromDb.Designation;
                teacherFromDb.Salary = teacherUpdateDTO.Salary ?? teacherFromDb.Salary;
                teacherFromDb.IDNo = teacherUpdateDTO.IDNo ?? teacherFromDb.IDNo;

                _db.Entry(teacherFromDb).State = EntityState.Modified;
                await _db.SaveChangesAsync();

                _data.IsSuccess = true;
                _data.Message = "Teacher Profile Updated Successfully.";
                _data.Result = "Teacher Profile Updated Successfully.";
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
        public async Task<DataReturn> teacherPhotoUpload(Guid schoolId, Guid teacherLoginId, IFormFile file)
        {
            var _data = new DataReturn();
            try
            {
                var teacherFromDb = (from sch in _db.school_Masters
                                     where sch.LOGIN_ID == schoolId
                                     from t in _db.teacher_Masters
                                     where t.LOGIN_ID == teacherLoginId && t.SCHOOL_ID == sch.SCHOOL_ID
                                     select t).FirstOrDefault();


                if (teacherFromDb == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Teacher Not Found";
                    _data.Result = null;
                    return _data;
                }
                var uid = Regex.Replace(DateTime.Now.ToString(), "[/+= :]", "");
                var ServerPath = "Uploads/" + uid + "_" + teacherLoginId + ".jpg";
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
                        teacherFromDb.Photo = ServerPath;
                        _db.Entry(teacherFromDb).State = EntityState.Modified;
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
        public async Task<DataReturn> assignTeacherClass(Guid schoolId, AssignTeacherClassDTO assignTeacherClassDTO)
        {
            var _data = new DataReturn();
            try
            {
                var teacherFromDb = await (from sch in _db.school_Masters
                                           where sch.LOGIN_ID == schoolId
                                           from t in _db.teacher_Masters.Include(m => m.Classes)
                                           where t.LOGIN_ID == assignTeacherClassDTO.TEACHER_LOGIN_ID && t.SCHOOL_ID == sch.SCHOOL_ID
                                           select t).FirstOrDefaultAsync();
                if (teacherFromDb == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Teacher Not Found";
                    _data.Result = null;
                    return _data;
                }

                var Classfromdb = await _db.class_Masters.Where(m => m.CLASS_ID == assignTeacherClassDTO.CLASS_ID).FirstOrDefaultAsync();
                if (Classfromdb == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Invalid Class ID";
                    _data.Result = null;
                    return _data;
                }
                if (Classfromdb.SCHOOL_ID != teacherFromDb.SCHOOL_ID)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Class ID not valid for your School ID";
                    _data.Result = null;
                    return _data;
                }

                teacherFromDb.Classes.Add(Classfromdb);
                await _db.SaveChangesAsync();

                _data.IsSuccess = true;
                _data.Message = "Class Updated Successfully.";
                _data.Result = "Class Updated Successfully.";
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
        public async Task<DataReturn> removeTeacherClass(Guid schoolId, AssignTeacherClassDTO assignTeacherClassDTO)
        {
            var _data = new DataReturn();
            try
            {
                var teacherFromDb = await (from sch in _db.school_Masters
                                           where sch.LOGIN_ID == schoolId
                                           from t in _db.teacher_Masters.Include(m => m.Classes)
                                           where t.LOGIN_ID == assignTeacherClassDTO.TEACHER_LOGIN_ID && t.SCHOOL_ID == sch.SCHOOL_ID
                                           select t).FirstOrDefaultAsync();
                if (teacherFromDb == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Teacher Not Found";
                    _data.Result = null;
                    return _data;
                }

                var Classfromdb = await _db.class_Masters.Where(m => m.CLASS_ID == assignTeacherClassDTO.CLASS_ID).FirstOrDefaultAsync();
                if (Classfromdb == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Invalid Class ID";
                    _data.Result = null;
                    return _data;
                }
                if (Classfromdb.SCHOOL_ID != teacherFromDb.SCHOOL_ID)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Class ID not valid for your School ID";
                    _data.Result = null;
                    return _data;
                }

                teacherFromDb.Classes.Remove(Classfromdb);
                await _db.SaveChangesAsync();

                _data.IsSuccess = true;
                _data.Message = "Class Removed Successfully.";
                _data.Result = "Class Removed Successfully.";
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
        public async Task<DataReturn> teacherListByClass(int classid, Guid LoginId)
        {
            var _data = new DataReturn();
            try
            {
                var teachList = await
                    (from sch in _db.school_Masters
                     where sch.LOGIN_ID == LoginId
                     from classes in _db.class_Masters.Include(m => m.Teachers)
                     where classes.CLASS_ID == classid && classes.SCHOOL_ID == sch.SCHOOL_ID
                     select new
                     {
                         classes.CLASS_ID,
                         classes.ClassName,
                         sch.SchoolName,
                         TeacherList = classes.Teachers.Select(x => new
                         {
                             x.LOGIN_ID,
                             x.FirstName,
                             x.MiddleName,
                             x.SurName,
                             x.Designation,
                         })

                     }).FirstOrDefaultAsync();

                if (teachList == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Teacher Not Found";
                    _data.Result = null;
                    return _data;
                }

                _data.IsSuccess = true;
                _data.Message = "Success.";
                _data.Result = teachList;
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
        public async Task<DataReturn> teacherActivationReq(Guid LoginId, Guid teacherId)
        {
            var _data = new DataReturn();
            try
            {
                var teacherFromDB = await
                    (from sch in _db.school_Masters
                     where sch.LOGIN_ID == LoginId
                     from teach in _db.teacher_Masters
                     where teach.LOGIN_ID == teacherId && teach.SCHOOL_ID == sch.SCHOOL_ID
                     select teach).FirstOrDefaultAsync();

                if (teacherFromDB == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Teacher Not Found";
                    _data.Result = null;
                    return _data;
                }
                if (teacherFromDB.Status == "ACTIVE" || teacherFromDB.Status == "REQUEST")
                {
                    _data.IsSuccess = false;
                    _data.Message = "Already Activated / Activation Requested";
                    _data.Result = null;
                    return _data;
                }

                if (teacherFromDB.FirstName == null || teacherFromDB.FirstName == " ")
                {
                    _data.IsSuccess = false;
                    _data.Message = "Teacher profile incomplete, Kindly complete Profile before Activating.";
                    _data.Result = null;
                    return _data;
                }


                teacherFromDB.Status = "REQUEST";

                _db.teacher_Masters.Attach(teacherFromDB);
                _db.Entry(teacherFromDB).Property(x => x.Status).IsModified = true;

                TeacherActivationRequest teachActReq = new TeacherActivationRequest();

                teachActReq.TEACHER_LOGIN_ID = teacherFromDB.LOGIN_ID;
                teachActReq.ReqBy_ID = LoginId;
                teachActReq.ReqOn = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, INDIAN_ZONE).ToString("dd/MM/yyyy hh:mm tt");
                teachActReq.Status = "REQUEST_CREATED";
                teachActReq.Comment = "FRESH";

                _db.teacherActivations.Add(teachActReq);

                await _db.SaveChangesAsync();

                _data.IsSuccess = true;
                _data.Message = "Teacher Activation Request Generated.";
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
