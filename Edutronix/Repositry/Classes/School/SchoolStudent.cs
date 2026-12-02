using DataAccess.MSSQL_Data;
using DataModel.DTO.Request.School;
using DataModel.DTO.Request.Student;
using DataModel.DTO.Response.Student;
using DataModel.Model.Admin;
using DataModel.Model.Student;
using DataModel.Model.User;
using Edutronix.Helper;
using Edutronix.Repositry.Interface.School;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;
namespace Edutronix.Repositry.Classes.School
{
    public class SchoolStudent : ISchoolStudent
    {
        private readonly ApplicationDbContext _db;
        private static TimeZoneInfo INDIAN_ZONE = TimeZoneHelper.IndianZone;

        public SchoolStudent(ApplicationDbContext db)
        {
            _db = db;
        }
        public async Task<DataReturn> studentList(Guid id)
        {
            var _data = new DataReturn();
            try
            {
                var studList = await (from stud in _db.student_Masters
                                      join login in _db.user_Logins on stud.LOGIN_ID equals login.LOGIN_ID
                                      join school in _db.school_Masters on stud.SCHOOL_ID equals school.SCHOOL_ID
                                      join classes in _db.class_Masters on stud.CLASS_ID equals classes.CLASS_ID into classesObj
                                      from c in classesObj.DefaultIfEmpty()
                                      where school.LOGIN_ID == id
                                      select new StudentListDTO
                                      {
                                          LOGIN_ID = stud.LOGIN_ID,
                                          USER_ID = login.USER_ID,
                                          ClassName = c.ClassName,
                                          FirstName = stud.FirstName,
                                          FatherName = stud.FatherName,
                                          SurName = stud.SurName,
                                          Contact = login.CONTACT,
                                          Email = login.EMAIL,
                                          Status = stud.Status,
                                          Photo = "/" + stud.Photo,
                                      }).OrderBy(m => m.USER_ID).ToListAsync();

                if (studList == null || !studList.Any())
                {
                    _data.IsSuccess = false;
                    _data.Message = "Student Not Found";
                    _data.Result = null;
                    return _data;
                }

                _data.IsSuccess = true;
                _data.Message = "Success.";
                _data.Result = studList;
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

        public async Task<DataReturn> studentListByClass(int classid, Guid LoginId)
        {
            var _data = new DataReturn();
            try
            {
                var studList = await (from stud in _db.student_Masters
                                      join login in _db.user_Logins on stud.LOGIN_ID equals login.LOGIN_ID
                                      join school in _db.school_Masters on stud.SCHOOL_ID equals school.SCHOOL_ID
                                      join classes in _db.class_Masters on stud.CLASS_ID equals classes.CLASS_ID into classesObj
                                      from c in classesObj.DefaultIfEmpty()
                                      where school.LOGIN_ID == LoginId && stud.CLASS_ID == classid
                                      select new StudentListDTO
                                      {
                                          LOGIN_ID = stud.LOGIN_ID,
                                          USER_ID = login.USER_ID,
                                          ClassName = c.ClassName,
                                          FirstName = stud.FirstName,
                                          FatherName = stud.FatherName,
                                          SurName = stud.SurName,
                                          Contact = login.CONTACT,
                                          Email = login.EMAIL,
                                          Status = stud.Status,
                                          Photo = "/" + stud.Photo,
                                      }).OrderBy(m => m.USER_ID).ToListAsync();

                if (studList == null || !studList.Any())
                {
                    _data.IsSuccess = false;
                    _data.Message = "Student Not Found";
                    _data.Result = null;
                    return _data;
                }

                _data.IsSuccess = true;
                _data.Message = "Success.";
                _data.Result = studList;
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
        public async Task<DataReturn> studentListByStatus(string status, Guid LoginId)
        {
            var _data = new DataReturn();
            try
            {
                var studList = await (from stud in _db.student_Masters
                                      join login in _db.user_Logins on stud.LOGIN_ID equals login.LOGIN_ID
                                      join school in _db.school_Masters on stud.SCHOOL_ID equals school.SCHOOL_ID
                                      join classes in _db.class_Masters on stud.CLASS_ID equals classes.CLASS_ID into classesObj
                                      from c in classesObj.DefaultIfEmpty()
                                      where school.LOGIN_ID == LoginId && stud.Status == status
                                      select new StudentListDTO
                                      {
                                          LOGIN_ID = stud.LOGIN_ID,
                                          USER_ID = login.USER_ID,
                                          ClassName = c.ClassName,
                                          FirstName = stud.FirstName,
                                          FatherName = stud.FatherName,
                                          SurName = stud.SurName,
                                          Contact = login.CONTACT,
                                          Email = login.EMAIL,
                                          Status = stud.Status,
                                          Photo = "/" + stud.Photo,
                                      }).OrderBy(m => m.USER_ID).ToListAsync();

                if (studList == null || !studList.Any())
                {
                    _data.IsSuccess = false;
                    _data.Message = "Student Not Found";
                    _data.Result = null;
                    return _data;
                }

                _data.IsSuccess = true;
                _data.Message = "Success.";
                _data.Result = studList;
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
        public async Task<DataReturn> addStudent(Guid LoginId, AddStudentDTO addStudentDTO)
        {
            var _data = new DataReturn();
            try
            {
                var user = await _db.user_Logins.FirstOrDefaultAsync(m => m.EMAIL.ToLower() == addStudentDTO.Email.ToLower() || m.CONTACT.ToLower() == addStudentDTO.Contact.ToLower());

                if (user != null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Email or / and Contact allready Exist";
                    _data.Result = null;
                    return _data;
                }
                var school = await _db.school_Masters.FirstOrDefaultAsync(m => m.LOGIN_ID == LoginId);
                var schoollogin = await _db.user_Logins.FirstOrDefaultAsync(m => m.LOGIN_ID == LoginId);

                int _user_count = await _db.user_Logins.CountAsync(m => m.ROLE == "STUDENT") + 11;
                var user_id = school.SCHOOL_CODE + "_S_" + _user_count.ToString();

                Guid guid = Guid.NewGuid();

                User_Login login = new()
                {
                    USER_ID = user_id,
                    LOGIN_ID = guid,
                    EMAIL = addStudentDTO.Email,
                    CONTACT = addStudentDTO.Contact,
                    PASSWORD = Otp.RandomString(8),
                    MOBILE_VERIFIED = false,
                    STATUS = "NOTACTIVE",
                    ROLE = "STUDENT",
                    CHANGE_PASSWORD = false
                };
                Student_Master student = new Student_Master();
                student.LOGIN_ID = login.LOGIN_ID;
                student.SCHOOL_ID = school.SCHOOL_ID;
                student.CLASS_ID = addStudentDTO.CLASS_ID;
                student.DIVISION_ID = 0;
                student.SESSION_ID = 0;
                student.Status = "NEW";
                student.FirstName = addStudentDTO.FirstName;
                student.SurName = addStudentDTO.SurName;
                student.Gender = addStudentDTO.Gender;

                await _db.user_Logins.AddAsync(login);
                await _db.student_Masters.AddAsync(student);
                await _db.SaveChangesAsync();

                Otp mail = new Otp();
                string subject = "User Registred with " + login.EMAIL + " on Smart Education App";
                string mailBody = "Dear User<br/><br/>You are Registred on Smart Education App for:<br/>Email: " + login.EMAIL + "<br/>Contact: " + login.CONTACT + "<br/> You can Login using your registered Email ID/Contact No. Using Password: " + login.PASSWORD + "<br/>School: " + school.SchoolName + "<br/>Unique ID: " + login.USER_ID + "<br/>Status: " + login.STATUS + "<br/><br/>Kindly verify account with OTP and change default password upon first login<br/><br/>";
                string mailids = login.EMAIL + "," + schoollogin.EMAIL + ",moin.deshmukh1@gmail.com";
                await mail.SendMailAsync(mailids, subject, mailBody);


                _data.IsSuccess = true;
                _data.Message = "Registration Successfull";
                _data.Result = "Student Added with User Id: " + login.USER_ID;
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
        public async Task<DataReturn> studentProfile(Guid studId, Guid schoolId)
        {
            var _data = new DataReturn();
            try
            {
                var studentProfile = await (from school in _db.school_Masters
                                            where school.LOGIN_ID == schoolId
                                            from stud in _db.student_Masters
                                            join login in _db.user_Logins on stud.LOGIN_ID equals login.LOGIN_ID

                                            join classes in _db.class_Masters on stud.CLASS_ID equals classes.CLASS_ID into classesObj
                                            from c in classesObj.DefaultIfEmpty()
                                            join level in _db.level_Masters on c.LEVEL_ID equals level.LEVEL_ID into levels
                                            from l in levels.DefaultIfEmpty()
                                            join session in _db.sessions_Masters on stud.SESSION_ID equals session.SESSIONS_ID into sessions
                                            from s in sessions.DefaultIfEmpty()
                                            where stud.LOGIN_ID == studId && stud.SCHOOL_ID == school.SCHOOL_ID
                                            select new StudentProfileDTO
                                            {
                                                LOGIN_ID = stud.LOGIN_ID,
                                                USER_ID = login.USER_ID,
                                                School = school.SchoolName,
                                                ClassName = c.ClassName,
                                                Level = l.LevelName,
                                                Session = s.AcademicYear,
                                                Rollno = s.RollNo,
                                                FirstName = stud.FirstName,
                                                MotherName = stud.MotherName,
                                                FatherName = stud.FatherName,
                                                SurName = stud.SurName,
                                                Gender = stud.Gender,
                                                DOB = stud.DOB,
                                                Height = stud.Height,
                                                Weight = stud.Weight,
                                                BloodGroup = stud.BloodGroup,
                                                Address = stud.Address,
                                                City = stud.City,
                                                State = stud.State,
                                                Pin = stud.Pin,
                                                Contact = login.CONTACT,
                                                AlternateContact = stud.Contact,
                                                Email = login.EMAIL,
                                                AlternateEmail = stud.Email,
                                                Remarks = stud.Remarks,
                                                Status = stud.Status,
                                                Photo = "/" + stud.Photo,
                                            }).FirstOrDefaultAsync();


                if (studentProfile == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Student Not Found";
                    _data.Result = null;
                    return _data;
                }

                DateTime mydob = DateTime.Now;

                try
                {
                    mydob = Convert.ToDateTime(studentProfile.DOB);
                }
                catch
                {

                }

                var today = DateTime.Today;
                var age = today.Year - mydob.Year;

                studentProfile.Age = age.ToString();


                _data.IsSuccess = true;
                _data.Message = "Success.";
                _data.Result = studentProfile;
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

        public async Task<DataReturn> updateStudent(Guid schoolId, StudentUpdateDTO student)
        {
            var _data = new DataReturn();
            try
            {
                var studentFromDb = await (from sch in _db.school_Masters
                                           where sch.LOGIN_ID == schoolId
                                           from s in _db.student_Masters
                                           where s.LOGIN_ID == student.LOGIN_ID && s.SCHOOL_ID == sch.SCHOOL_ID
                                           select s).FirstOrDefaultAsync();

                //var studentFromDb = await _db.student_Masters.FirstOrDefaultAsync(m => m.LOGIN_ID == student.LOGIN_ID);
                if (studentFromDb == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Student Not Found";
                    _data.Result = null;
                    return _data;
                }

                studentFromDb.FirstName = student.FirstName ?? studentFromDb.FirstName;
                studentFromDb.MotherName = student.MotherName ?? studentFromDb.MotherName;
                studentFromDb.FatherName = student.FatherName ?? studentFromDb.FatherName;
                studentFromDb.SurName = student.SurName ?? studentFromDb.SurName;
                studentFromDb.Gender = student.Gender ?? studentFromDb.Gender;
                studentFromDb.Address = student.Address ?? studentFromDb.Address;
                studentFromDb.City = student.City ?? studentFromDb.City;
                studentFromDb.State = student.State ?? studentFromDb.State;
                studentFromDb.Pin = student.Pin ?? studentFromDb.Pin;
                studentFromDb.DOB = student.DOB ?? studentFromDb.DOB;
                studentFromDb.BloodGroup = student.BloodGroup ?? studentFromDb.BloodGroup;
                studentFromDb.IDNo = student.IDNo ?? studentFromDb.IDNo;
                studentFromDb.BirthPlace = student.BirthPlace ?? studentFromDb.BirthPlace;
                studentFromDb.Nationality = student.Nationality ?? studentFromDb.Nationality;
                studentFromDb.Religion = student.Religion ?? studentFromDb.Religion;
                studentFromDb.CastCatagory = student.CastCatagory ?? studentFromDb.CastCatagory;
                studentFromDb.Cast = student.Cast ?? studentFromDb.Cast;
                studentFromDb.MotherTongue = student.MotherTongue ?? studentFromDb.MotherTongue;
                studentFromDb.AdmissionDate = student.AdmissionDate ?? studentFromDb.AdmissionDate;
                studentFromDb.Contact = student.AlternateContact ?? studentFromDb.Contact;
                studentFromDb.Email = student.AlternateEmail ?? studentFromDb.Email;
                studentFromDb.Height = student.Height ?? studentFromDb.Height;
                studentFromDb.Weight = student.Weight ?? studentFromDb.Weight;
                studentFromDb.Remarks = student.Remarks ?? studentFromDb.Remarks;

                //_db.Entry(studentFromDb).State = EntityState.Modified;
                await _db.SaveChangesAsync();

                _data.IsSuccess = true;
                _data.Message = "Student Profile Updated Successfully.";
                _data.Result = "Student Profile Updated Successfully.";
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
        public async Task<DataReturn> updateClass(Guid schoolId, UpdateClassDTO updateClassDTO)
        {
            var _data = new DataReturn();
            try
            {
                var studentFromDb = await (from sch in _db.school_Masters
                                           where sch.LOGIN_ID == schoolId
                                           from s in _db.student_Masters
                                           where s.LOGIN_ID == updateClassDTO.Student_LoginId && s.SCHOOL_ID == sch.SCHOOL_ID
                                           select s).FirstOrDefaultAsync();
                if (studentFromDb == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Student Not Found";
                    _data.Result = null;
                    return _data;
                }
                var Classfromdb = await _db.class_Masters.FindAsync(updateClassDTO.CLASS_ID);
                if (Classfromdb == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Invalid Class ID";
                    _data.Result = null;
                    return _data;
                }
                if (Classfromdb.SCHOOL_ID != studentFromDb.SCHOOL_ID)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Class ID not valid for your School ID";
                    _data.Result = null;
                    return _data;
                }

                studentFromDb.CLASS_ID = updateClassDTO.CLASS_ID;
                studentFromDb.DIVISION_ID = 0;
                studentFromDb.SESSION_ID = 0;
                _db.Entry(studentFromDb).State = EntityState.Modified;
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
        public async Task<DataReturn> studentPhotoUpload(Guid schoolId, Guid studentLoginId, IFormFile file)
        {
            var _data = new DataReturn();
            try
            {
                var studentFromDb = await (from sch in _db.school_Masters
                                           where sch.LOGIN_ID == schoolId
                                           from s in _db.student_Masters
                                           where s.LOGIN_ID == studentLoginId && s.SCHOOL_ID == sch.SCHOOL_ID
                                           select s).FirstOrDefaultAsync();


                if (studentFromDb == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Student Not Found";
                    _data.Result = null;
                    return _data;
                }
                var uid = Regex.Replace(DateTime.Now.ToString(), "[/+= :]", "");
                var ServerPath = "Uploads/" + uid + "_" + studentLoginId + ".jpg";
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
                    await file.CopyToAsync(ms);
                    var fileBytes = ms.ToArray();
                    MyImage mi = new MyImage();
                    if (mi.Compressimage(ServerPath, "", fileBytes))
                    {
                        studentFromDb.Photo = ServerPath;
                        _db.Entry(studentFromDb).State = EntityState.Modified;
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

        public async Task<DataReturn> studentActivationReq(Guid LoginId, StudentActivationReqDTO studentActivationReqDTO)
        {
            var _data = new DataReturn();
            try
            {
                var studentFromDB = await
                    (from sch in _db.school_Masters
                     where sch.LOGIN_ID == LoginId
                     from stud in _db.student_Masters
                     where stud.LOGIN_ID == studentActivationReqDTO.LOGIN_ID && stud.SCHOOL_ID == sch.SCHOOL_ID
                     select stud).FirstOrDefaultAsync();

                if (studentFromDB == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Student Not Found";
                    _data.Result = null;
                    return _data;
                }
                if (studentFromDB.Status == "ACTIVE" || studentFromDB.Status == "REQUEST")
                {
                    _data.IsSuccess = false;
                    _data.Message = "Already Activated / Activation Requested";
                    _data.Result = null;
                    return _data;
                }
                if (studentFromDB.CLASS_ID == 0)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Class Not Set. Kindly set class before Activating";
                    _data.Result = null;
                    return _data;
                }
                if (studentFromDB.FirstName == null || studentFromDB.FirstName == " ")
                {
                    _data.IsSuccess = false;
                    _data.Message = "Student profile incomplete, Kindly complete Profile before Activating";
                    _data.Result = null;
                    return _data;
                }

                Calculation calculation = new Calculation();
                var academicYear = calculation.GetAcademicYear(DateTime.Now);


                var sessionFromDb = await _db.sessions_Masters.Where(m => m.LOGIN_ID == studentFromDB.LOGIN_ID && m.AcademicYear == academicYear).FirstOrDefaultAsync();

                if (sessionFromDb == null)
                {
                    sessionFromDb = new Sessions_Master();
                    _db.sessions_Masters.Add(sessionFromDb);
                }

                sessionFromDb.LOGIN_ID = studentFromDB.LOGIN_ID;
                sessionFromDb.SCHOOL_ID = studentFromDB.SCHOOL_ID;
                sessionFromDb.CLASS_ID = studentFromDB.CLASS_ID;
                sessionFromDb.LEVEL_ID = _db.class_Masters.Where(m => m.CLASS_ID == studentFromDB.CLASS_ID).Select(m => m.LEVEL_ID).FirstOrDefault();
                sessionFromDb.RollNo = studentActivationReqDTO.RollNo;
                sessionFromDb.AcademicYear = academicYear;
                sessionFromDb.AdmissionDate = studentActivationReqDTO.AdmissionDate;
                sessionFromDb.EndDate = calculation.SessionEnd(DateTime.Now);

                //if (sessionFromDb.SESSIONS_ID != 0)
                //{
                //    _db.sessions_Masters.Attach(sessionFromDb);
                //    _db.Entry(sessionFromDb).State = EntityState.Modified;
                //}
                //else
                //{
                //    _db.sessions_Masters.Add(sessionFromDb);
                //}
                await _db.SaveChangesAsync();

                studentFromDB.SESSION_ID = sessionFromDb.SESSIONS_ID;
                studentFromDB.AdmissionDate = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, INDIAN_ZONE).ToString("dd/M/yyyy");
                studentFromDB.Status = "REQUEST";

                //_db.student_Masters.Attach(studentFromDB);
                //_db.Entry(studentFromDB).Property(x => x.DIVISION_ID).IsModified = true;
                //_db.Entry(studentFromDB).Property(x => x.SESSION_ID).IsModified = true;
                //_db.Entry(studentFromDB).Property(x => x.AdmissionDate).IsModified = true;
                //_db.Entry(studentFromDB).Property(x => x.Status).IsModified = true;

                StudentActivationRequest studActReq = new StudentActivationRequest();

                studActReq.STUDENT_LOGIN_ID = studentFromDB.LOGIN_ID;
                studActReq.SESSIONS_ID = sessionFromDb.SESSIONS_ID;
                studActReq.CLASS_ID = sessionFromDb.CLASS_ID;
                studActReq.ReqBy_ID = LoginId;
                studActReq.ReqOn = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, INDIAN_ZONE).ToString("dd/MM/yyyy hh:mm tt");
                studActReq.Status = "REQUEST_CREATED";
                studActReq.Comment = "FRESH";

                _db.studentActivations.Add(studActReq);

                await _db.SaveChangesAsync();

                _data.IsSuccess = true;
                _data.Message = "Student Activation Request Generated.";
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
