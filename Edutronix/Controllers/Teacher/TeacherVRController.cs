using DataModel.DTO.Request.VR;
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
    public class TeacherVRController : ControllerBase
    {
        private readonly ITeacherVR _teacherVR;
        //protected DataReturn _data;

        public TeacherVRController(ITeacherVR teacher)
        {
            _teacherVR = teacher;
            //this._data = new();
        }

        [HttpPost]
        public async Task<ActionResult<APIResponse>> VrList([FromBody] Guid id)
        {
            var claimValue = User.FindFirst("LOGIN_ID")?.Value;

            //string token = await HttpContext.GetTokenAsync("access_token");
            //var handler = new JwtSecurityTokenHandler();
            //var jsonToken = handler.ReadToken(token);
            //var tokenS = jsonToken as JwtSecurityToken;
            //Guid LoginId = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            if (string.IsNullOrEmpty(claimValue) || !Guid.TryParse(claimValue, out Guid loginId) || loginId != id)
            {
                return Unauthorized(new APIResponse
                {
                    IsSuccess = false,
                    Result = null,
                    Messages = "Invalid Token / Login ID",
                    statusCode = HttpStatusCode.Unauthorized
                });

            }

            if (!await _teacherVR.vrMode(id))
            {
                return Unauthorized(new APIResponse
                {
                    IsSuccess = false,
                    Result = null,
                    Messages = "VR mode disabled.",
                    statusCode = HttpStatusCode.BadRequest
                });

            }
            var response = await _teacherVR.vrList(id);

            if (!response.IsSuccess)
            {
                return Unauthorized(new APIResponse
                {
                    IsSuccess = false,
                    Result = response.Result,
                    Messages = response.Message,
                    statusCode = HttpStatusCode.BadRequest
                });
            }
            return Ok(new APIResponse
            {
                IsSuccess = true,
                Result = response.Result,
                Messages = response.Message,
                statusCode = HttpStatusCode.OK
            });

        }
        [HttpPost]
        public async Task<ActionResult<APIResponse>> GroupHistory([FromBody] Guid id)
        {
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid LoginId = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            if (LoginId != id)
            {
                return BadRequest(new APIResponse
                {
                    IsSuccess = false,
                    Result = null,
                    Messages = "Invalid Token / Login ID",
                    statusCode = HttpStatusCode.Unauthorized
                });
            }
            var response = await _teacherVR.groupHistory(id);

            if (!response.IsSuccess)
            {
                return BadRequest(new APIResponse
                {
                    IsSuccess = false,
                    Result = response.Result,
                    Messages = response.Message,
                    statusCode = HttpStatusCode.BadRequest
                });
            }
            return Ok(new APIResponse
            {
                IsSuccess = true,
                Result = response.Result,
                Messages = response.Message,
                statusCode = HttpStatusCode.OK
            });
        }
        [HttpPost]
        public async Task<ActionResult<APIResponse>> HistoryByGroup([FromBody] int groupId)
        {
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid LoginId = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            var response = await _teacherVR.historyByGroup(groupId, LoginId);

            if (!response.IsSuccess)
            {
                return BadRequest(new APIResponse
                {
                    IsSuccess = false,
                    Result = response.Result,
                    Messages = response.Message,
                    statusCode = HttpStatusCode.BadRequest
                });
            }
            return Ok(new APIResponse
            {
                IsSuccess = true,
                Result = response.Result,
                Messages = response.Message,
                statusCode = HttpStatusCode.OK
            });
        }
        [HttpPost]
        public async Task<ActionResult<APIResponse>> HistoryByStudent([FromBody] Guid studentId)
        {
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid LoginId = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            var response = await _teacherVR.historyByStudent(studentId, LoginId);

            if (!response.IsSuccess)
            {
                return BadRequest(new APIResponse
                {
                    IsSuccess = false,
                    Result = response.Result,
                    Messages = response.Message,
                    statusCode = HttpStatusCode.BadRequest
                });
            }
            return Ok(new APIResponse
            {
                IsSuccess = true,
                Result = response.Result,
                Messages = response.Message,
                statusCode = HttpStatusCode.OK
            });
        }
        [HttpPost]
        public async Task<ActionResult<APIResponse>> CreateGroup([FromBody] VRCreateGrpReqDTO dto)
        {
            //string token = await HttpContext.GetTokenAsync("access_token");
            //var handler = new JwtSecurityTokenHandler();
            //var jsonToken = handler.ReadToken(token);
            //var tokenS = jsonToken as JwtSecurityToken;
            //Guid LoginId = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            var LoginId = Guid.Parse(User.FindFirst("LOGIN_ID")?.Value);

            if (LoginId != dto.TEACHER_ID)
            {
                return BadRequest(new APIResponse
                {
                    IsSuccess = false,
                    Result = null,
                    Messages = "Invalid Token / Login ID",
                    statusCode = HttpStatusCode.Unauthorized
                });
            }

            if (!await _teacherVR.vrMode(dto.TEACHER_ID))
            {
                return BadRequest(new APIResponse
                {
                    IsSuccess = false,
                    Result = null,
                    Messages = "VR mode disabled.",
                    statusCode = HttpStatusCode.BadRequest
                });
            }
            var response = await _teacherVR.createGroup(dto);

            if (!response.IsSuccess)
            {
                return BadRequest(new APIResponse
                {
                    IsSuccess = false,
                    Result = response.Result,
                    Messages = response.Message,
                    statusCode = HttpStatusCode.BadRequest
                });
            }
            return Ok(new APIResponse
            {
                IsSuccess = true,
                Result = response.Result,
                Messages = response.Message,
                statusCode = HttpStatusCode.OK
            });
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
                return BadRequest(new APIResponse
                {
                    IsSuccess = false,
                    Result = null,
                    Messages = "Invalid Token / Login ID",
                    statusCode = HttpStatusCode.Unauthorized
                });
            }
            var response = await _teacherVR.listGroup(id);

            if (!response.IsSuccess)
            {
                return BadRequest(new APIResponse
                {
                    IsSuccess = false,
                    Result = response.Result,
                    Messages = response.Message,
                    statusCode = HttpStatusCode.BadRequest
                });
            }
            return Ok(new APIResponse
            {
                IsSuccess = true,
                Result = response.Result,
                Messages = response.Message,
                statusCode = HttpStatusCode.OK
            });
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
                return BadRequest(new APIResponse
                {
                    IsSuccess = false,
                    Result = null,
                    Messages = "Invalid Token / Login ID",
                    statusCode = HttpStatusCode.Unauthorized
                });
            }
            var response = await _teacherVR.vrAssign(vrAssignReqDTO);

            if (!response.IsSuccess)
            {
                return BadRequest(new APIResponse
                {
                    IsSuccess = false,
                    Result = response.Result,
                    Messages = response.Message,
                    statusCode = HttpStatusCode.BadRequest
                });
            }
            return Ok(new APIResponse
            {
                IsSuccess = true,
                Result = response.Result,
                Messages = response.Message,
                statusCode = HttpStatusCode.OK
            });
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
                return BadRequest(new APIResponse
                {
                    IsSuccess = false,
                    Result = null,
                    Messages = "Invalid Token / Login ID",
                    statusCode = HttpStatusCode.Unauthorized
                });
            }
            var response = await _teacherVR.contAssign(contAssignReqDTO);

            if (!response.IsSuccess)
            {
                return BadRequest(new APIResponse
                {
                    IsSuccess = false,
                    Result = response.Result,
                    Messages = response.Message,
                    statusCode = HttpStatusCode.BadRequest
                });
            }
            return Ok(new APIResponse
            {
                IsSuccess = true,
                Result = response.Result,
                Messages = response.Message,
                statusCode = HttpStatusCode.OK
            });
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
                return BadRequest(new APIResponse
                {
                    IsSuccess = false,
                    Result = response.Result,
                    Messages = response.Message,
                    statusCode = HttpStatusCode.BadRequest
                });
            }
            return Ok(new APIResponse
            {
                IsSuccess = true,
                Result = response.Result,
                Messages = response.Message,
                statusCode = HttpStatusCode.OK
            });
        }
        [HttpPost]
        public async Task<ActionResult<APIResponse>> EndSession([FromBody] int groupId)
        {
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid LoginId = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            var response = await _teacherVR.endSession(groupId, LoginId);

            if (!response.IsSuccess)
            {
                return BadRequest(new APIResponse
                {
                    IsSuccess = false,
                    Result = response.Result,
                    Messages = response.Message,
                    statusCode = HttpStatusCode.BadRequest
                });
            }
            return Ok(new APIResponse
            {
                IsSuccess = true,
                Result = response.Result,
                Messages = response.Message,
                statusCode = HttpStatusCode.OK
            });
        }

        [HttpPost]
        public async Task<ActionResult<APIResponse>> RemoveGroup([FromBody] int groupId)
        {
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid LoginId = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);
            var response = await _teacherVR.removeGroup(groupId, LoginId);
            if (!response.IsSuccess)
            {
                return BadRequest(new APIResponse
                {
                    IsSuccess = false,
                    Result = response.Result,
                    Messages = response.Message,
                    statusCode = HttpStatusCode.BadRequest
                });
            }
            return Ok(new APIResponse
            {
                IsSuccess = true,
                Result = response.Result,
                Messages = response.Message,
                statusCode = HttpStatusCode.OK
            });
        }



    }
}
