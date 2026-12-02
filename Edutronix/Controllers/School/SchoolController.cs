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

        public SchoolController(ISchool school)
        {
            _school = school;
        }

        [HttpPost]
        public async Task<ActionResult<APIResponse>> SchoolProfile([FromBody] Guid LoginId)
        {
            var apiResponse = new APIResponse();
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid schoolId = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            if (LoginId != schoolId)
            {
                apiResponse.IsSuccess = false;
                apiResponse.Result = null;
                apiResponse.Messages = "Invalid Token / Login ID";
                apiResponse.statusCode = HttpStatusCode.Unauthorized;
                return BadRequest(apiResponse);
            }

            var response = await _school.schoolProfile(LoginId);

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
        public async Task<ActionResult<APIResponse>> UpdateSchool([FromBody] UpdateSchoolDTO updateSchoolDTO)
        {
            var apiResponse = new APIResponse();
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid schoolId = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            if (updateSchoolDTO.LOGIN_ID != schoolId)
            {
                apiResponse.IsSuccess = false;
                apiResponse.Result = null;
                apiResponse.Messages = "Invalid Token / Login ID";
                apiResponse.statusCode = HttpStatusCode.Unauthorized;
                return BadRequest(apiResponse);
            }

            var response = await _school.updateSchool(updateSchoolDTO);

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
        public async Task<ActionResult<APIResponse>> ClassList([FromBody] Guid id)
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

            var response = await _school.classList(id);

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
