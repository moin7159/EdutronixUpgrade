using DataModel.DTO.Request.Content;
using DataModel.DTO.Response;
using DataModel.Model.User;
using Edutronix.Repositry.Interface.Content;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Edutronix.Controllers.Content
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class VRContentController : ControllerBase
    {
        private readonly IVRContent _vrContent;

        public VRContentController(IVRContent vrContent)
        {
            _vrContent = vrContent;
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<APIResponse>> AllContent()
        {
            var apiResponse = new APIResponse();
            var response = await _vrContent.allContent();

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
        [HttpPost]
        public async Task<ActionResult<APIResponse>> ContentByCls([FromBody] int id)
        {
            var apiResponse = new APIResponse();
            var response = await _vrContent.contentByCls(id);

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
        [HttpPost]
        public async Task<ActionResult<APIResponse>> ContentByStudent([FromBody] Guid id)
        {
            var apiResponse = new APIResponse();
            var response = await _vrContent.contentByStudent(id);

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
        public async Task<ActionResult<APIResponse>> AddContent(VRContentDTO dto)
        {
            var apiResponse = new APIResponse();
            if (dto.Image == null || dto.Image.Length == 0)
            {
                apiResponse.IsSuccess = false;
                apiResponse.Result = null;
                apiResponse.Messages = "Null / Invalid File";
                apiResponse.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(apiResponse);
            }

            var ImageExt = Path.GetExtension(dto.Image.FileName).ToLower().ToString();

            if (ImageExt != ".jpg" && ImageExt != ".jpeg" && ImageExt != ".png")
            {
                apiResponse.IsSuccess = false;
                apiResponse.Result = null;
                apiResponse.Messages = "Invalid image format. must be jpg/jpeg/png";
                apiResponse.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(apiResponse);
            }

            var response = await _vrContent.addContent(dto);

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
        public async Task<ActionResult<APIResponse>> UpdtContent(int id, VRContentDTO dto)
        {
            var apiResponse = new APIResponse();
            if (dto.Image != null)
            {
                var ImageExt = Path.GetExtension(dto.Image.FileName).ToLower().ToString();

                if (ImageExt != ".jpg" && ImageExt != ".jpeg" && ImageExt != ".png")
                {
                    apiResponse.IsSuccess = false;
                    apiResponse.Result = null;
                    apiResponse.Messages = "Invalid image format. must be jpg/jpeg/png";
                    apiResponse.statusCode = HttpStatusCode.BadRequest;
                    return BadRequest(apiResponse);
                }
            }

            var response = await _vrContent.updtContent(id, dto);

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
        public async Task<ActionResult<APIResponse>> DeleteContent(int id)
        {
            var apiResponse = new APIResponse();
            var response = await _vrContent.deleteContent(id);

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
