using DataModel.DTO.Request.Admin;
using DataModel.DTO.Request.Professional;
using DataModel.DTO.Response;
using DataModel.Model.User;
using Edutronix.Repositry.Interface.Admin;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Net;

namespace Edutronix.Controllers.Admin
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize(Roles = "ADMIN")]

    public class AdminController : ControllerBase
    {
        private readonly IAdmin _admin;

        public AdminController(IAdmin admin)
        {
            _admin = admin;
        }

        [HttpPost]
        public async Task<ActionResult<APIResponse>> AdminProflList([FromBody] Guid id)
        {
            var apiResponse = new APIResponse();
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid LoginId = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            if (LoginId != id)
            {
                apiResponse.IsSuccess = false;
                apiResponse.Result = null;
                apiResponse.Messages = "Invalid Token / Login ID";
                apiResponse.statusCode = HttpStatusCode.Unauthorized;
                return BadRequest(apiResponse);
            }

            var response = await _admin.adminProflList();

            if (!response.IsSuccess)
            {
                apiResponse.IsSuccess = false;
                apiResponse.Result = response.Result;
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

        [HttpPost]
        public async Task<ActionResult<APIResponse>> AdminProflListByProfession([FromBody] string profession)
        {
            var apiResponse = new APIResponse();
            var response = await _admin.adminProflListByProfession(profession);

            if (!response.IsSuccess)
            {
                apiResponse.IsSuccess = false;
                apiResponse.Result = response.Result;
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

        [HttpPost]
        public async Task<ActionResult<APIResponse>> AdminProfProfile([FromBody] Guid Id)
        {
            var apiResponse = new APIResponse();
            var response = await _admin.adminProfProfile(Id);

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

        [HttpPost]
        public async Task<ActionResult<APIResponse>> AdminUpdateProf([FromBody] ProfessionalUpdateDTO professionalUpdateDTO)
        {
            var apiResponse = new APIResponse();
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid LoginId = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            if (LoginId != professionalUpdateDTO.LOGIN_ID)
            {
                apiResponse.IsSuccess = false;
                apiResponse.Result = null;
                apiResponse.Messages = "Invalid Token / Login ID";
                apiResponse.statusCode = HttpStatusCode.Unauthorized;
                return BadRequest(apiResponse);
            }
            var response = await _admin.adminUpdateProf(professionalUpdateDTO);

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


        [HttpPost]
        public async Task<ActionResult<APIResponse>> AdminProfPhotoUpload(Guid professionalLoginId, IFormFile file)
        {
            var apiResponse = new APIResponse();
            var response = await _admin.adminProfPhotoUpload(professionalLoginId, file);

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


        [HttpPost]
        public async Task<ActionResult<APIResponse>> Admins([FromBody] Guid id)
        {
            var apiResponse = new APIResponse();
            apiResponse.IsSuccess = true;
            apiResponse.Result = id;
            apiResponse.Messages = "Success.";
            apiResponse.statusCode = HttpStatusCode.OK;
            return Ok(apiResponse);
        }

        [HttpPost]
        public async Task<ActionResult<APIResponse>> StudActReqList([FromBody] Guid LoginId)
        {
            var apiResponse = new APIResponse();
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid adminId = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            if (LoginId != adminId)
            {
                apiResponse.IsSuccess = false;
                apiResponse.Result = null;
                apiResponse.Messages = "Invalid Token / Login ID";
                apiResponse.statusCode = HttpStatusCode.Unauthorized;
                return BadRequest(apiResponse);
            }

            var response = await _admin.studActReqList();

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


        [HttpPost]
        public async Task<ActionResult<APIResponse>> StudActReqAll([FromBody] Guid LoginId)
        {
            var apiResponse = new APIResponse();
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid adminId = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            if (LoginId != adminId)
            {
                apiResponse.IsSuccess = false;
                apiResponse.Result = null;
                apiResponse.Messages = "Invalid Token / Login ID";
                apiResponse.statusCode = HttpStatusCode.Unauthorized;
                return BadRequest(apiResponse);
            }

            var response = await _admin.studActReqAll();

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

        [HttpPost]
        public async Task<ActionResult<APIResponse>> TeachActReqList([FromBody] Guid LoginId)
        {
            var apiResponse = new APIResponse();
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid adminId = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            if (LoginId != adminId)
            {
                apiResponse.IsSuccess = false;
                apiResponse.Result = null;
                apiResponse.Messages = "Invalid Token / Login ID";
                apiResponse.statusCode = HttpStatusCode.Unauthorized;
                return BadRequest(apiResponse);
            }

            var response = await _admin.teachActReqList();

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

        [HttpPost]
        public async Task<ActionResult<APIResponse>> TeachActReqAll([FromBody] Guid LoginId)
        {
            var apiResponse = new APIResponse();
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid adminId = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            if (LoginId != adminId)
            {
                apiResponse.IsSuccess = false;
                apiResponse.Result = null;
                apiResponse.Messages = "Invalid Token / Login ID";
                apiResponse.statusCode = HttpStatusCode.Unauthorized;
                return BadRequest(apiResponse);
            }

            var response = await _admin.teachActReqAll();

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

        [HttpPost]
        public async Task<ActionResult<APIResponse>> StudentActivation([FromBody] StudActReqDTO studActReqDTO)
        {
            var apiResponse = new APIResponse();
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid adminId = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            var response = await _admin.studentActivation(adminId, studActReqDTO);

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

        [HttpPost]
        public async Task<ActionResult<APIResponse>> TeacherActivation([FromBody] StudActReqDTO studActReqDTO)
        {
            var apiResponse = new APIResponse();
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid adminId = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            var response = await _admin.teacherActivation(adminId, studActReqDTO);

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

    }
}
