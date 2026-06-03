using DataModel.DTO.Request.VR;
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
    public class TeacherVRController : ControllerBase
    {
        private readonly ITeacherVR _teacherVR;
        protected APIResponse _response;
        protected DataReturn _data;

        public TeacherVRController(ITeacherVR teacher)
        {
            _teacherVR = teacher;
            this._response = new();
            this._data = new();
        }

        [HttpPost]
        public async Task<ActionResult<APIResponse>> VrList([FromBody] Guid id)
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

            if (!await _teacherVR.vrMode(id))
            {
                _response.IsSuccess = false;
                _response.Result = null;
                _response.Messages = "VR mode disabled.";
                _response.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(_response);
            }
            var response = await _teacherVR.vrList(id);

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
        public async Task<ActionResult<APIResponse>> CreateGroup([FromBody] VRCreateGrpReqDTO dto)
        {
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid LoginId = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            if (LoginId != dto.TEACHER_ID)
            {
                _response.IsSuccess = false;
                _response.Result = null;
                _response.Messages = "Invalid Token / Login ID";
                _response.statusCode = HttpStatusCode.Unauthorized;
                return BadRequest(_response);
            }

            if (!await _teacherVR.vrMode(dto.TEACHER_ID))
            {
                _response.IsSuccess = false;
                _response.Result = null;
                _response.Messages = "VR mode disabled.";
                _response.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(_response);
            }
            var response = await _teacherVR.createGroup(dto);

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
        public async Task<ActionResult<APIResponse>> ListGroup([FromBody] Guid id)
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
            var response = await _teacherVR.listGroup(id);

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
        public async Task<ActionResult<APIResponse>> VrAssign([FromBody] VrAssignReqDTO vrAssignReqDTO)
        {
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid LoginId = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            if (LoginId != vrAssignReqDTO.TEACHER_ID)
            {
                _response.IsSuccess = false;
                _response.Result = null;
                _response.Messages = "Invalid Token / Login ID";
                _response.statusCode = HttpStatusCode.Unauthorized;
                return BadRequest(_response);
            }
            var response = await _teacherVR.vrAssign(vrAssignReqDTO);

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
        public async Task<ActionResult<APIResponse>> ContentAssign([FromBody] ContAssignReqDTO contAssignReqDTO)
        {
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid LoginId = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            if (LoginId != contAssignReqDTO.TEACHER_ID)
            {
                _response.IsSuccess = false;
                _response.Result = null;
                _response.Messages = "Invalid Token / Login ID";
                _response.statusCode = HttpStatusCode.Unauthorized;
                return BadRequest(_response);
            }
            var response = await _teacherVR.contAssign(contAssignReqDTO);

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
        public async Task<ActionResult<APIResponse>> StartSession([FromBody] int groupId)
        {
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid LoginId = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            var response = await _teacherVR.startSession(groupId, LoginId);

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
