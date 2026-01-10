using Microsoft.AspNetCore.Http;

namespace DataModel.DTO.Request.Content
{
    public class VideoMasterDTO
    {

        public string? Title { get; set; }
        public IFormFile? Image { get; set; }
        public IFormFile? file { get; set; }

        public List<int>? ClassIds { get; set; }
        public List<int>? SubjectIds { get; set; }
    }
}
