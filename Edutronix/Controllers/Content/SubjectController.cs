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
        protected APIResponse _response;
        protected DataReturn _data;

        public SubjectController(ISubject subject)
        {
            _subject = subject;
            this._response = new();
            this._data = new();
        }

        //[Authorize]
        [HttpPost]
        public async Task<ActionResult<APIResponse>> AllSubjects()
        {
            var response = await _subject.allSubjects();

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

        //[Authorize]
        [HttpPost]
        public async Task<ActionResult<APIResponse>> SubjectByCls([FromBody] int id)
        {
            var response = await _subject.subjectByCls(id);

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

        //[Authorize]
        [HttpPost]
        public async Task<ActionResult<APIResponse>> SubjectByStudent([FromBody] Guid id)
        {
            var response = await _subject.subjectByStudent(id);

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

        //[Authorize(Roles = "ADMIN")]
        [HttpPost]
        public async Task<ActionResult<APIResponse>> AddSubject(SubjectMasterDTO dto)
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

            if (VideoExt != ".pdf")
            {
                _response.IsSuccess = false;
                _response.Result = null;
                _response.Messages = "Invalid file format. must PDF only";
                _response.statusCode = HttpStatusCode.BadRequest;
                return BadRequest(_response);
            }

            var response = await _subject.addSubject(dto);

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

        //[Authorize(Roles = "ADMIN")]
        [HttpPost]
        public async Task<ActionResult<APIResponse>> UpdtSubject(int id, SubjectMasterDTO dto)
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

                if (VideoExt != ".pdf")
                {
                    _response.IsSuccess = false;
                    _response.Result = null;
                    _response.Messages = "Invalid Video format. must PDF only";
                    _response.statusCode = HttpStatusCode.BadRequest;
                    return BadRequest(_response);
                }
            }

            var response = await _subject.updtSubject(id, dto);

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

        //[Authorize(Roles = "ADMIN")]
        [HttpPost]
        public async Task<ActionResult<APIResponse>> DeleteSubject(int id)
        {
            var response = await _subject.deleteSubject(id);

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
