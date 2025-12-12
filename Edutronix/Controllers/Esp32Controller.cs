using Edutronix.MQTT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Edutronix.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    public class Esp32Controller : ControllerBase
    {
        private readonly IEsp32CommandService _commandService;

        public Esp32Controller(IEsp32CommandService commandService)
        {
            _commandService = commandService;
        }

        public class Esp32CommandRequest
        {
            public string? Topic { get; set; }
            public string Payload { get; set; } = string.Empty;
            public bool Retain { get; set; } = false;
        }

        [HttpPost("command")]
        public async Task<IActionResult> SendCommand([FromBody] Esp32CommandRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Payload))
            {
                return BadRequest("Payload is required.");
            }

            var topic = string.IsNullOrWhiteSpace(request.Topic)
                ? "esp32/command"
                : request.Topic;

            await _commandService.SendCommandAsync(topic, request.Payload, request.Retain);

            return Ok(new
            {
                success = true,
                topic,
                request.Payload,
                request.Retain
            });
        }
    }
}
