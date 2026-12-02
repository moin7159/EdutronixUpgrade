using DataModel.DTO.Request.User;
using DataModel.DTO.Response;
using DataModel.DTO.Response.User;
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

        public UserController(IUser user)
        {
            _user = user;
        }

        [HttpPost]
        public async Task<ActionResult<APIResponse>> Login([FromBody] LoginReqestDTO loginReqestDTO)
        {
            var apiResponse = new APIResponse();

            if (loginReqestDTO.Platform == " " || loginReqestDTO.Platform == null)
            {
                apiResponse.IsSuccess = false;
                apiResponse.Result = "Invalid Platform";
                apiResponse.Messages = "Invalid Platform";
                apiResponse.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(apiResponse);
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
                    apiResponse.IsSuccess = false;
                    apiResponse.Result = "Request missing USER-AGENT";
                    apiResponse.Messages = "Request missing USER-AGENT";
                    apiResponse.statusCode = HttpStatusCode.BadRequest;
                    return BadRequest(apiResponse);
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
                apiResponse.IsSuccess = false;
                apiResponse.Result = "Username or Password Incorrect";
                apiResponse.Messages = "Username or Password Incorrect";
                apiResponse.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(apiResponse);

            }

            apiResponse.IsSuccess = true;
            apiResponse.Result = loginResponse;
            apiResponse.Messages = "Login Success.";
            apiResponse.statusCode = HttpStatusCode.OK;
            return Ok(apiResponse);
        }

        [HttpPost]
        public async Task<ActionResult<APIResponse>> Register([FromBody] RegisterationRequestDTO registerationRequestDTO)
        {
            var apiResponse = new APIResponse();
            if (registerationRequestDTO.Platform == " " || registerationRequestDTO.Platform == null)
            {
                apiResponse.IsSuccess = false;
                apiResponse.Result = "Invalid Platform";
                apiResponse.Messages = "Invalid Platform";
                apiResponse.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(apiResponse);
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
                    apiResponse.IsSuccess = false;
                    apiResponse.Result = "Request missing USER-AGENT";
                    apiResponse.Messages = "Request missing USER-AGENT";
                    apiResponse.statusCode = HttpStatusCode.BadRequest;
                    return BadRequest(apiResponse);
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
                apiResponse.IsSuccess = false;
                apiResponse.Result = response.Message;
                apiResponse.Messages = response.Message;
                apiResponse.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(apiResponse);
            }
            apiResponse.IsSuccess = true;
            apiResponse.Result = response.Result;
            apiResponse.Messages = response.Message;
            apiResponse.statusCode = HttpStatusCode.OK;

            return Ok(apiResponse);
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<APIResponse>> GetOTP([FromBody] Guid id)
        {
            var apiResponse = new APIResponse();
            string token = await HttpContext.GetTokenAsync("access_token");

            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            var LoginId = tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value;

            if (id.ToString() != LoginId)
            {
                apiResponse.IsSuccess = false;
                apiResponse.Result = "Invalid ID or Token";
                apiResponse.Messages = "Invalid ID or Token";
                apiResponse.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(apiResponse);
            }

            var response = await _user.GetOTP(id);

            if (!response.IsSuccess)
            {
                apiResponse.IsSuccess = false;
                apiResponse.Result = response.Message;
                apiResponse.Messages = response.Message;
                apiResponse.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(apiResponse);
            }

            OTPResponseDTO otpreponse = new OTPResponseDTO();

            otpreponse.LOGIN_ID = id;
            otpreponse.OTP_Key = response.Result.ToString();

            apiResponse.IsSuccess = true;
            apiResponse.Result = otpreponse;
            apiResponse.Messages = response.Message;
            apiResponse.statusCode = HttpStatusCode.OK;

            return Ok(apiResponse);
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<APIResponse>> SubmitOTP([FromBody] SubmitOtpDTO submitOtpDTO)
        {
            var apiResponse = new APIResponse();
            string token = await HttpContext.GetTokenAsync("access_token");

            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            var LoginId = tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value;

            if (submitOtpDTO.LOGIN_ID.ToString() != LoginId)
            {
                apiResponse.IsSuccess = false;
                apiResponse.Result = "Invalid ID or Token";
                apiResponse.Messages = "Invalid ID or Token";
                apiResponse.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(apiResponse);
            }
            Otp otpobj = new Otp();

            var sentOTP = otpobj.Decrypt(submitOtpDTO.OTP_Key);

            if (sentOTP != submitOtpDTO.OTP)
            {
                apiResponse.IsSuccess = false;
                apiResponse.Result = "Invalid OTP";
                apiResponse.Messages = "Invalid OTP";
                apiResponse.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(apiResponse);
            }

            var response = await _user.UserActivate(submitOtpDTO.LOGIN_ID);

            if (!response.IsSuccess)
            {
                apiResponse.IsSuccess = false;
                apiResponse.Result = response.Message;
                apiResponse.Messages = response.Message;
                apiResponse.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(apiResponse);
            }
            apiResponse.IsSuccess = true;
            apiResponse.Result = response.Result;
            apiResponse.Messages = response.Message;
            apiResponse.statusCode = HttpStatusCode.OK;

            return Ok(apiResponse);
        }


        [Authorize]
        [HttpPost]
        public async Task<ActionResult<APIResponse>> ChangePassword([FromBody] ChangePasswordDTO changePasswordDTO)
        {
            var apiResponse = new APIResponse();
            if (changePasswordDTO.CurrentPassword == changePasswordDTO.NewPassword)
            {
                apiResponse.IsSuccess = false;
                apiResponse.Result = "Current Password and New Password can not be same.";
                apiResponse.Messages = "Invalid ID or Token";
                apiResponse.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(apiResponse);
            }

            string token = await HttpContext.GetTokenAsync("access_token");

            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            var LoginId = tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value;

            if (changePasswordDTO.LOGIN_ID.ToString() != LoginId)
            {
                apiResponse.IsSuccess = false;
                apiResponse.Result = "Invalid ID or Token";
                apiResponse.Messages = "Invalid ID or Token";
                apiResponse.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(apiResponse);
            }

            var response = await _user.changePassword(changePasswordDTO);

            if (!response.IsSuccess)
            {
                apiResponse.IsSuccess = false;
                apiResponse.Result = response.Message;
                apiResponse.Messages = response.Message;
                apiResponse.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(apiResponse);
            }
            apiResponse.IsSuccess = true;
            apiResponse.Result = response.Result;
            apiResponse.Messages = response.Message;
            apiResponse.statusCode = HttpStatusCode.OK;

            return Ok(apiResponse);
        }


        [AllowAnonymous]
        [HttpPost]
        public async Task<ActionResult<APIResponse>> ForgotPassword([FromBody] string username)
        {
            var apiResponse = new APIResponse();
            var response = await _user.forgotPassword(username);

            if (!response.IsSuccess)
            {
                apiResponse.IsSuccess = false;
                apiResponse.Result = response.Message;
                apiResponse.Messages = response.Message;
                apiResponse.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(apiResponse);
            }

            apiResponse.IsSuccess = true;
            apiResponse.Result = response.Result;
            apiResponse.Messages = response.Message;
            apiResponse.statusCode = HttpStatusCode.OK;

            return Ok(apiResponse);
        }


        [AllowAnonymous]
        [HttpPost]
        public async Task<ActionResult<APIResponse>> NewPassword([FromBody] NewPasswordDTO newPasswordDTO)
        {
            var apiResponse = new APIResponse();
            Otp otpobj = new Otp();

            var sentOTP = otpobj.Decrypt(newPasswordDTO.OTP_Key);

            if (newPasswordDTO.Password != newPasswordDTO.ConfirmPassword)
            {
                apiResponse.IsSuccess = false;
                apiResponse.Result = "New Password and Confirm Password not Maching";
                apiResponse.Messages = "New Password and Confirm Password not Maching";
                apiResponse.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(apiResponse);
            }

            if (sentOTP != newPasswordDTO.OTP)
            {
                apiResponse.IsSuccess = false;
                apiResponse.Result = "Invalid OTP";
                apiResponse.Messages = "Invalid OTP";
                apiResponse.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(apiResponse);
            }

            var response = await _user.newPassword(newPasswordDTO.LOGIN_ID, newPasswordDTO.Password);

            if (!response.IsSuccess)
            {
                apiResponse.IsSuccess = false;
                apiResponse.Result = response.Message;
                apiResponse.Messages = response.Message;
                apiResponse.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(apiResponse);
            }
            apiResponse.IsSuccess = true;
            apiResponse.Result = response.Result;
            apiResponse.Messages = response.Message;
            apiResponse.statusCode = HttpStatusCode.OK;

            return Ok(apiResponse);
        }


        [Authorize]
        [HttpPost]
        public async Task<ActionResult<APIResponse>> SessionValidate([FromBody] Guid id)
        {
            var apiResponse = new APIResponse();
            string token = await HttpContext.GetTokenAsync("access_token");

            Console.WriteLine(token);

            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            var LoginId = tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value;

            if (id.ToString() != LoginId)
            {
                apiResponse.IsSuccess = false;
                apiResponse.Result = "Invalid ID or Token";
                apiResponse.Messages = "Invalid ID or Token";
                apiResponse.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(apiResponse);
            }

            var response = await _user.sessionValidate(id, token);

            if (!response.IsSuccess)
            {
                apiResponse.IsSuccess = false;
                apiResponse.Result = response.Message;
                apiResponse.Messages = response.Message;
                apiResponse.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(apiResponse);
            }
            apiResponse.IsSuccess = true;
            apiResponse.Result = response.Result;
            apiResponse.Messages = response.Message;
            apiResponse.statusCode = HttpStatusCode.OK;

            return Ok(apiResponse);
        }


        [Authorize]
        [HttpPost]
        public async Task<ActionResult<APIResponse>> ChangeMobile([FromBody] ChangeContactDTO changeContactDTO)
        {
            var apiResponse = new APIResponse();
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid IdFromToken = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            if (IdFromToken != changeContactDTO.LOGIN_ID)
            {
                apiResponse.IsSuccess = false;
                apiResponse.Result = null;
                apiResponse.Messages = "Invalid Token / Login ID";
                apiResponse.statusCode = HttpStatusCode.Unauthorized;
                return BadRequest(apiResponse);
            }

            var response = await _user.changeMobile(changeContactDTO);

            if (!response.IsSuccess)
            {
                apiResponse.IsSuccess = false;
                apiResponse.Result = response.Message;
                apiResponse.Messages = response.Message;
                apiResponse.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(apiResponse);
            }
            apiResponse.IsSuccess = true;
            apiResponse.Result = response.Result;
            apiResponse.Messages = response.Message;
            apiResponse.statusCode = HttpStatusCode.OK;

            return Ok(apiResponse);
        }


        [Authorize]
        [HttpPost]
        public async Task<ActionResult<APIResponse>> ChangeEmail([FromBody] ChangeContactDTO changeContactDTO)
        {
            var apiResponse = new APIResponse();
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid IdFromToken = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            if (IdFromToken != changeContactDTO.LOGIN_ID)
            {
                apiResponse.IsSuccess = false;
                apiResponse.Result = null;
                apiResponse.Messages = "Invalid Token / Login ID";
                apiResponse.statusCode = HttpStatusCode.Unauthorized;
                return BadRequest(apiResponse);
            }

            var response = await _user.changeEmail(changeContactDTO);

            if (!response.IsSuccess)
            {
                apiResponse.IsSuccess = false;
                apiResponse.Result = response.Message;
                apiResponse.Messages = response.Message;
                apiResponse.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(apiResponse);
            }
            apiResponse.IsSuccess = true;
            apiResponse.Result = response.Result;
            apiResponse.Messages = response.Message;
            apiResponse.statusCode = HttpStatusCode.OK;

            return Ok(apiResponse);
        }



        [Authorize]
        [HttpPost]
        public async Task<ActionResult<APIResponse>> ConfirmChange([FromBody] ConfirmChangeReqDTO confirmChangeReqDTO)
        {
            var apiResponse = new APIResponse();
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid IdFromToken = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            if (IdFromToken != confirmChangeReqDTO.LOGIN_ID)
            {
                apiResponse.IsSuccess = false;
                apiResponse.Result = null;
                apiResponse.Messages = "Invalid Token / Login ID";
                apiResponse.statusCode = HttpStatusCode.Unauthorized;
                return BadRequest(apiResponse);
            }
            Otp otpobj = new Otp();
            var sentOTP = otpobj.Decrypt(confirmChangeReqDTO.OTP_Key);
            var contact = otpobj.Decrypt(confirmChangeReqDTO.Contact_key);
            if (sentOTP != confirmChangeReqDTO.OTP)
            {
                apiResponse.IsSuccess = false;
                apiResponse.Result = "Invalid OTP";
                apiResponse.Messages = "Invalid OTP";
                apiResponse.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(apiResponse);
            }
            string type = "MOBILE";
            if (contact.Contains('@'))
            {
                type = "EMAIL";
            }

            var response = await _user.confirmChange(confirmChangeReqDTO.LOGIN_ID, contact, type);

            if (!response.IsSuccess)
            {
                apiResponse.IsSuccess = false;
                apiResponse.Result = response.Message;
                apiResponse.Messages = response.Message;
                apiResponse.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(apiResponse);
            }


            apiResponse.IsSuccess = true;
            apiResponse.Result = response.Result;
            apiResponse.Messages = response.Message;
            apiResponse.statusCode = HttpStatusCode.OK;

            return Ok(apiResponse);
        }



        [HttpGet("/download/{*fileName}")]
        public IActionResult DownloadGLB(string fileName)
        {
            var baseFolder = Path.Combine(Directory.GetCurrentDirectory(), "Files");
            var filePath = Path.GetFullPath(Path.Combine(baseFolder, fileName));

            if (!filePath.StartsWith(baseFolder))
                return BadRequest();

            if (!System.IO.File.Exists(filePath))
                return NotFound();

            return PhysicalFile(filePath, "application/octet-stream", Path.GetFileName(filePath));
        }

        [HttpGet("/Android/{*fileName}")]
        public IActionResult Android(string fileName)
        {
            var baseFolder = Path.Combine(Directory.GetCurrentDirectory(), "Android");
            var filePath = Path.GetFullPath(Path.Combine(baseFolder, fileName));

            if (!filePath.StartsWith(baseFolder))
                return BadRequest();

            if (!System.IO.File.Exists(filePath))
                return NotFound();

            return PhysicalFile(filePath, "application/octet-stream", Path.GetFileName(filePath));
        }

    }
}
