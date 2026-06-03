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
    public class VideoController : ControllerBase
    {
        private readonly IVideo _video;
        protected APIResponse _response;
        protected DataReturn _data;

        public VideoController(IVideo video)
        {
            _video = video;
            this._response = new();
            this._data = new();
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<APIResponse>> AllVideos()
        {
            var response = await _video.allVideos();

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
        public async Task<ActionResult<APIResponse>> VideoByCls([FromBody] int id)
        {
            var response = await _video.videoByCls(id);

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
        public async Task<ActionResult<APIResponse>> VideoByStudent([FromBody] Guid id)
        {
            var response = await _video.videoByStudent(id);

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
        public async Task<ActionResult<APIResponse>> AddVideo(VideoMasterDTO dto)
        {
            if (dto.Image == null || dto.Image.Length == 0 || dto.file == null || dto.file.Length == 0)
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

            var VideoExt = Path.GetExtension(dto.file.FileName).ToLower().ToString();

            if (VideoExt != ".mp4")
            {
                _response.IsSuccess = false;
                _response.Result = null;
                _response.Messages = "Invalid Video format. must MP4 only";
                _response.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(_response);
            }

            var response = await _video.addVideo(dto);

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
        public async Task<ActionResult<APIResponse>> UpdtVideo(int id, VideoMasterDTO dto)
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

            if (dto.file != null)
            {
                var VideoExt = Path.GetExtension(dto.file.FileName).ToLower().ToString();

                if (VideoExt != ".mp4")
                {
                    _response.IsSuccess = false;
                    _response.Result = null;
                    _response.Messages = "Invalid Video format. must MP4 only";
                    _response.statusCode = HttpStatusCode.BadRequest;
                    return BadRequest(_response);
                }
            }

            var response = await _video.updtVideo(id, dto);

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
        public async Task<ActionResult<APIResponse>> DeleteVideo(int id)
        {
            var response = await _video.deleteVideo(id);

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
