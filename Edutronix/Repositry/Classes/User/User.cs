using DataAccess.MSSQL_Data;
using DataModel.DTO;
using DataModel.DTO.Request.User;
using DataModel.DTO.Response.User;
using DataModel.Model.Admin;
using DataModel.Model.Guest;
using DataModel.Model.Professional;
using DataModel.Model.Student;
using DataModel.Model.Teacher;
using DataModel.Model.User;
using Edutronix.Helper;
using Edutronix.Repositry.Interface.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Edutronix.Repositry.Classes.User
{
    public class User : IUser
    {
        private readonly ApplicationDbContext _db;
        private string secretKey;
        private static TimeZoneInfo INDIAN_ZONE = TimeZoneHelper.IndianZone;
        Otp otp = new Otp();
        public User(ApplicationDbContext db, IConfiguration configuration)
        {
            _db = db;
            secretKey = configuration.GetValue<string>("ApiSettings:Secret");

        }


        public async Task<LoginDTO> Userlogin(LoginReqestDTO loginRequestDTO, BrowserDTO browser)
        {
            try
            {
                var check = await _db.user_Logins.FirstOrDefaultAsync(m => (m.CONTACT.ToLower() == loginRequestDTO.UserName.ToLower() || m.EMAIL.ToLower() == loginRequestDTO.UserName.ToLower() || m.USER_ID.ToLower() == loginRequestDTO.UserName.ToLower()) && m.PASSWORD == loginRequestDTO.Password);

                if (check == null)
                {
                    return null;
                }
                else
                {
                    return await CreateToken(check, loginRequestDTO, browser);
                }
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public async Task<DataReturn> UserRegistration(RegisterationRequestDTO registerationRequestDTO, BrowserDTO browser)
        {
            var _data = new DataReturn();
            try
            {

                var getcode = await _db.code_Masters.FirstOrDefaultAsync(m => m.CodeName == registerationRequestDTO.CodeName);

                if (getcode == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Invalid Code";
                    _data.Result = null;
                    return _data;
                }
                var user = _db.user_Logins.FirstOrDefault(m => m.EMAIL.ToLower() == registerationRequestDTO.Email.ToLower() || m.CONTACT.ToLower() == registerationRequestDTO.Contact.ToLower());

                if (user != null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Email or / and Contact allready Exist";
                    _data.Result = null;
                    return _data;
                }
                var school = await _db.school_Masters.FirstOrDefaultAsync(m => m.LOGIN_ID == getcode.LOGIN_ID);
                var user_id = await Create_UserId(school.SCHOOL_CODE, getcode.Role);
                Guid guid = Guid.NewGuid();

                User_Login login = new()
                {
                    USER_ID = user_id,
                    LOGIN_ID = guid,
                    EMAIL = registerationRequestDTO.Email,
                    CONTACT = registerationRequestDTO.Contact,
                    PASSWORD = registerationRequestDTO.Password,
                    MOBILE_VERIFIED = false,
                    STATUS = "NOTACTIVE",
                    ROLE = getcode.Role,
                    CHANGE_PASSWORD = true
                };

                if (getcode.Role == "STUDENT")
                {
                    Student_Master student = new Student_Master();
                    student.LOGIN_ID = login.LOGIN_ID;
                    student.SCHOOL_ID = school.SCHOOL_ID;
                    student.CLASS_ID = 0;
                    student.DIVISION_ID = 0;
                    student.SESSION_ID = 0;
                    student.Status = "NEW";

                    await _db.user_Logins.AddAsync(login);
                    await _db.student_Masters.AddAsync(student);
                    _db.SaveChanges();
                }

                if (getcode.Role == "TEACHER")
                {
                    Teacher_Master teacher = new Teacher_Master();
                    teacher.LOGIN_ID = login.LOGIN_ID;
                    teacher.SCHOOL_ID = school.SCHOOL_ID;
                    teacher.Status = "NOTACTIVE";

                    await _db.user_Logins.AddAsync(login);
                    await _db.teacher_Masters.AddAsync(teacher);
                    _db.SaveChanges();
                }

                if (getcode.Role == "PROFESSIONAL")
                {
                    Professional_Master prof = new Professional_Master();
                    prof.LOGIN_ID = login.LOGIN_ID;
                    prof.Status = "NOTACTIVE";
                    prof.RegDate = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, INDIAN_ZONE).ToString("dd/M/yyyy");

                    await _db.user_Logins.AddAsync(login);
                    await _db.professional_Masters.AddAsync(prof);
                    _db.SaveChanges();
                }
                if (getcode.Role == "EMPLOYEE")
                {
                    Employee emp = new Employee();
                    emp.LOGIN_ID = login.LOGIN_ID;
                    emp.Status = "NOTACTIVE";

                    await _db.user_Logins.AddAsync(login);
                    await _db.employees.AddAsync(emp);
                    _db.SaveChanges();
                }

                if (getcode.Role == "GUEST")
                {
                    Guest_Master guest = new Guest_Master();
                    guest.LOGIN_ID = login.LOGIN_ID;
                    guest.Status = "NOTACTIVE";
                    guest.RegDate = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, INDIAN_ZONE).ToString("dd/M/yyyy");

                    await _db.user_Logins.AddAsync(login);
                    await _db.guest_Masters.AddAsync(guest);
                    _db.SaveChanges();
                }

                LoginReqestDTO loginReqest = new LoginReqestDTO
                {
                    UserName = login.USER_ID,
                    Password = login.PASSWORD,

                };

                var response = await CreateToken(login, loginReqest, browser);

                Otp mail = new Otp();
                string subject = "User Registred with " + login.EMAIL + " on Edutronix EDUROBOTIX App";
                string mailBody = "Dear User<br/><br/>You are Registred on Edutronix EDUROBOTIX App for:<br/>Email: " + login.EMAIL + "<br/>Contact: " + login.CONTACT + "<br/> You can Login using your registered Email ID/Contact No. Using Password: " + login.PASSWORD + "<br/>School: " + school.SchoolName + "<br/>Unique ID: " + login.USER_ID + "<br/>Status: " + login.STATUS + "<br/><br/>Kindly verify account with OTP<br/><br/>";
                string mailids = login.EMAIL + "," + school.Email + ",moin.deshmukh1@gmail.com";
                await mail.SendMailAsync(mailids, subject, mailBody);

                _data.IsSuccess = true;
                _data.Message = "Registration Successfull";
                _data.Result = response;
                return _data;
            }
            catch (Exception ex)
            {
                _data.IsSuccess = false;
                _data.Message = ex.Message;
                _data.Result = ex;
                return _data;

            }
        }

        public async Task<LoginDTO> CreateToken(User_Login check, LoginReqestDTO loginRequestDTO, BrowserDTO browser)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(secretKey);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim("LOGIN_ID", check.LOGIN_ID.ToString()),
                    new Claim(ClaimTypes.Role, check.ROLE.ToString()),
                    new Claim("USER_ID", check.USER_ID.ToString()),
                }),
                Expires = DateTime.UtcNow.AddDays(7),
                SigningCredentials = new(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            LoginDTO loginResponseDTO = new LoginDTO()
            {
                USER_ID = check.USER_ID,
                LOGIN_ID = check.LOGIN_ID,
                EMAIL = check.EMAIL,
                CONTACT = check.CONTACT,
                PASSWORD = check.PASSWORD,
                CHANGE_PASSWORD = check.CHANGE_PASSWORD,
                MOBILE_VERIFIED = check.MOBILE_VERIFIED,
                STATUS = check.STATUS,
                ROLE = check.ROLE,
                TOKEN = tokenHandler.WriteToken(token),
            };

            check.TOKEN = loginResponseDTO.TOKEN;

            Login_History loginHist = new Login_History
            {
                LOGIN_ID = check.LOGIN_ID,
                USER_ID = check.USER_ID,
                LoginDate = DateTime.UtcNow.AddHours(5.30).ToString("dd/MM/yyyy"),
                LoginTime = DateTime.UtcNow.AddHours(5.30).ToString("HH:mm"),
                LogoutDate = "0",
                LogoutTime = "0",
                Plaform = browser.Plaform,
                Browser = browser.Browser,
                RequestIp = browser.RequestIp,
            };

            try
            {
                if (check.ROLE == "STUDENT")
                {
                    var student = await _db.student_Masters.FirstOrDefaultAsync(m => m.LOGIN_ID == check.LOGIN_ID);
                    if (student != null)
                    {
                        var actDate = Convert.ToDateTime(student.AdmissionDate).AddDays(2);

                        if (actDate < DateTime.Now && student.Status == "DEMO")
                        {
                            student.Status = "DEMOEXPIRE";
                            student.AdmissionDate = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, INDIAN_ZONE).ToString("dd/M/yyyy");
                            _db.Entry(student).State = EntityState.Modified;
                        }
                    }
                }

                _db.user_Logins.Attach(check).Property(x => x.TOKEN).IsModified = true;
                _db.login_History.Add(loginHist);

                await _db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine("my error  :  " + ex);
            }

            return loginResponseDTO;
        }

        public async Task<string> Create_UserId(string code, string role)
        {
            string _userID = "";



            if (role == "STUDENT")
            {
                int _user_count = LoginCount(role) + 10;
                _userID = code + "_S_" + _user_count.ToString();

            }
            if (role == "EMPLOYEE")
            {
                int _user_count = LoginCount(role) + 10;
                _userID = "ET" + "_E_" + _user_count.ToString();

            }

            if (role == "TEACHER")
            {
                int _user_count = LoginCount(role) + 10;
                _userID = code + "_T_" + _user_count.ToString();

            }
            if (role == "PROFESSIONAL")
            {
                int _user_count = LoginCount(role) + 10;
                _userID = "ET" + "_P_" + _user_count.ToString();

            }
            if (role == "GUEST")
            {
                int _user_count = LoginCount(role) + 10;
                _userID = "ET" + "_G_" + _user_count.ToString();

            }

            return _userID;
        }
        public int LoginCount(string role)
        {
            return _db.user_Logins.Count(m => m.ROLE == role) + 1;
        }

        public async Task<DataReturn> GetOTP(Guid id)
        {
            var _data = new DataReturn();
            var login = await _db.user_Logins.Where(m => m.LOGIN_ID == id).FirstOrDefaultAsync();
            if (login == null)
            {
                _data.IsSuccess = false;
                _data.Message = "User Not Found";
                _data.Result = null;
                return _data;
            }
            try
            {
                var sentotp = await otp.SendOtpAsync(login.CONTACT, login.EMAIL);
                _data.IsSuccess = true;
                _data.Message = "OTP Sent to: " + login.CONTACT + " and " + login.EMAIL;
                _data.Result = sentotp;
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

        public async Task<DataReturn> UserActivate(Guid id)
        {
            var _data = new DataReturn();
            try
            {
                var loginFromDB = await _db.user_Logins.Where(m => m.LOGIN_ID == id).FirstOrDefaultAsync();
                if (loginFromDB == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "User Not Found";
                    _data.Result = null;
                    return _data;
                }
                loginFromDB.STATUS = "ACTIVE";
                loginFromDB.MOBILE_VERIFIED = true;
                _db.Entry(loginFromDB).State = EntityState.Modified;
                await _db.SaveChangesAsync();

                Otp mail = new Otp();
                string subject = "Your Account " + loginFromDB.EMAIL + " is activated for Edutronix - Edurobotix App";
                string mailBody = "Dear User<br/><br/>Your Account for Edutronix - Edurobotix App is Activated for:<br/>Email: " + loginFromDB.EMAIL + "<br/>Contact: " + loginFromDB.CONTACT + "<br/> You can Login using your registered Email ID/Contact No. Using Password: " + loginFromDB.PASSWORD + "<br/>Unique ID: " + loginFromDB.USER_ID + "<br/>Role: " + loginFromDB.ROLE + "<br/><br/><br/>";
                string mailids = loginFromDB.EMAIL + ",moin.deshmukh1@gmail.com";
                await mail.SendMailAsync(mailids, subject, mailBody);

                _data.IsSuccess = true;
                _data.Message = "User Account Activated";
                _data.Result = null;
                return _data;
            }
            catch (Exception ex)
            {
                _data.IsSuccess = false;
                _data.Message = "Server Error: " + ex.Message;
                _data.Result = ex;
                return _data;

            }
        }

        public async Task<DataReturn> changePassword(ChangePasswordDTO changePasswordDTO)
        {
            var _data = new DataReturn();
            try
            {
                var loginFromDB = await _db.user_Logins.Where(m => m.LOGIN_ID == changePasswordDTO.LOGIN_ID).FirstOrDefaultAsync();
                if (loginFromDB == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "User Not Found";
                    _data.Result = null;
                    return _data;
                }
                if (loginFromDB.PASSWORD != changePasswordDTO.CurrentPassword)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Invalid Current Password";
                    _data.Result = null;
                    return _data;
                }

                loginFromDB.CHANGE_PASSWORD = true;
                loginFromDB.PASSWORD = changePasswordDTO.NewPassword;
                _db.Entry(loginFromDB).State = EntityState.Modified;
                await _db.SaveChangesAsync();

                Otp mail = new Otp();
                string subject = "Your Password for Account " + loginFromDB.EMAIL + " is Changed for Edutronix - Edurobotix App";
                string mailBody = "Dear User<br/><br/>Your Account Password of Edutronix - Edurobotix App is Changed for:<br/>Email: " + loginFromDB.EMAIL + "<br/>Contact: " + loginFromDB.CONTACT + "<br/> You can Login using your registered Email ID/Contact No. Using Password: " + loginFromDB.PASSWORD + "<br/>Unique ID: " + loginFromDB.USER_ID + "<br/>Role: " + loginFromDB.ROLE + "<br/><br/><br/>";
                string mailids = loginFromDB.EMAIL + ",moin.deshmukh1@gmail.com";
                await mail.SendMailAsync(mailids, subject, mailBody);

                _data.IsSuccess = true;
                _data.Message = "Password Changed Successfully.";
                _data.Result = null;
                return _data;
            }
            catch (Exception ex)
            {
                _data.IsSuccess = false;
                _data.Message = "Server Error: " + ex.Message;
                _data.Result = ex;
                return _data;

            }
        }

        public async Task<DataReturn> forgotPassword(string username)
        {
            var _data = new DataReturn();
            try
            {
                var loginFromDB = await _db.user_Logins.FirstOrDefaultAsync(m => m.CONTACT.ToLower() == username.ToLower() || m.EMAIL.ToLower() == username.ToLower() || m.USER_ID.ToLower() == username.ToLower());
                if (loginFromDB == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "User Not Found";
                    _data.Result = null;
                    return _data;
                }

                var sentotp = await otp.SendOtpAsync(loginFromDB.CONTACT, loginFromDB.EMAIL);

                OTPResponseDTO otpreponse = new OTPResponseDTO();

                otpreponse.LOGIN_ID = loginFromDB.LOGIN_ID;
                otpreponse.OTP_Key = sentotp;

                _data.IsSuccess = true;
                _data.Message = "OTP Sent to: " + loginFromDB.CONTACT + " and " + loginFromDB.EMAIL;
                _data.Result = otpreponse;
                return _data;

            }
            catch (Exception ex)
            {
                _data.IsSuccess = false;
                _data.Message = "Server Error: " + ex.Message;
                _data.Result = ex;
                return _data;

            }
        }

        public async Task<DataReturn> newPassword(Guid LOGIN_ID, string Password)
        {
            var _data = new DataReturn();
            try
            {
                var loginFromDB = await _db.user_Logins.Where(m => m.LOGIN_ID == LOGIN_ID).FirstOrDefaultAsync();
                if (loginFromDB == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "User Not Found";
                    _data.Result = null;
                    return _data;
                }

                loginFromDB.PASSWORD = Password;
                loginFromDB.MOBILE_VERIFIED = true;
                loginFromDB.CHANGE_PASSWORD = false;
                _db.Entry(loginFromDB).State = EntityState.Modified;
                await _db.SaveChangesAsync();

                Otp mail = new Otp();
                string subject = "Your Password for Account " + loginFromDB.EMAIL + " is Changed for Edutronix - Edurobotix App";
                string mailBody = "Dear User<br/><br/>Your Account Password of Edutronix - Edurobotix App is Changed for:<br/>Email: " + loginFromDB.EMAIL + "<br/>Contact: " + loginFromDB.CONTACT + "<br/> You can Login using your registered Email ID/Contact No. Using Password: " + loginFromDB.PASSWORD + "<br/>Unique ID: " + loginFromDB.USER_ID + "<br/>Role: " + loginFromDB.ROLE + "<br/><br/><br/>";
                string mailids = loginFromDB.EMAIL + ",moin.deshmukh1@gmail.com";
                await mail.SendMailAsync(mailids, subject, mailBody);

                _data.IsSuccess = true;
                _data.Message = "Password Changed Successfully.";
                _data.Result = null;
                return _data;
            }
            catch (Exception ex)
            {
                _data.IsSuccess = false;
                _data.Message = "Server Error: " + ex.Message;
                _data.Result = ex;
                return _data;

            }

        }

        public async Task<DataReturn> sessionValidate(Guid id, string token)
        {
            var _data = new DataReturn();
            try
            {
                var loginFromDB = await _db.user_Logins.Where(m => m.LOGIN_ID == id).FirstOrDefaultAsync();
                if (loginFromDB == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "User Not Found";
                    _data.Result = null;
                    return _data;
                }

                if (loginFromDB.TOKEN != token)
                {
                    _data.IsSuccess = true;
                    _data.Message = "Session Invalid, Token Not Match: Multiple Login.";
                    _data.Result = new
                    {
                        ValidSession = false
                    };
                    return _data;
                }
                if (loginFromDB.TOKEN == token)
                {
                    _data.IsSuccess = true;
                    _data.Message = "Session Valid, Token Match";
                    _data.Result = new
                    {
                        ValidSession = true
                    };
                    return _data;
                }

                _data.IsSuccess = true;
                _data.Message = "Session Valid, Token Match";
                _data.Result = new
                {
                    ValidSession = true
                };
                return _data;
            }
            catch (Exception ex)
            {
                _data.IsSuccess = false;
                _data.Message = "Server Error: " + ex.Message;
                _data.Result = ex;
                return _data;

            }

        }

        public async Task<DataReturn> changeMobile(ChangeContactDTO changeContactDTO)
        {
            var _data = new DataReturn();
            try
            {
                int checkContact = await _db.user_Logins.CountAsync(e => e.CONTACT == changeContactDTO.NewContact);
                if (checkContact > 0)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Contact No. Allready Exist";
                    _data.Result = true;
                    return _data;
                }
                var loginFromDB = await _db.user_Logins.Where(m => m.LOGIN_ID == changeContactDTO.LOGIN_ID).FirstOrDefaultAsync();
                if (loginFromDB == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "User Not Found";
                    _data.Result = null;
                    return _data;
                }
                if (loginFromDB.PASSWORD != changeContactDTO.Password)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Invalid Password";
                    _data.Result = null;
                    return _data;
                }

                var sentotp = await otp.SendOtpAsync(changeContactDTO.NewContact, loginFromDB.EMAIL);
                var mycontact = otp.Encrypt(changeContactDTO.NewContact);

                ChangeContactRespDTO changeContactRespDTO = new ChangeContactRespDTO();

                changeContactRespDTO.LOGIN_ID = loginFromDB.LOGIN_ID;
                changeContactRespDTO.OTP_Key = sentotp;
                changeContactRespDTO.Contact_key = mycontact;

                _data.IsSuccess = true;
                _data.Message = "OTP Sent to: " + changeContactDTO.NewContact + " and " + loginFromDB.EMAIL;
                _data.Result = changeContactRespDTO;
                return _data;
            }
            catch (Exception ex)
            {
                _data.IsSuccess = false;
                _data.Message = "Server Error: " + ex.Message;
                _data.Result = ex;
                return _data;

            }



        }

        public async Task<DataReturn> changeEmail(ChangeContactDTO changeContactDTO)
        {
            var _data = new DataReturn();
            try
            {
                int checkContact = await _db.user_Logins.CountAsync(e => e.EMAIL == changeContactDTO.NewContact);
                if (checkContact > 0)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Email ID Allready Exist";
                    _data.Result = true;
                    return _data;
                }
                var loginFromDB = await _db.user_Logins.Where(m => m.LOGIN_ID == changeContactDTO.LOGIN_ID).FirstOrDefaultAsync();
                if (loginFromDB == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "User Not Found";
                    _data.Result = null;
                    return _data;
                }
                if (loginFromDB.PASSWORD != changeContactDTO.Password)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Invalid Password";
                    _data.Result = null;
                    return _data;
                }

                var sentotp = await otp.SendOtpAsync(loginFromDB.CONTACT, changeContactDTO.NewContact);
                var mycontact = otp.Encrypt(changeContactDTO.NewContact);

                ChangeContactRespDTO changeContactRespDTO = new ChangeContactRespDTO();

                changeContactRespDTO.LOGIN_ID = loginFromDB.LOGIN_ID;
                changeContactRespDTO.OTP_Key = sentotp;
                changeContactRespDTO.Contact_key = mycontact;

                _data.IsSuccess = true;
                _data.Message = "OTP Sent to: " + changeContactDTO.NewContact + " and " + loginFromDB.CONTACT;
                _data.Result = changeContactRespDTO;
                return _data;
            }
            catch (Exception ex)
            {
                _data.IsSuccess = false;
                _data.Message = "Server Error: " + ex.Message;
                _data.Result = ex;
                return _data;

            }



        }
        public async Task<DataReturn> confirmChange(Guid LOGIN_ID, string contact, string type)
        {
            var _data = new DataReturn();
            try
            {
                var loginFromDB = await _db.user_Logins.Where(m => m.LOGIN_ID == LOGIN_ID).FirstOrDefaultAsync();
                if (loginFromDB == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "User Not Found";
                    _data.Result = null;
                    return _data;
                }

                if (type == "EMAIL")
                {
                    loginFromDB.EMAIL = contact;
                }

                if (type == "MOBILE")
                {
                    loginFromDB.CONTACT = contact;
                }

                loginFromDB.MOBILE_VERIFIED = true;
                loginFromDB.TOKEN = null;

                _db.Entry(loginFromDB).State = EntityState.Modified;
                await _db.SaveChangesAsync();

                Otp mail = new Otp();
                string subject = "Your Mobile No. / Email for Account " + loginFromDB.USER_ID + " is Changed for Edutronix - Edurobotix App";
                string mailBody = "Dear User<br/><br/>Your Account Mobile No. / Email of Edutronix - Edurobotix App is Changed for:<br/>Email: " + loginFromDB.EMAIL + "<br/>Contact: " + loginFromDB.CONTACT + "<br/> You can Login using your registered Email ID/Contact No. Using Password: " + loginFromDB.PASSWORD + "<br/>Unique ID: " + loginFromDB.USER_ID + "<br/>Role: " + loginFromDB.ROLE + "<br/><br/><br/>";
                string mailids = loginFromDB.EMAIL + ",moin.deshmukh1@gmail.com";
                await mail.SendMailAsync(mailids, subject, mailBody);

                _data.IsSuccess = true;
                _data.Message = "Mobile No. / Email Changed Successfully. Kindly Logout and Login again.";
                _data.Result = null;
                return _data;
            }
            catch (Exception ex)
            {
                _data.IsSuccess = false;
                _data.Message = "Server Error: " + ex.Message;
                _data.Result = ex;
                return _data;

            }
        }
    }
}
