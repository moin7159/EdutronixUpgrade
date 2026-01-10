using DataModel.DTO.Request.User;
using DataModel.DTO.Response;
using DataModel.DTO.Response.User;
using DataModel.Model.User;
using Edutronix.Helper;
using Edutronix.Repositry.Interface.User;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;
using System.IdentityModel.Tokens.Jwt;
using System.Net;

namespace Edutronix.Controllers.User
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUser _user;
        protected APIResponse _response;
        protected DataReturn _data;

        public UserController(IUser user)
        {
            _user = user;
            _response = new();
            _data = new();
        }

        [HttpPost]
        public async Task<ActionResult<APIResponse>> Login([FromBody] LoginReqestDTO loginReqestDTO)
        {

            if (loginReqestDTO.Platform == " " || loginReqestDTO.Platform == null)
            {
                _response.IsSuccess = false;
                _response.Result = "Invalid Platform";
                _response.Messages = "Invalid Platform";
                _response.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(_response);
            }

            BrowserDTO browser = new BrowserDTO();
            browser.RequestIp = HttpContext.Connection.RemoteIpAddress.ToString();

            if (loginReqestDTO.Platform == "WEB")
            {
                if (Request.Headers.ContainsKey("User-Agent"))
                {
                    string userAgent = Request.Headers[HeaderNames.UserAgent].ToString();

                    int position1 = userAgent.IndexOf(";") + 2;

                    string partUA = userAgent.Substring(position1);

                    int position2 = partUA.IndexOf(";");

                    browser.Plaform = "WEB " + partUA.Substring(0, position2);

                    int bindex = userAgent.LastIndexOf(") ") + 2;

                    browser.Browser = userAgent.Substring(bindex);
                }
                else
                {
                    _response.IsSuccess = false;
                    _response.Result = "Request missing USER-AGENT";
                    _response.Messages = "Request missing USER-AGENT";
                    _response.statusCode = HttpStatusCode.BadRequest;
                    return BadRequest(_response);
                }
            }
            else
            {
                browser.Plaform = loginReqestDTO.Platform;
                browser.Browser = loginReqestDTO.Platform + " APP";
            }

            var loginResponse = await _user.Userlogin(loginReqestDTO, browser);
            if (loginResponse == null)
            {
                _response.IsSuccess = false;
                _response.Result = "Username or Password Incorrect";
                _response.Messages = "Username or Password Incorrect";
                _response.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(_response);

            }

            _response.IsSuccess = true;
            _response.Result = loginResponse;
            _response.Messages = "Login Success.";
            _response.statusCode = HttpStatusCode.OK;
            return Ok(_response);
        }

        [HttpPost]
        public async Task<ActionResult<APIResponse>> Register([FromBody] RegisterationRequestDTO registerationRequestDTO)
        {
            if (registerationRequestDTO.Platform == " " || registerationRequestDTO.Platform == null)
            {
                _response.IsSuccess = false;
                _response.Result = "Invalid Platform";
                _response.Messages = "Invalid Platform";
                _response.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(_response);
            }

            BrowserDTO browser = new BrowserDTO();
            browser.RequestIp = HttpContext.Connection.RemoteIpAddress.ToString();

            if (registerationRequestDTO.Platform == "WEB")
            {
                if (Request.Headers.ContainsKey("User-Agent"))
                {
                    string userAgent = Request.Headers[HeaderNames.UserAgent].ToString();

                    int position1 = userAgent.IndexOf(";") + 2;

                    string partUA = userAgent.Substring(position1);

                    int position2 = partUA.IndexOf(";");

                    browser.Plaform = "WEB " + partUA.Substring(0, position2);

                    int bindex = userAgent.LastIndexOf(") ") + 2;

                    browser.Browser = userAgent.Substring(bindex);
                }
                else
                {
                    _response.IsSuccess = false;
                    _response.Result = "Request missing USER-AGENT";
                    _response.Messages = "Request missing USER-AGENT";
                    _response.statusCode = HttpStatusCode.BadRequest;
                    return BadRequest(_response);
                }
            }
            else
            {
                browser.Plaform = registerationRequestDTO.Platform;
                browser.Browser = registerationRequestDTO.Platform + " APP";
            }
            var response = await _user.UserRegistration(registerationRequestDTO, browser);

            if (!response.IsSuccess)
            {
                _response.IsSuccess = false;
                _response.Result = response.Message;
                _response.Messages = response.Message;
                _response.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(_response);
            }
            _response.IsSuccess = true;
            _response.Result = response.Result;
            _response.Messages = response.Message;
            _response.statusCode = HttpStatusCode.OK;

            return Ok(_response);
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<APIResponse>> GetOTP([FromBody] Guid id)
        {
            string token = await HttpContext.GetTokenAsync("access_token");

            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            var LoginId = tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value;

            if (id.ToString() != LoginId)
            {
                _response.IsSuccess = false;
                _response.Result = "Invalid ID or Token";
                _response.Messages = "Invalid ID or Token";
                _response.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(_response);
            }

            var response = await _user.GetOTP(id);

            if (!response.IsSuccess)
            {
                _response.IsSuccess = false;
                _response.Result = response.Message;
                _response.Messages = response.Message;
                _response.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(_response);
            }

            OTPResponseDTO otpreponse = new OTPResponseDTO();

            otpreponse.LOGIN_ID = id;
            otpreponse.OTP_Key = response.Result.ToString();

            _response.IsSuccess = true;
            _response.Result = otpreponse;
            _response.Messages = response.Message;
            _response.statusCode = HttpStatusCode.OK;

            return Ok(_response);
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<APIResponse>> SubmitOTP([FromBody] SubmitOtpDTO submitOtpDTO)
        {
            string token = await HttpContext.GetTokenAsync("access_token");

            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            var LoginId = tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value;

            if (submitOtpDTO.LOGIN_ID.ToString() != LoginId)
            {
                _response.IsSuccess = false;
                _response.Result = "Invalid ID or Token";
                _response.Messages = "Invalid ID or Token";
                _response.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(_response);
            }
            Otp otpobj = new Otp();

            var sentOTP = otpobj.Decrypt(submitOtpDTO.OTP_Key);

            if (sentOTP != submitOtpDTO.OTP)
            {
                _response.IsSuccess = false;
                _response.Result = "Invalid OTP";
                _response.Messages = "Invalid OTP";
                _response.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(_response);
            }

            var response = await _user.UserActivate(submitOtpDTO.LOGIN_ID);

            if (!response.IsSuccess)
            {
                _response.IsSuccess = false;
                _response.Result = response.Message;
                _response.Messages = response.Message;
                _response.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(_response);
            }
            _response.IsSuccess = true;
            _response.Result = response.Result;
            _response.Messages = response.Message;
            _response.statusCode = HttpStatusCode.OK;

            return Ok(_response);

        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<APIResponse>> ChangePassword([FromBody] ChangePasswordDTO changePasswordDTO)
        {
            if (changePasswordDTO.CurrentPassword == changePasswordDTO.NewPassword)
            {
                _response.IsSuccess = false;
                _response.Result = "Current Password and New Password can not be same.";
                _response.Messages = "Invalid ID or Token";
                _response.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(_response);
            }

            string token = await HttpContext.GetTokenAsync("access_token");

            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            var LoginId = tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value;

            if (changePasswordDTO.LOGIN_ID.ToString() != LoginId)
            {
                _response.IsSuccess = false;
                _response.Result = "Invalid ID or Token";
                _response.Messages = "Invalid ID or Token";
                _response.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(_response);
            }

            var response = await _user.changePassword(changePasswordDTO);

            if (!response.IsSuccess)
            {
                _response.IsSuccess = false;
                _response.Result = response.Message;
                _response.Messages = response.Message;
                _response.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(_response);
            }
            _response.IsSuccess = true;
            _response.Result = response.Result;
            _response.Messages = response.Message;
            _response.statusCode = HttpStatusCode.OK;

            return Ok(_response);

        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<ActionResult<APIResponse>> ForgotPassword([FromBody] string username)
        {
            var response = await _user.forgotPassword(username);

            if (!response.IsSuccess)
            {
                _response.IsSuccess = false;
                _response.Result = response.Message;
                _response.Messages = response.Message;
                _response.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(_response);
            }

            _response.IsSuccess = true;
            _response.Result = response.Result;
            _response.Messages = response.Message;
            _response.statusCode = HttpStatusCode.OK;

            return Ok(_response);

        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<ActionResult<APIResponse>> NewPassword([FromBody] NewPasswordDTO newPasswordDTO)
        {
            Otp otpobj = new Otp();

            var sentOTP = otpobj.Decrypt(newPasswordDTO.OTP_Key);

            if (newPasswordDTO.Password != newPasswordDTO.ConfirmPassword)
            {
                _response.IsSuccess = false;
                _response.Result = "New Password and Confirm Password not Maching";
                _response.Messages = "New Password and Confirm Password not Maching";
                _response.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(_response);
            }

            if (sentOTP != newPasswordDTO.OTP)
            {
                _response.IsSuccess = false;
                _response.Result = "Invalid OTP";
                _response.Messages = "Invalid OTP";
                _response.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(_response);
            }

            var response = await _user.newPassword(newPasswordDTO.LOGIN_ID, newPasswordDTO.Password);

            if (!response.IsSuccess)
            {
                _response.IsSuccess = false;
                _response.Result = response.Message;
                _response.Messages = response.Message;
                _response.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(_response);
            }
            _response.IsSuccess = true;
            _response.Result = response.Result;
            _response.Messages = response.Message;
            _response.statusCode = HttpStatusCode.OK;

            return Ok(_response);

        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<APIResponse>> SessionValidate([FromBody] Guid id)
        {
            string token = await HttpContext.GetTokenAsync("access_token");

            Console.WriteLine(token);

            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            var LoginId = tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value;

            if (id.ToString() != LoginId)
            {
                _response.IsSuccess = false;
                _response.Result = "Invalid ID or Token";
                _response.Messages = "Invalid ID or Token";
                _response.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(_response);
            }

            var response = await _user.sessionValidate(id, token);

            if (!response.IsSuccess)
            {
                _response.IsSuccess = false;
                _response.Result = response.Message;
                _response.Messages = response.Message;
                _response.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(_response);
            }
            _response.IsSuccess = true;
            _response.Result = response.Result;
            _response.Messages = response.Message;
            _response.statusCode = HttpStatusCode.OK;

            return Ok(_response);

        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<APIResponse>> ChangeMobile([FromBody] ChangeContactDTO changeContactDTO)
        {
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid IdFromToken = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            if (IdFromToken != changeContactDTO.LOGIN_ID)
            {
                _response.IsSuccess = false;
                _response.Result = null;
                _response.Messages = "Invalid Token / Login ID";
                _response.statusCode = HttpStatusCode.Unauthorized;
                return BadRequest(_response);
            }

            var response = await _user.changeMobile(changeContactDTO);

            if (!response.IsSuccess)
            {
                _response.IsSuccess = false;
                _response.Result = response.Message;
                _response.Messages = response.Message;
                _response.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(_response);
            }
            _response.IsSuccess = true;
            _response.Result = response.Result;
            _response.Messages = response.Message;
            _response.statusCode = HttpStatusCode.OK;

            return Ok(_response);

        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<APIResponse>> ChangeEmail([FromBody] ChangeContactDTO changeContactDTO)
        {
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid IdFromToken = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            if (IdFromToken != changeContactDTO.LOGIN_ID)
            {
                _response.IsSuccess = false;
                _response.Result = null;
                _response.Messages = "Invalid Token / Login ID";
                _response.statusCode = HttpStatusCode.Unauthorized;
                return BadRequest(_response);
            }

            var response = await _user.changeEmail(changeContactDTO);

            if (!response.IsSuccess)
            {
                _response.IsSuccess = false;
                _response.Result = response.Message;
                _response.Messages = response.Message;
                _response.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(_response);
            }
            _response.IsSuccess = true;
            _response.Result = response.Result;
            _response.Messages = response.Message;
            _response.statusCode = HttpStatusCode.OK;

            return Ok(_response);

        }


        [Authorize]
        [HttpPost]
        public async Task<ActionResult<APIResponse>> ConfirmChange([FromBody] ConfirmChangeReqDTO confirmChangeReqDTO)
        {
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid IdFromToken = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            if (IdFromToken != confirmChangeReqDTO.LOGIN_ID)
            {
                _response.IsSuccess = false;
                _response.Result = null;
                _response.Messages = "Invalid Token / Login ID";
                _response.statusCode = HttpStatusCode.Unauthorized;
                return BadRequest(_response);
            }
            Otp otpobj = new Otp();
            var sentOTP = otpobj.Decrypt(confirmChangeReqDTO.OTP_Key);
            var contact = otpobj.Decrypt(confirmChangeReqDTO.Contact_key);
            if (sentOTP != confirmChangeReqDTO.OTP)
            {
                _response.IsSuccess = false;
                _response.Result = "Invalid OTP";
                _response.Messages = "Invalid OTP";
                _response.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(_response);
            }
            string type = "MOBILE";
            if (contact.Contains('@'))
            {
                type = "EMAIL";
            }

            var response = await _user.confirmChange(confirmChangeReqDTO.LOGIN_ID, contact, type);

            if (!response.IsSuccess)
            {
                _response.IsSuccess = false;
                _response.Result = response.Message;
                _response.Messages = response.Message;
                _response.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(_response);
            }


            _response.IsSuccess = true;
            _response.Result = response.Result;
            _response.Messages = response.Message;
            _response.statusCode = HttpStatusCode.OK;

            return Ok(_response);

        }


        [HttpGet("/download/{fileName}")]
        public IActionResult DownloadGLB(string fileName)
        {

            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Files", fileName);

            if (!System.IO.File.Exists(filePath))
                return NotFound();

            var contentType = "application/octet-stream";
            return PhysicalFile(filePath, contentType, fileName);
        }

        [HttpGet("/Android/{fileName}")]
        public IActionResult Android(string fileName)
        {

            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Android", fileName);

            if (!System.IO.File.Exists(filePath))
                return NotFound();

            var contentType = "application/octet-stream";
            return PhysicalFile(filePath, contentType, fileName);
        }

    }
}
