using DataModel.DTO.Request.School;
using DataModel.DTO.Request.Student;
using DataModel.DTO.Response;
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
    public class TeacherStudentController : ControllerBase
    {
        private readonly ITeacherStudent _teacherStudent;

        public TeacherStudentController(ITeacherStudent teacherStudent)
        {
            _teacherStudent = teacherStudent;
        }

        [HttpPost]
        public async Task<ActionResult<APIResponse>> StudentList([FromBody] Guid id)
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

            var response = await _teacherStudent.studentList(id);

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
        public async Task<ActionResult<APIResponse>> StudentListByClass([FromBody] int classid)
        {
            var apiResponse = new APIResponse();
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid LoginId = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            var response = await _teacherStudent.studentListByClass(classid, LoginId);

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
        public async Task<ActionResult<APIResponse>> StudentListByStatus([FromBody] string status)
        {
            var apiResponse = new APIResponse();
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid LoginId = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            var response = await _teacherStudent.studentListByStatus(status, LoginId);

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
        public async Task<ActionResult<APIResponse>> AddStudent([FromBody] AddStudentDTO addStudentDTO)
        {
            var apiResponse = new APIResponse();
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid LoginId = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            var response = await _teacherStudent.addStudent(LoginId, addStudentDTO);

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
        public async Task<ActionResult<APIResponse>> StudentProfile([FromBody] Guid studId)
        {
            var apiResponse = new APIResponse();
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid schoolId = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            var response = await _teacherStudent.studentProfile(studId, schoolId);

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
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid schoolId = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            var response = await _teacherStudent.updateStudent(schoolId, studentUpdateDTO);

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
        public async Task<ActionResult<APIResponse>> UpdateClass([FromBody] UpdateClassDTO updateClassDTO)
        {
            var apiResponse = new APIResponse();
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid schoolId = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            var response = await _teacherStudent.updateClass(schoolId, updateClassDTO);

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
        public async Task<ActionResult<APIResponse>> StudentPhotoUpload(Guid studentLoginId, IFormFile file)
        {
            var apiResponse = new APIResponse();
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid teacherId = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            var response = await _teacherStudent.studentPhotoUpload(teacherId, studentLoginId, file);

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
        public async Task<ActionResult<APIResponse>> StudentActivationReq([FromBody] StudentActivationReqDTO studentActivationReqDTO)
        {
            var apiResponse = new APIResponse();
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid LoginId = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            var response = await _teacherStudent.studentActivationReq(LoginId, studentActivationReqDTO);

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
