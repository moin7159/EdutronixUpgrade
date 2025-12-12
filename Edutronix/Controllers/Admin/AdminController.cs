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
        protected APIResponse _response;
        protected DataReturn _data;

        public AdminController(IAdmin admin)
        {
            _admin = admin;
            _response = new();
            _data = new();
        }

        [HttpPost]
        public async Task<ActionResult<APIResponse>> AdminProflList([FromBody] Guid id)
        {
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid LoginId = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            if (LoginId != id)
            {
                _response.IsSuccess = false;
                _response.Result = null;
                _response.Messages = "Invalid Token / Login ID";
                _response.statusCode = HttpStatusCode.Unauthorized;
                return BadRequest(_response);
            }

            var response = await _admin.adminProflList();

            if (!response.IsSuccess)
            {
                _response.IsSuccess = false;
                _response.Result = response.Result;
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

        [HttpPost]
        public async Task<ActionResult<APIResponse>> AdminProflListByProfession([FromBody] string profession)
        {
            var response = await _admin.adminProflListByProfession(profession);

            if (!response.IsSuccess)
            {
                _response.IsSuccess = false;
                _response.Result = response.Result;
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

        [HttpPost]
        public async Task<ActionResult<APIResponse>> AdminProfProfile([FromBody] Guid Id)
        {
            var response = await _admin.adminProfProfile(Id);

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

        [HttpPost]
        public async Task<ActionResult<APIResponse>> AdminUpdateProf([FromBody] ProfessionalUpdateDTO professionalUpdateDTO)
        {
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid LoginId = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            if (LoginId != professionalUpdateDTO.LOGIN_ID)
            {
                _response.IsSuccess = false;
                _response.Result = null;
                _response.Messages = "Invalid Token / Login ID";
                _response.statusCode = HttpStatusCode.Unauthorized;
                return BadRequest(_response);
            }
            var response = await _admin.adminUpdateProf(professionalUpdateDTO);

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

        [HttpPost]
        public async Task<ActionResult<APIResponse>> AdminProfPhotoUpload(Guid professionalLoginId, IFormFile file)
        {
            var response = await _admin.adminProfPhotoUpload(professionalLoginId, file);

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

        [HttpPost]
        public async Task<ActionResult<APIResponse>> Admins([FromBody] Guid id)
        {
            _response.IsSuccess = true;
            _response.Result = id;
            _response.Messages = "Success.";
            _response.statusCode = HttpStatusCode.OK;
            return Ok(_response);
        }

        [HttpPost]
        public async Task<ActionResult<APIResponse>> StudActReqList([FromBody] Guid LoginId)
        {
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid adminId = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            if (LoginId != adminId)
            {
                _response.IsSuccess = false;
                _response.Result = null;
                _response.Messages = "Invalid Token / Login ID";
                _response.statusCode = HttpStatusCode.Unauthorized;
                return BadRequest(_response);
            }

            var response = await _admin.studActReqList();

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
        [HttpPost]

        [HttpPost]
        public async Task<ActionResult<APIResponse>> StudActReqAll([FromBody] Guid LoginId)
        {
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid adminId = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            if (LoginId != adminId)
            {
                _response.IsSuccess = false;
                _response.Result = null;
                _response.Messages = "Invalid Token / Login ID";
                _response.statusCode = HttpStatusCode.Unauthorized;
                return BadRequest(_response);
            }

            var response = await _admin.studActReqAll();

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

        [HttpPost]
        public async Task<ActionResult<APIResponse>> TeachActReqList([FromBody] Guid LoginId)
        {
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid adminId = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            if (LoginId != adminId)
            {
                _response.IsSuccess = false;
                _response.Result = null;
                _response.Messages = "Invalid Token / Login ID";
                _response.statusCode = HttpStatusCode.Unauthorized;
                return BadRequest(_response);
            }

            var response = await _admin.teachActReqList();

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

        [HttpPost]
        public async Task<ActionResult<APIResponse>> TeachActReqAll([FromBody] Guid LoginId)
        {
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid adminId = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            if (LoginId != adminId)
            {
                _response.IsSuccess = false;
                _response.Result = null;
                _response.Messages = "Invalid Token / Login ID";
                _response.statusCode = HttpStatusCode.Unauthorized;
                return BadRequest(_response);
            }

            var response = await _admin.teachActReqAll();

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

        [HttpPost]
        public async Task<ActionResult<APIResponse>> StudentActivation([FromBody] StudActReqDTO studActReqDTO)
        {
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid adminId = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            var response = await _admin.studentActivation(adminId, studActReqDTO);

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

        [HttpPost]
        public async Task<ActionResult<APIResponse>> TeacherActivation([FromBody] StudActReqDTO studActReqDTO)
        {
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid adminId = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            var response = await _admin.teacherActivation(adminId, studActReqDTO);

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

    }
}
