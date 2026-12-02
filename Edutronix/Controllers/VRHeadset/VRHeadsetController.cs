using DataModel.DTO.Request.VR;
using DataModel.DTO.Response;
using DataModel.Model.User;
using Edutronix.Repositry.Interface.Vr;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Edutronix.Controllers.VRHeadset
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class VRHeadsetController : ControllerBase
    {
        private readonly IVr _vr;

        public VRHeadsetController(IVr vr)
        {
            _vr = vr;
        }

        [HttpPost]
        public async Task<ActionResult<APIResponse>> GetToken([FromBody] VRLoginReqDTO vRLoginReqDTO)
        {
            var apiResponse = new APIResponse();
            vRLoginReqDTO.RequestIp = HttpContext.Connection.RemoteIpAddress?.ToString();
            var loginResponse = await _vr.Vrlogin(vRLoginReqDTO);
            if (loginResponse == null)
            {
                apiResponse.IsSuccess = false;
                apiResponse.Result = "Username or Password Incorrect";
                apiResponse.Messages = "Username or Password Incorrect";
                apiResponse.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(apiResponse);

            }

            apiResponse.IsSuccess = true;
            apiResponse.Result = loginResponse.Result;
            apiResponse.Messages = "Login Success.";
            apiResponse.statusCode = HttpStatusCode.OK;
            return Ok(apiResponse);
        }

        [HttpPost]
        public async Task<ActionResult<APIResponse>> AddUID([FromBody] VRAddUIDReqDTO vRAddUIDReqDTO)
        {
            var apiResponse = new APIResponse();
            var response = await _vr.addUID(vRAddUIDReqDTO);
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

