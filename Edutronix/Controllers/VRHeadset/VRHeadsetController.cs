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
        protected APIResponse _response;
        protected DataReturn _data;

        public VRHeadsetController(IVr vr)
        {
            _vr = vr;
            _response = new();
            _data = new();
        }

        [HttpPost]
        public async Task<ActionResult<APIResponse>> GetToken([FromBody] VRLoginReqDTO vRLoginReqDTO)
        {
            vRLoginReqDTO.RequestIp = HttpContext.Connection.RemoteIpAddress?.ToString();
            var loginResponse = await _vr.Vrlogin(vRLoginReqDTO);
            if (loginResponse == null)
            {
                _response.IsSuccess = false;
                _response.Result = "Username or Password Incorrect";
                _response.Messages = "Username or Password Incorrect";
                _response.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(_response);

            }

            _response.IsSuccess = true;
            _response.Result = loginResponse;
            _response.Messages = "Login Success.";
            _response.statusCode = HttpStatusCode.OK;
            return Ok(_response);
        }

        [HttpPost]
        public async Task<ActionResult<APIResponse>> AddUID([FromBody] VRAddUIDReqDTO vRAddUIDReqDTO)
        {
            var response = await _vr.addUID(vRAddUIDReqDTO);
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

