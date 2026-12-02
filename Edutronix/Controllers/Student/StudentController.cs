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

        public StudentController(IStudent student)
        {
            _student = student;
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<APIResponse>> SingleStudent([FromBody] Guid id)
        {
            var apiResponse = new APIResponse();
            var response = await _student.singleStudent(id);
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

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<APIResponse>> ClassByStudent([FromBody] Guid id)
        {
            var apiResponse = new APIResponse();

            var response = await _student.classByStudent(id);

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

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<APIResponse>> ClassUpdate([FromBody] int classid)
        {
            var apiResponse = new APIResponse();
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            var LoginId = tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value;

            var response = await _student.updateClass(LoginId, classid);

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
        public async Task<ActionResult<APIResponse>> UpdateStudent([FromBody] StudentUpdateDTO studentUpdateDTO)
        {
            var apiResponse = new APIResponse();
            var response = await _student.updateStudent(studentUpdateDTO);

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
        public async Task<ActionResult<APIResponse>> StudentProfile([FromBody] Guid id)
        {
            var apiResponse = new APIResponse();
            var response = await _student.studentProfile(id);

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
        public async Task<ActionResult<APIResponse>> PhotoUpload(Guid id, IFormFile file, string person)
        {
            var apiResponse = new APIResponse();
            if (person != "S" && person != "F" && person != "M")
            {
                apiResponse.IsSuccess = false;
                apiResponse.Result = null;
                apiResponse.Messages = "Invalid Person, person must be either: 'S' for 'Student', 'F' for 'Father', 'M' for 'Mother'";
                apiResponse.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(apiResponse);
            }
            var response = await _student.photoUpload(id, file);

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
        public async Task<ActionResult<APIResponse>> DemoRequest([FromBody] Guid id)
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

            var response = await _student.demoRequest(id);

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

    }
}
