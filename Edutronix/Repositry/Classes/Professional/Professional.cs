using DataAccess.MSSQL_Data;
using DataModel.DTO.Request.Professional;
using DataModel.DTO.Response.Professional;
using DataModel.Model.User;
using Edutronix.Helper;
using Edutronix.Repositry.Interface.Professional;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace Edutronix.Repositry.Classes.Professional
{
    public class Professional : IProfessional
    {
        private readonly ApplicationDbContext _db;
        private static TimeZoneInfo INDIAN_ZONE = TimeZoneHelper.IndianZone;

        public Professional(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<DataReturn> singleProfessional(Guid id)
        {
            var _data = new DataReturn();
            var response = await _db.professional_Masters.Where(m => m.LOGIN_ID == id).FirstOrDefaultAsync();

            if (response == null)
            {
                _data.IsSuccess = false;
                _data.Message = "Professional Not Found";
                _data.Result = null;
                return _data;
            }

            _data.IsSuccess = true;
            _data.Message = "Success.";
            _data.Result = response;
            return _data;
        }

        public async Task<DataReturn> professionalProfile(Guid Id)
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

        public async Task<DataReturn> updateProfessional(ProfessionalUpdateDTO professionalUpdateDTO)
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

        public async Task<DataReturn> professionalPhotoUpload(Guid professionalLoginId, IFormFile file)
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

        public async Task<DataReturn> professionalList(Guid id)
        {
            var _data = new DataReturn();
            try
            {
                var profList = await (from prof in _db.professional_Masters
                                      join login in _db.user_Logins on prof.LOGIN_ID equals login.LOGIN_ID
                                      where prof.LOGIN_ID == id
                                      select new ProfListDTO
                                      {
                                          LOGIN_ID = prof.LOGIN_ID,
                                          FirstName = prof.FirstName,
                                          MiddleName = prof.MiddleName,
                                          SurName = prof.SurName,
                                          City = prof.City,
                                          State = prof.State,
                                          Qualification = prof.Qualification,
                                          Profession = prof.Profession,
                                          Designation = prof.Designation,
                                          Organization = prof.Organization,
                                          Photo = "/" + prof.Photo,
                                      }).ToListAsync();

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

        public async Task<DataReturn> profListByProfession(string profession)
        {
            var _data = new DataReturn();
            try
            {
                var profList = await (from prof in _db.professional_Masters
                                      join login in _db.user_Logins on prof.LOGIN_ID equals login.LOGIN_ID
                                      where prof.Profession == profession
                                      select new ProfListDTO
                                      {
                                          LOGIN_ID = prof.LOGIN_ID,
                                          FirstName = prof.FirstName,
                                          MiddleName = prof.MiddleName,
                                          SurName = prof.SurName,
                                          City = prof.City,
                                          State = prof.State,
                                          Qualification = prof.Qualification,
                                          Profession = prof.Profession,
                                          Designation = prof.Designation,
                                          Organization = prof.Organization,
                                          Photo = "/" + prof.Photo,
                                      }).ToListAsync();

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
    }
}
