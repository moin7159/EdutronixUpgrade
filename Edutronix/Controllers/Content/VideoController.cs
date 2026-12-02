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

        public VideoController(IVideo video)
        {
            _video = video;
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<APIResponse>> AllVideos()
        {
            var apiResponse = new APIResponse();
            var response = await _video.allVideos();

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
        public async Task<ActionResult<APIResponse>> VideoByCls([FromBody] int id)
        {
            var apiResponse = new APIResponse();
            var response = await _video.videoByCls(id);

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
        public async Task<ActionResult<APIResponse>> VideoByStudent([FromBody] Guid id)
        {
            var apiResponse = new APIResponse();
            var response = await _video.videoByStudent(id);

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
        public async Task<ActionResult<APIResponse>> AddVideo(VideoMasterDTO dto)
        {
            var apiResponse = new APIResponse();
            if (dto.Image == null || dto.Image.Length == 0 || dto.file == null || dto.file.Length == 0)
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

            var VideoExt = Path.GetExtension(dto.file.FileName).ToLower().ToString();

            if (VideoExt != ".mp4")
            {
                apiResponse.IsSuccess = false;
                apiResponse.Result = null;
                apiResponse.Messages = "Invalid Video format. must MP4 only";
                apiResponse.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(apiResponse);
            }

            var response = await _video.addVideo(dto);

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
        public async Task<ActionResult<APIResponse>> UpdtVideo(int id, VideoMasterDTO dto)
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

            if (dto.file != null)
            {
                var VideoExt = Path.GetExtension(dto.file.FileName).ToLower().ToString();

                if (VideoExt != ".mp4")
                {
                    apiResponse.IsSuccess = false;
                    apiResponse.Result = null;
                    apiResponse.Messages = "Invalid Video format. must MP4 only";
                    apiResponse.statusCode = HttpStatusCode.BadRequest;
                    return BadRequest(apiResponse);
                }
            }

            var response = await _video.updtVideo(id, dto);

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
        public async Task<ActionResult<APIResponse>> DeleteVideo(int id)
        {
            var apiResponse = new APIResponse();
            var response = await _video.deleteVideo(id);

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
