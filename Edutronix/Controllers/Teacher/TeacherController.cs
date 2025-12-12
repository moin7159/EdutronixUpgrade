using DataModel.DTO.Request.Teacher;
using DataModel.DTO.Response;
using DataModel.Model.User;
using Edutronix.Repositry.Interface.Teacher;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Net;

namespace Edutronix.Controllers.Teacher
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize(Roles = "TEACHER")]
    public class TeacherController : ControllerBase
    {
        private readonly ITeacher _teacher;
        protected APIResponse _response;
        protected DataReturn _data;

        public TeacherController(ITeacher teacher)
        {
            _teacher = teacher;
            this._response = new();
            this._data = new();
        }

        [HttpPost]
        public async Task<ActionResult<APIResponse>> SingleTeacher([FromBody] Guid id)
        {
            var response = await _teacher.singleTeacher(id);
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
        public async Task<ActionResult<APIResponse>> TeacherProfile([FromBody] Guid Id)
        {
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid LoginId = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            if (LoginId != Id)
            {
                _response.IsSuccess = false;
                _response.Result = null;
                _response.Messages = "Invalid Token / Login ID";
                _response.statusCode = HttpStatusCode.Unauthorized;
                return BadRequest(_response);
            }


            var response = await _teacher.teacherProfile(Id);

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
        public async Task<ActionResult<APIResponse>> UpdateTeacher([FromBody] TeacherUpdateDTO teacherUpdateDTO)
        {
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid LoginId = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            if (LoginId != teacherUpdateDTO.LOGIN_ID)
            {
                _response.IsSuccess = false;
                _response.Result = null;
                _response.Messages = "Invalid Token / Login ID";
                _response.statusCode = HttpStatusCode.Unauthorized;
                return BadRequest(_response);
            }
            var response = await _teacher.updateTeacher(teacherUpdateDTO);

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
        public async Task<ActionResult<APIResponse>> TeacherPhotoUpload(Guid teacherLoginId, IFormFile file)
        {
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid LoginId = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            if (LoginId != teacherLoginId)
            {
                _response.IsSuccess = false;
                _response.Result = null;
                _response.Messages = "Invalid Token / Login ID";
                _response.statusCode = HttpStatusCode.Unauthorized;
                return BadRequest(_response);
            }
            var response = await _teacher.teacherPhotoUpload(teacherLoginId, file);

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
        public async Task<ActionResult<APIResponse>> ClassByTeacher([FromBody] Guid id)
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

            var response = await _teacher.classByTeacher(id);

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
