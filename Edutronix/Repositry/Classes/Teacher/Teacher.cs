using DataAccess.MSSQL_Data;
using DataModel.DTO.Request.Teacher;
using DataModel.DTO.Response.Student;
using DataModel.DTO.Response.Teacher;
using DataModel.Model.User;
using Edutronix.Helper;
using Edutronix.Repositry.Interface.Teacher;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace Edutronix.Repositry.Classes.Teacher
{
    public class Teacher : ITeacher
    {
        private readonly ApplicationDbContext _db;
        private static TimeZoneInfo INDIAN_ZONE = TimeZoneHelper.IndianZone;
        public Teacher(ApplicationDbContext db)
        {
            _db = db;
        }
        public async Task<DataReturn> singleTeacher(Guid id)
        {
            var _data = new DataReturn();
            var response = await _db.teacher_Masters.Where(m => m.LOGIN_ID == id).FirstOrDefaultAsync();

            if (response == null)
            {
                _data.IsSuccess = false;
                _data.Message = "Teacher Not Found";
                _data.Result = null;
                return _data;
            }

            _data.IsSuccess = true;
            _data.Message = "Success.";
            _data.Result = response;
            return _data;
        }
        public async Task<DataReturn> teacherProfile(Guid Id)
        {
            var _data = new DataReturn();
            try
            {
                var teacherProfile = await (from teach in _db.teacher_Masters.Include(m => m.Classes)
                                            join login in _db.user_Logins on teach.LOGIN_ID equals login.LOGIN_ID
                                            where teach.LOGIN_ID == Id
                                            from school in _db.school_Masters
                                            where school.SCHOOL_ID == teach.SCHOOL_ID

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
        public async Task<DataReturn> updateTeacher(TeacherUpdateDTO teacherUpdateDTO)
        {
            var _data = new DataReturn();
            try
            {
                var teacherFromDb = (from t in _db.teacher_Masters
                                     where t.LOGIN_ID == teacherUpdateDTO.LOGIN_ID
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
        public async Task<DataReturn> teacherPhotoUpload(Guid teacherLoginId, IFormFile file)
        {
            var _data = new DataReturn();
            try
            {
                var teacherFromDb = (from t in _db.teacher_Masters
                                     where t.LOGIN_ID == teacherLoginId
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

        public async Task<DataReturn> classByTeacher(Guid id)
        {
            var _data = new DataReturn();
            try
            {
                var myclass = await (from teach in _db.teacher_Masters.Include(m => m.Classes)
                                     where teach.LOGIN_ID == id
                                     select teach.Classes.Select(c => new ClassByStudentDTO
                                     {
                                         CLASS_ID = c.CLASS_ID,
                                         ClassName = c.ClassName,
                                     })).ToListAsync();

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
    }
}
