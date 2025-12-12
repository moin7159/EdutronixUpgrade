using DataModel.DTO.Request.Student;
using DataModel.DTO.Response;
using DataModel.Model.User;
using Edutronix.Repositry.Interface.Student;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Net;

namespace Edutronix.Controllers.Student
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize(Roles = "STUDENT")]
    public class StudentController : ControllerBase
    {
        private readonly IStudent _student;
        protected APIResponse _response;
        protected DataReturn _data;

        public StudentController(IStudent student)
        {
            _student = student;
            this._response = new();
            this._data = new();
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<APIResponse>> SingleStudent([FromBody] Guid id)
        {
            var response = await _student.singleStudent(id);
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

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<APIResponse>> ClassByStudent([FromBody] Guid id)
        {

            var response = await _student.classByStudent(id);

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

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<APIResponse>> ClassUpdate([FromBody] int classid)
        {
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            var LoginId = tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value;

            var response = await _student.updateClass(LoginId, classid);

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
        public async Task<ActionResult<APIResponse>> UpdateStudent([FromBody] StudentUpdateDTO studentUpdateDTO)
        {
            var response = await _student.updateStudent(studentUpdateDTO);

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
        public async Task<ActionResult<APIResponse>> StudentProfile([FromBody] Guid id)
        {
            var response = await _student.studentProfile(id);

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
        public async Task<ActionResult<APIResponse>> PhotoUpload(Guid id, IFormFile file, string person)
        {
            if (person != "S" && person != "F" && person != "M")
            {
                _response.IsSuccess = false;
                _response.Result = null;
                _response.Messages = "Invalid Person, person must be either: 'S' for 'Student', 'F' for 'Father', 'M' for 'Mother'";
                _response.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(_response);
            }
            var response = await _student.photoUpload(id, file);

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
        public async Task<ActionResult<APIResponse>> DemoRequest([FromBody] Guid id)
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

            var response = await _student.demoRequest(id);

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
