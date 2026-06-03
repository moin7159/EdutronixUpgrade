using DataModel.DTO.Response;
using DataModel.Model.User;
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
        protected APIResponse _response;
        protected DataReturn _data;

        public DatalistController(IDatalist datalist)
        {
            _datalist = datalist;
            _response = new();
            _data = new();
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<APIResponse>> StateList()
        {
            var response = await _datalist.stateList();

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

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<APIResponse>> CountryList()
        {
            var response = await _datalist.countryList();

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

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<APIResponse>> CastList()
        {
            var response = await _datalist.castList();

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

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<APIResponse>> GenderList()
        {
            var response = await _datalist.genderList();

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

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<APIResponse>> GovernmentIDList()
        {
            var response = await _datalist.governmentIDList();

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

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<APIResponse>> BloodGroupIDList()
        {
            var response = await _datalist.bloodGroupIDList();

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

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<APIResponse>> OccupationsList()
        {
            var response = await _datalist.occupationsList();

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

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<APIResponse>> ProfessionList()
        {
            var response = await _datalist.professionList();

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

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<APIResponse>> QualificationList()
        {
            var response = await _datalist.qualificationList();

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

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<APIResponse>> ReligionList()
        {
            var response = await _datalist.religionList();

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
        [HttpGet]
        public async Task<ActionResult<APIResponse>> ContentTypeList()
        {
            var response = await _datalist.contentTypeList();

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

        [Authorize(Roles = "ADMIN, SCHOOL, FRANCHISE, TEACHER")]
        [HttpGet]
        public async Task<ActionResult<APIResponse>> StatusList()
        {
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

        [Authorize(Roles = "ADMIN, SCHOOL, FRANCHISE")]
        [HttpGet]
        public async Task<ActionResult<APIResponse>> DesignationList()
        {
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

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<APIResponse>> GetIP()
        {
            _response.IsSuccess = true;
            _response.Result = HttpContext.Connection.RemoteIpAddress.ToString();
            _response.Messages = "Success.";
            _response.statusCode = HttpStatusCode.OK;
            return Ok(_response);
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<APIResponse>> GetUserAgent()
        {
            _response.IsSuccess = true;
            _response.Result = Request.Headers[HeaderNames.UserAgent].ToString();
            _response.Messages = "Success.";
            _response.statusCode = HttpStatusCode.OK;
            return Ok(_response);
        }
    }
}
