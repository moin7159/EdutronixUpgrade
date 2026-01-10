using DataModel.DTO.Request.RFID;
using DataModel.DTO.Request.User;
using DataModel.DTO.Response;
using DataModel.Model.User;
using Edutronix.MQTT;
using Edutronix.Repositry.Interface.User;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.IdentityModel.Tokens.Jwt;
using System.Net;

namespace Edutronix.Controllers.RFID
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class RFIDController : ControllerBase
    {
        private readonly IMqttClientPublisher _mqtt;
        private readonly IRFIDUser _rfid;
        protected APIResponse _response;
        protected DataReturn _data;

        public RFIDController(IRFIDUser rfid, IMqttClientPublisher mqtt)
        {
            _mqtt = mqtt;
            _rfid = rfid;
            this._response = new();
            this._data = new();
        }


        [HttpPost]
        public async Task<ActionResult<APIResponse>> RFIDSend([FromBody] SendRFIDReqDTO sendRFIDReqDTO)
        {
            var response = await _rfid.rfidSend(sendRFIDReqDTO);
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

        [Authorize(Roles = "ADMIN")]
        [HttpPost]
        public async Task<ActionResult<APIResponse>> AddRFID([FromBody] AddRFIDReqDTO addRFIDReqDTO)
        {
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid LoginId = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            var response = await _rfid.addRFID(LoginId, addRFIDReqDTO);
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
        public async Task<ActionResult<APIResponse>> RFIDLogin([FromBody] RFIDLoginReqDTO rFIDLoginReqDTO)
        {
            var loginResponse = await _rfid.rfidLogin(rFIDLoginReqDTO);
            if (loginResponse == null)
            {
                _response.IsSuccess = false;
                _response.Result = loginResponse.Result;
                _response.Messages = loginResponse.Message;
                _response.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(_response);

            }

            _response.IsSuccess = true;
            _response.Result = loginResponse.Result;
            _response.Messages = loginResponse.Message;
            _response.statusCode = HttpStatusCode.OK;
            return Ok(_response);
        }

        [HttpPost]
        public async Task<ActionResult<APIResponse>> ReadNewRFID([FromBody] ReadNewRFIDReqDTO readNewRFIDReqDTO)
        {
            var topic = "rfid/control/" + readNewRFIDReqDTO.ClientId;

            Payload payload = new Payload();

            payload.action = "scan";
            payload.USER_ID = readNewRFIDReqDTO.USER_ID;

            string jsonPayload = JsonConvert.SerializeObject(payload);

            await _mqtt.PublishAsync(topic, jsonPayload, false);

            //await _commandService.SendCommandAsync(topic, jsonPayload, false);


            _response.IsSuccess = true;
            _response.Result = new
            {
                success = true,
                topic,
                jsonPayload,
            };
            _response.Messages = "Scan Requested || Tap RFID on Scanner";
            _response.statusCode = HttpStatusCode.OK;
            return Ok(_response);


        }

        [HttpPost]
        public async Task<ActionResult<APIResponse>> AssignRFID([FromBody] AssignRFIDReqDTO assignRFIDReqDTO)
        {
            var loginResponse = await _rfid.assignRFID(assignRFIDReqDTO);
            if (!loginResponse.IsSuccess)
            {
                _response.IsSuccess = false;
                _response.Result = loginResponse.Result;
                _response.Messages = loginResponse.Message;
                _response.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(_response);

            }

            var topic = "rfid/control/" + assignRFIDReqDTO.ClientId;

            Payload payload = new Payload();

            payload.action = "ack";
            payload.USER_ID = loginResponse.Message;

            string jsonPayload = JsonConvert.SerializeObject(payload);

            //await _commandService.SendCommandAsync(topic, jsonPayload, false);
            await _mqtt.PublishAsync(topic, jsonPayload, false);

            _response.IsSuccess = true;
            _response.Result = loginResponse.Result;
            _response.Messages = loginResponse.Message;
            _response.statusCode = HttpStatusCode.OK;
            return Ok(_response);
        }


    }
}
