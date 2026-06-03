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
        protected APIResponse _response;
        protected DataReturn _data;

        public VRContentController(IVRContent vrContent)
        {
            _vrContent = vrContent;
            this._response = new();
            this._data = new();
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<APIResponse>> AllContent()
        {
            var response = await _vrContent.allContent();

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
        [HttpPost]
        public async Task<ActionResult<APIResponse>> ContentByCls([FromBody] int id)
        {
            var response = await _vrContent.contentByCls(id);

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
        [HttpPost]
        public async Task<ActionResult<APIResponse>> ContentByStudent([FromBody] Guid id)
        {
            var response = await _vrContent.contentByStudent(id);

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
        public async Task<ActionResult<APIResponse>> AddContent(VRContentDTO dto)
        {
            if (dto.Image == null || dto.Image.Length == 0)
            {
                _response.IsSuccess = false;
                _response.Result = null;
                _response.Messages = "Null / Invalid File";
                _response.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(_response);
            }

            var ImageExt = Path.GetExtension(dto.Image.FileName).ToLower().ToString();

            if (ImageExt != ".jpg" && ImageExt != ".jpeg" && ImageExt != ".png")
            {
                _response.IsSuccess = false;
                _response.Result = null;
                _response.Messages = "Invalid image format. must be jpg/jpeg/png";
                _response.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(_response);
            }

            var response = await _vrContent.addContent(dto);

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
        public async Task<ActionResult<APIResponse>> UpdtContent(int id, VRContentDTO dto)
        {
            if (dto.Image != null)
            {
                var ImageExt = Path.GetExtension(dto.Image.FileName).ToLower().ToString();

                if (ImageExt != ".jpg" && ImageExt != ".jpeg" && ImageExt != ".png")
                {
                    _response.IsSuccess = false;
                    _response.Result = null;
                    _response.Messages = "Invalid image format. must be jpg/jpeg/png";
                    _response.statusCode = HttpStatusCode.BadRequest;
                    return BadRequest(_response);
                }
            }

            var response = await _vrContent.updtContent(id, dto);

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
        public async Task<ActionResult<APIResponse>> DeleteContent(int id)
        {
            var response = await _vrContent.deleteContent(id);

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
