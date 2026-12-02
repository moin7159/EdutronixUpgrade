using DataAccess.MSSQL_Data;
using DataModel.DTO.Request.School;
using DataModel.DTO.Response.School;
using DataModel.DTO.Response.Student;
using DataModel.Model.User;
using Edutronix.Helper;
using Edutronix.Repositry.Interface.School;
using Microsoft.EntityFrameworkCore;


namespace Edutronix.Repositry.Classes.School
{
    public class School : ISchool
    {
        private readonly ApplicationDbContext _db;
        private static TimeZoneInfo INDIAN_ZONE = TimeZoneHelper.IndianZone;

        public School(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<DataReturn> schoolProfile(Guid LoginId)
        {
            var _data = new DataReturn();
            try
            {
                var Profile = await (from school in _db.school_Masters
                                     join login in _db.user_Logins on school.LOGIN_ID equals login.LOGIN_ID
                                     where school.LOGIN_ID == LoginId
                                     select new SchoolProfileDTO
                                     {
                                         LOGIN_ID = school.LOGIN_ID,
                                         SCHOOL_CODE = school.SCHOOL_CODE,
                                         SchoolName = school.SchoolName,
                                         Address = school.Address + " " + school.City + " " + school.State + " " + school.Pin,
                                         ContactPerson = school.ContactPerson,
                                         ContactNo = login.CONTACT,
                                         AlternateContact = school.ContactNo,
                                         Email = login.EMAIL,
                                         AlternateEmail = school.Email,
                                         RegistrationNo = school.RegistrationNo,
                                         Website = school.Website,
                                         Status = school.Status,
                                         Logo = school.Logo
                                     }).FirstOrDefaultAsync();

                if (Profile == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Student Not Found";
                    _data.Result = null;
                    return _data;
                }

                _data.IsSuccess = true;
                _data.Message = "Success.";
                _data.Result = Profile;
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
        public async Task<DataReturn> updateSchool(UpdateSchoolDTO updateSchoolDTO)
        {
            var _data = new DataReturn();
            try
            {
                var schoolFromDb = await _db.school_Masters.FirstOrDefaultAsync(m => m.LOGIN_ID == updateSchoolDTO.LOGIN_ID);
                if (schoolFromDb == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "School Not Found";
                    _data.Result = null;
                    return _data;
                }

                schoolFromDb.SchoolName = updateSchoolDTO.SchoolName ?? schoolFromDb.SchoolName;
                schoolFromDb.Address = updateSchoolDTO.Address ?? schoolFromDb.Address;
                schoolFromDb.City = updateSchoolDTO.City ?? schoolFromDb.City;
                schoolFromDb.State = updateSchoolDTO.State ?? schoolFromDb.State;
                schoolFromDb.Pin = updateSchoolDTO.Pin ?? schoolFromDb.Pin;
                schoolFromDb.ContactPerson = updateSchoolDTO.ContactPerson ?? schoolFromDb.ContactPerson;
                schoolFromDb.ContactNo = updateSchoolDTO.ContactNo ?? schoolFromDb.ContactNo;
                schoolFromDb.Email = updateSchoolDTO.Email ?? schoolFromDb.Email;
                schoolFromDb.RegistrationNo = updateSchoolDTO.RegistrationNo ?? schoolFromDb.RegistrationNo;
                schoolFromDb.Website = updateSchoolDTO.Website ?? schoolFromDb.Website;

                _db.Entry(schoolFromDb).State = EntityState.Modified;
                await _db.SaveChangesAsync();

                _data.IsSuccess = true;
                _data.Message = "School Profile Updated Successfully.";
                _data.Result = "School Profile Updated Successfully.";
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
        public async Task<DataReturn> classList(Guid loginid)
        {
            var _data = new DataReturn();
            try
            {
                var myclass = await (from school in _db.school_Masters
                                     join classes in _db.class_Masters on school.SCHOOL_ID equals classes.SCHOOL_ID into schol_class
                                     from c in schol_class.DefaultIfEmpty()
                                     where school.LOGIN_ID == loginid
                                     select new ClassByStudentDTO
                                     {
                                         CLASS_ID = c.CLASS_ID,
                                         ClassName = c.ClassName,
                                     }).ToListAsync();

                if (myclass == null || !myclass.Any())
                {
                    _data.IsSuccess = false;
                    _data.Message = "Classes Not Found";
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
