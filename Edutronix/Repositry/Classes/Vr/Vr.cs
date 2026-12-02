using DataAccess.MSSQL_Data;
using DataModel.DTO.Request.VR;
using DataModel.DTO.Response.VR;
using DataModel.Model.User;
using Edutronix.Helper;
using Edutronix.Repositry.Interface.Vr;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Edutronix.Repositry.Classes.Vr
{
    public class Vr : IVr
    {
        private readonly ApplicationDbContext _db;
        private string secretKey;
        private static TimeZoneInfo INDIAN_ZONE = TimeZoneHelper.IndianZone;

        public Vr(ApplicationDbContext db, IConfiguration configuration)
        {
            _db = db;
            secretKey = configuration.GetValue<string>("ApiSettings:Secret");
        }

        public async Task<DataReturn> Vrlogin(VRLoginReqDTO vRLoginReqDTO)
        {
            var _data = new DataReturn();

            try
            {
                Guid uniqueId = Guid.Parse(vRLoginReqDTO.UniqueId);
                var check = await _db.device_Masters.FirstOrDefaultAsync(m => m.UniqueId == uniqueId && m.Password == vRLoginReqDTO.Password);

                if (check.Status == "NEW")
                {
                    _data.IsSuccess = false;
                    _data.Message = "New VR, Update UniqueId";
                    _data.Result = null;
                    return _data;
                }
                if (check == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "VR Headset Not Found";
                    _data.Result = null;
                    return _data;
                }
                else
                {
                    var tokenHandler = new JwtSecurityTokenHandler();
                    var key = Encoding.ASCII.GetBytes(secretKey);

                    var tokenDescriptor = new SecurityTokenDescriptor
                    {
                        Subject = new ClaimsIdentity(new Claim[]
                        {
                    new Claim("LOGIN_ID", check.UniqueId.ToString()),
                    new Claim(ClaimTypes.Role, "VRHeadset"),
                    new Claim("USER_ID", check.UserName.ToString()),
                    new Claim("SerialNumber", check.SerialNumber.ToString()),
                        }),
                        Expires = DateTime.UtcNow.AddDays(7),
                        SigningCredentials = new(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
                    };

                    var token = tokenHandler.CreateToken(tokenDescriptor);

                    VRLoginRespDTO vRLoginRespDTO = new VRLoginRespDTO()
                    {
                        UniqueId = check.UniqueId,
                        UserName = check.UserName,
                        Name = check.Name,
                        SerialNumber = check.SerialNumber,
                        Token = tokenHandler.WriteToken(token),
                        Status = check.Status,
                        ROLE = "VRHeadset",
                    };
                    check.Token = vRLoginRespDTO.Token;
                    Login_History loginHist = new Login_History
                    {
                        LOGIN_ID = check.UniqueId,
                        USER_ID = check.UserName,
                        LoginDate = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, INDIAN_ZONE).ToString("dd/M/yyyy"),
                        LoginTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, INDIAN_ZONE).ToString("HH:mm"),
                        LogoutDate = "0",
                        LogoutTime = "0",
                        Plaform = "VR Headset",
                        Browser = "Unity",
                        RequestIp = vRLoginReqDTO.RequestIp,
                    };
                    _db.device_Masters.Attach(check).Property(x => x.Token).IsModified = true;
                    _db.login_History.Add(loginHist);

                    await _db.SaveChangesAsync();

                    _data.IsSuccess = true;
                    _data.Message = "Success.";
                    _data.Result = vRLoginRespDTO;
                    return _data;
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

        public async Task<DataReturn> addUID(VRAddUIDReqDTO vRAddUIDReqDTO)
        {
            var _data = new DataReturn();
            try
            {
                Guid uniqueId = Guid.Parse(vRAddUIDReqDTO.UniqueId);

                var check = await _db.device_Masters.FirstOrDefaultAsync(m => m.UniqueId == uniqueId);
                if (check != null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "UID Allready Updated to device: " + check.SerialNumber;
                    _data.Result = null;
                    return _data;
                }
                var vrFromDb = await _db.device_Masters.FirstOrDefaultAsync(m => m.SerialNumber == vRAddUIDReqDTO.SerialNumber);
                if (vrFromDb == null)
                {
                    _data.IsSuccess = false;
                    _data.Message = "VR Device Not Found";
                    _data.Result = null;
                    return _data;
                }

                if (vrFromDb.Password != vRAddUIDReqDTO.Password)
                {
                    _data.IsSuccess = false;
                    _data.Message = "Invalid Password";
                    _data.Result = null;
                    return _data;
                }

                if (vrFromDb.Status != "NEW")
                {
                    _data.IsSuccess = false;
                    _data.Message = "VR UID Allready assigned";
                    _data.Result = null;
                    return _data;
                }


                vrFromDb.UniqueId = uniqueId;
                vrFromDb.Status = "ACTIVE";

                _db.Entry(vrFromDb).State = EntityState.Modified;
                await _db.SaveChangesAsync();

                _data.IsSuccess = true;
                _data.Message = "UID Updated Successfully for VR: " + vrFromDb.SerialNumber;
                _data.Result = "UID Updated Successfully for VR: " + vrFromDb.SerialNumber;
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
