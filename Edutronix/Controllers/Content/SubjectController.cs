using DataModel.DTO.Request.Content;
using DataModel.DTO.Response;
using DataModel.Model.User;
using Edutronix.Repositry.Interface.Content;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Edutronix.Controllers.Content
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class SubjectController : ControllerBase
    {
        private readonly ISubject _subject;

        public SubjectController(ISubject subject)
        {
            _subject = subject;
        }

        //[Authorize]
        [HttpPost]
        public async Task<ActionResult<APIResponse>> AllSubjects()
        {
            var apiResponse = new APIResponse();
            var response = await _subject.allSubjects();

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


        //[Authorize]
        [HttpPost]
        public async Task<ActionResult<APIResponse>> SubjectByCls([FromBody] int id)
        {
            var apiResponse = new APIResponse();
            var response = await _subject.subjectByCls(id);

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


        //[Authorize]
        [HttpPost]
        public async Task<ActionResult<APIResponse>> SubjectByStudent([FromBody] Guid id)
        {
            var apiResponse = new APIResponse();
            var response = await _subject.subjectByStudent(id);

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


        //[Authorize(Roles = "ADMIN")]
        [HttpPost]
        public async Task<ActionResult<APIResponse>> AddSubject(SubjectMasterDTO dto)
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

            if (VideoExt != ".pdf")
            {
                apiResponse.IsSuccess = false;
                apiResponse.Result = null;
                apiResponse.Messages = "Invalid file format. must PDF only";
                apiResponse.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(apiResponse);
            }

            var response = await _subject.addSubject(dto);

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


        //[Authorize(Roles = "ADMIN")]
        [HttpPost]
        public async Task<ActionResult<APIResponse>> UpdtSubject(int id, SubjectMasterDTO dto)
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

                if (VideoExt != ".pdf")
                {
                    apiResponse.IsSuccess = false;
                    apiResponse.Result = null;
                    apiResponse.Messages = "Invalid Video format. must PDF only";
                    apiResponse.statusCode = HttpStatusCode.BadRequest;
                    return BadRequest(apiResponse);
                }
            }

            var response = await _subject.updtSubject(id, dto);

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


        //[Authorize(Roles = "ADMIN")]
        [HttpPost]
        public async Task<ActionResult<APIResponse>> DeleteSubject(int id)
        {
            var apiResponse = new APIResponse();
            var response = await _subject.deleteSubject(id);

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
