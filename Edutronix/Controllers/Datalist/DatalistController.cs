using DataModel.DTO.Response;
using Edutronix.Repositry.Interface.Datalist;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;
using System.IdentityModel.Tokens.Jwt;
using System.Net;

namespace Edutronix.Controllers.Datalist
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class DatalistController : ControllerBase
    {
        private readonly IDatalist _datalist;

        public DatalistController(IDatalist datalist)
        {
            _datalist = datalist;
        }
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<APIResponse>> StateList()
        {
            var apiResponse = new APIResponse();
            var response = await _datalist.stateList();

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

        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<APIResponse>> CountryList()
        {
            var apiResponse = new APIResponse();
            var response = await _datalist.countryList();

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

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<APIResponse>> CastList()
        {
            var apiResponse = new APIResponse();
            var response = await _datalist.castList();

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

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<APIResponse>> GenderList()
        {
            var apiResponse = new APIResponse();
            var response = await _datalist.genderList();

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

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<APIResponse>> GovernmentIDList()
        {
            var apiResponse = new APIResponse();
            var response = await _datalist.governmentIDList();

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

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<APIResponse>> BloodGroupIDList()
        {
            var apiResponse = new APIResponse();
            var response = await _datalist.bloodGroupIDList();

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

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<APIResponse>> OccupationsList()
        {
            var apiResponse = new APIResponse();
            var response = await _datalist.occupationsList();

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

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<APIResponse>> ProfessionList()
        {
            var apiResponse = new APIResponse();
            var response = await _datalist.professionList();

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

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<APIResponse>> QualificationList()
        {
            var apiResponse = new APIResponse();
            var response = await _datalist.qualificationList();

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

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<APIResponse>> ReligionList()
        {
            var apiResponse = new APIResponse();
            var response = await _datalist.religionList();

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
        [HttpGet]
        public async Task<ActionResult<APIResponse>> ContentTypeList()
        {
            var apiResponse = new APIResponse();
            var response = await _datalist.contentTypeList();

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

        [Authorize(Roles = "ADMIN, SCHOOL, FRANCHISE, TEACHER")]
        [HttpGet]
        public async Task<ActionResult<APIResponse>> StatusList()
        {
            var apiResponse = new APIResponse();
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            string role = tokenS.Claims.First(claim => claim.Type == "role").Value;

            int level = role switch
            {
                "ADMIN" => 1,
                "FRANCHISE" => 2,
                "SCHOOL" => 3,
                "TEACHER" => 4,
                "STUDENT" => 5,
                _ => 0
            };
            var response = await _datalist.statusList(level);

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

        [Authorize(Roles = "ADMIN, SCHOOL, FRANCHISE")]
        [HttpGet]
        public async Task<ActionResult<APIResponse>> DesignationList()
        {
            var apiResponse = new APIResponse();
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            string role = tokenS.Claims.First(claim => claim.Type == "role").Value;

            int level = role switch
            {
                "ADMIN" => 1,
                "FRANCHISE" => 2,
                "SCHOOL" => 3,
                "TEACHER" => 4,
                "STUDENT" => 5,
                _ => 0
            };

            var response = await _datalist.designationList(level);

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

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<APIResponse>> GetIP()
        {
            var apiResponse = new APIResponse();
            apiResponse.IsSuccess = true;
            apiResponse.Result = HttpContext.Connection.RemoteIpAddress.ToString();
            apiResponse.Messages = "Success.";
            apiResponse.statusCode = HttpStatusCode.OK;
            return Ok(apiResponse);
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<APIResponse>> GetUserAgent()
        {
            var apiResponse = new APIResponse();
            apiResponse.IsSuccess = true;
            apiResponse.Result = Request.Headers[HeaderNames.UserAgent].ToString();
            apiResponse.Messages = "Success.";
            apiResponse.statusCode = HttpStatusCode.OK;
            return Ok(apiResponse);
        }
    }
}
