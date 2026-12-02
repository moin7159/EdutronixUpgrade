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

        public RFIDController(IRFIDUser rfid, IMqttClientPublisher mqtt)
        {
            _mqtt = mqtt;
            _rfid = rfid;
        }


        [HttpPost]
        public async Task<ActionResult<APIResponse>> RFIDSend([FromBody] SendRFIDReqDTO sendRFIDReqDTO)
        {
            var apiResponse = new APIResponse();
            var response = await _rfid.rfidSend(sendRFIDReqDTO);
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

        [Authorize(Roles = "ADMIN")]
        [HttpPost]
        public async Task<ActionResult<APIResponse>> AddRFID([FromBody] AddRFIDReqDTO addRFIDReqDTO)
        {
            var apiResponse = new APIResponse();
            string token = await HttpContext.GetTokenAsync("access_token");
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadToken(token);
            var tokenS = jsonToken as JwtSecurityToken;
            Guid LoginId = Guid.Parse(tokenS.Claims.First(claim => claim.Type == "LOGIN_ID").Value);

            var response = await _rfid.addRFID(LoginId, addRFIDReqDTO);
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
        public async Task<ActionResult<APIResponse>> RFIDLogin([FromBody] RFIDLoginReqDTO rFIDLoginReqDTO)
        {
            var apiResponse = new APIResponse();
            var loginResponse = await _rfid.rfidLogin(rFIDLoginReqDTO);
            if (loginResponse == null)
            {
                apiResponse.IsSuccess = false;
                apiResponse.Result = loginResponse.Result;
                apiResponse.Messages = loginResponse.Message;
                apiResponse.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(apiResponse);

            }

            apiResponse.IsSuccess = true;
            apiResponse.Result = loginResponse.Result;
            apiResponse.Messages = loginResponse.Message;
            apiResponse.statusCode = HttpStatusCode.OK;
            return Ok(apiResponse);
        }

        [HttpPost]
        public async Task<ActionResult<APIResponse>> ReadNewRFID([FromBody] ReadNewRFIDReqDTO readNewRFIDReqDTO)
        {
            var apiResponse = new APIResponse();
            var topic = "rfid/control/" + readNewRFIDReqDTO.ClientId;

            Payload payload = new Payload();

            payload.action = "scan";
            payload.USER_ID = readNewRFIDReqDTO.USER_ID;

            string jsonPayload = JsonConvert.SerializeObject(payload);

            await _mqtt.PublishAsync(topic, jsonPayload, false);

            //await _commandService.SendCommandAsync(topic, jsonPayload, false);


            apiResponse.IsSuccess = true;
            apiResponse.Result = new
            {
                success = true,
                topic,
                jsonPayload,
            };
            apiResponse.Messages = "Scan Requested || Tap RFID on Scanner";
            apiResponse.statusCode = HttpStatusCode.OK;
            return Ok(apiResponse);
        }



        [HttpPost]
        public async Task<ActionResult<APIResponse>> AssignRFID([FromBody] AssignRFIDReqDTO assignRFIDReqDTO)
        {
            var apiResponse = new APIResponse();
            var loginResponse = await _rfid.assignRFID(assignRFIDReqDTO);
            if (!loginResponse.IsSuccess)
            {
                apiResponse.IsSuccess = false;
                apiResponse.Result = loginResponse.Result;
                apiResponse.Messages = loginResponse.Message;
                apiResponse.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(apiResponse);

            }

            var topic = "rfid/control/" + assignRFIDReqDTO.ClientId;

            Payload payload = new Payload();

            payload.action = "ack";
            payload.USER_ID = loginResponse.Message;

            string jsonPayload = JsonConvert.SerializeObject(payload);

            //await _commandService.SendCommandAsync(topic, jsonPayload, false);
            await _mqtt.PublishAsync(topic, jsonPayload, false);

            apiResponse.IsSuccess = true;
            apiResponse.Result = loginResponse.Result;
            apiResponse.Messages = loginResponse.Message;
            apiResponse.statusCode = HttpStatusCode.OK;
            return Ok(apiResponse);
        }


    }
}
