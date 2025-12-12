using DataModel.DTO.Request.School;
using DataModel.DTO.Response;
using DataModel.Model.User;
using Edutronix.Repositry.Interface.School;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Net;

namespace Edutronix.Controllers.School
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize(Roles = "SCHOOL")]
    public class SchoolController : ControllerBase
    {
        private readonly ISchool _school;
        protected APIResponse _response;
        protected DataReturn _data;

        public SchoolController(ISchool school)
        {
            _school = school;
            this._response = new();
            this._data = new();
        }

        [HttpPost]
        public async Task<ActionResult<APIResponse>> SchoolProfile([FromBody] Guid LoginId)
        {
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid schoolId = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            if (LoginId != schoolId)
            {
                _response.IsSuccess = false;
                _response.Result = null;
                _response.Messages = "Invalid Token / Login ID";
                _response.statusCode = HttpStatusCode.Unauthorized;
                return BadRequest(_response);
            }

            var response = await _school.schoolProfile(LoginId);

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
        public async Task<ActionResult<APIResponse>> UpdateSchool([FromBody] UpdateSchoolDTO updateSchoolDTO)
        {
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid schoolId = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            if (updateSchoolDTO.LOGIN_ID != schoolId)
            {
                _response.IsSuccess = false;
                _response.Result = null;
                _response.Messages = "Invalid Token / Login ID";
                _response.statusCode = HttpStatusCode.Unauthorized;
                return BadRequest(_response);
            }

            var response = await _school.updateSchool(updateSchoolDTO);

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
        public async Task<ActionResult<APIResponse>> ClassList([FromBody] Guid id)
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

            var response = await _school.classList(id);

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

    }

}
