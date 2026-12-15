using DataModel.DTO.Response;
using DataModel.Model.User;
using Edutronix.Repositry.Interface.Datalist;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Net.Http.Headers;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using StackExchange.Redis;
using System.Text.Json;

namespace Edutronix.Controllers.Datalist
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class DatalistController : ControllerBase
    {
        private readonly IDatalist _datalist;
        private readonly IMemoryCache _cache;
        private readonly IConnectionMultiplexer _redis;


        public DatalistController(IDatalist datalist, IMemoryCache cache, IConnectionMultiplexer redis)
        {
            _datalist = datalist;
            _cache = cache;
            _redis = redis;
        }

        [AllowAnonymous]
        [HttpGet]
        [OutputCache(Duration = 86400)]

        public async Task<ActionResult<APIResponse>> StateList()
        {
            const string cacheKey = "StateList_All";

            // 1. Pehle cache check
            if (_cache.TryGetValue(cacheKey, out var cachedData))
            {
                return Ok(new APIResponse
                {
                    IsSuccess = true,
                    Result = cachedData,
                    Messages = "State / UT List [Cache].",
                    statusCode = HttpStatusCode.OK
                });
            }

            // 2. Cache miss to DB call
            var response = await _datalist.stateList();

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

            // 3. Success hai tabhi cache me daal
            var cacheOptions = new MemoryCacheEntryOptions()
               .SetAbsoluteExpiration(TimeSpan.FromHours(24))
               .SetSlidingExpiration(TimeSpan.FromHours(2));

            _cache.Set(cacheKey, response.Result, cacheOptions);

            return Ok(new APIResponse
            {
                IsSuccess = true,
                Result = response.Result,
                Messages = response.Message,
                statusCode = HttpStatusCode.OK
            });
        }

        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<APIResponse>> CountryList()
        {
            var apiResponse = new APIResponse();
            var db = _redis.GetDatabase();
            var cacheKey = "country-list";

            var cached = await db.StringGetAsync(cacheKey);
            if (!cached.IsNullOrEmpty)
            {
                apiResponse.IsSuccess = true;
                apiResponse.Result = JsonSerializer.Deserialize<object>(cached.ToString());
                apiResponse.Messages = "From Cache";
                apiResponse.statusCode = HttpStatusCode.OK;
                return Ok(apiResponse);
            }

            var response = await _datalist.countryList();

            if (!response.IsSuccess)
            {
                apiResponse.IsSuccess = false;
                apiResponse.Result = response.Result;
                apiResponse.Messages = response.Message;
                apiResponse.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(apiResponse);
            }

            await db.StringSetAsync(cacheKey, JsonSerializer.Serialize(response.Result), TimeSpan.FromMinutes(30));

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
