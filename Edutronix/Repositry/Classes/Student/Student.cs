using DataAccess.MSSQL_Data;
using DataModel.DTO.Request.Student;
using DataModel.DTO.Response.Student;
using DataModel.Model.User;
using Edutronix.Helper;
using Edutronix.Repositry.Interface.Student;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace Edutronix.Repositry.Classes.Student
{
    public class Student : IStudent
    {
        private readonly ApplicationDbContext _db;
        private static TimeZoneInfo INDIAN_ZONE = TimeZoneHelper.IndianZone;

        public Student(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<DataReturn> singleStudent(Guid id)
        {
            var _data = new DataReturn();
            var response = await _db.student_Masters.Where(m => m.LOGIN_ID == id).FirstOrDefaultAsync();

            if (response == null)
            {
                _data.IsSuccess = false;
                _data.Message = "Student Not Found";
                _data.Result = null;
                return _data;
            }

            _data.IsSuccess = true;
            _data.Message = "Success.";
            _data.Result = response;
            return _data;
        }

        public async Task<DataReturn> updateClass(string loginid, int classid)
        {
            var _data = new DataReturn();
            try
            {
                Guid LoginID = Guid.Parse(loginid);

                var studentFromDb = await _db.student_Masters.FirstOrDefaultAsync(m => m.LOGIN_ID == LoginID);
                if (studentFromDb == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Student Not Found";
                    _data.Result = null;
                    return _data;
                }
                var Classfromdb = await _db.class_Masters.FindAsync(classid);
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

                studentFromDb.CLASS_ID = classid;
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

        public async Task<DataReturn> updateStudent(StudentUpdateDTO student)
        {
            var _data = new DataReturn();
            try
            {
                var studentFromDb = await _db.student_Masters.FirstOrDefaultAsync(m => m.LOGIN_ID == student.LOGIN_ID);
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

                _db.Entry(studentFromDb).State = EntityState.Modified;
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

        public async Task<DataReturn> studentProfile(Guid id)
        {
            var _data = new DataReturn();
            try
            {
                var studentProfile = await (from stud in _db.student_Masters
                                            join login in _db.user_Logins on stud.LOGIN_ID equals login.LOGIN_ID
                                            join school in _db.school_Masters on stud.SCHOOL_ID equals school.SCHOOL_ID
                                            join classes in _db.class_Masters on stud.CLASS_ID equals classes.CLASS_ID into classesObj
                                            from c in classesObj.DefaultIfEmpty()
                                            join level in _db.level_Masters on c.LEVEL_ID equals level.LEVEL_ID into levels
                                            from l in levels.DefaultIfEmpty()
                                            join session in _db.sessions_Masters on stud.SESSION_ID equals session.SESSIONS_ID into sessions
                                            from s in sessions.DefaultIfEmpty()
                                            where stud.LOGIN_ID == id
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

        public async Task<DataReturn> photoUpload(Guid id, IFormFile file)
        {
            var _data = new DataReturn();
            try
            {
                var StudfromDB = await _db.student_Masters.Where(m => m.LOGIN_ID == id).FirstOrDefaultAsync();

                if (StudfromDB == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Student Not Found";
                    _data.Result = null;
                    return _data;
                }
                var uid = Regex.Replace(DateTime.Now.ToString(), "[/+= :]", "");
                var ServerPath = "Uploads/" + uid + "_" + id + ".jpg";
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

                        StudfromDB.Photo = ServerPath;
                        _db.Entry(StudfromDB).State = EntityState.Modified;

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

        public async Task<DataReturn> classByStudent(Guid loginid)
        {
            var _data = new DataReturn();
            try
            {
                var myclass = await (from stud in _db.student_Masters
                                     join classes in _db.class_Masters on stud.SCHOOL_ID equals classes.SCHOOL_ID into stud_class
                                     from c in stud_class.DefaultIfEmpty()
                                     where stud.LOGIN_ID == loginid
                                     select new ClassByStudentDTO
                                     {
                                         CLASS_ID = c.CLASS_ID,
                                         ClassName = c.ClassName,
                                     }).ToListAsync();

                if (myclass == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Class Not Found";
                    _data.Result = null;
                    return _data;
                }

                _data.IsSuccess = true;
                _data.Message = "Success.";
                _data.Result = myclass;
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
        public async Task<DataReturn> demoRequest(Guid id)
        {
            var _data = new DataReturn();
            try
            {
                var result = await (from stud in _db.student_Masters
                                    join login in _db.user_Logins on stud.LOGIN_ID equals login.LOGIN_ID
                                    join school in _db.school_Masters on stud.SCHOOL_ID equals school.SCHOOL_ID
                                    join classes in _db.class_Masters on stud.CLASS_ID equals classes.CLASS_ID into classesObj
                                    from c in classesObj.DefaultIfEmpty()
                                    join loginSch in _db.user_Logins on school.LOGIN_ID equals loginSch.LOGIN_ID
                                    where stud.LOGIN_ID == id
                                    select new
                                    {
                                        stud,
                                        login,
                                        school,
                                        c,
                                        loginSch
                                    }).FirstOrDefaultAsync();

                if (result.stud == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Student Not Found";
                    _data.Result = null;
                    return _data;
                }
                if (result.stud.Status != "NEW")
                {
                    _data.IsSuccess = false;
                    _data.Message = "DEMO, not Permitted / Already Activated / Expired";
                    _data.Result = null;
                    return _data;
                }
                if (result.stud.CLASS_ID == 0)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Class Not Set. Kindly set class before Activating Demo";
                    _data.Result = null;
                    return _data;
                }
                if (result.stud.FirstName == null || result.stud.FirstName == " ")
                {
                    _data.IsSuccess = false;
                    _data.Message = "Student profile incomplete, Kindly complete Profile before Activating Demo";
                    _data.Result = null;
                    return _data;
                }

                result.stud.Status = "DEMO";
                result.stud.AdmissionDate = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, INDIAN_ZONE).ToString("dd/M/yyyy");

                _db.Entry(result.stud).State = EntityState.Modified;
                await _db.SaveChangesAsync();

                Otp mail = new Otp();
                string subject = "Smart Education App Demo Activated for " + result.c.ClassName + " class";
                string mailBody = "Hello,<br/><br/> Dear " + result.stud.FirstName + "<br/><br/>Smart Education App Demo Activated for " + result.c.ClassName + " class <br/>" +
                   "<br/>User Id: " + result.login.USER_ID +
                   "<br/>Email: " + result.login.EMAIL +
                   "<br/>Contact: " + result.login.CONTACT +
                   "<br/>Password: " + result.login.PASSWORD +
                   "<br/>School: " + result.school.SchoolName +
                   "<br/><br/><br/><br/>Regards,<br/>" + result.school.SchoolName;
                string mailids = result.login.EMAIL + "," + result.loginSch.EMAIL + ",moin.deshmukh1@gmail.com";
                await mail.SendMailAsync(mailids, subject, mailBody);

                string endDate = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow.AddDays(2), INDIAN_ZONE).ToString("dd/M/yyyy");

                _data.IsSuccess = true;
                _data.Message = "Demo Activated for 3 days upto " + endDate;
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
