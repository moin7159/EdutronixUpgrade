using Microsoft.AspNetCore.Http;

namespace DataModel.DTO.Request.Content
{
    public class SubjectMasterDTO
    {
        public string? SubjectName { get; set; }
        public IFormFile? Image { get; set; }
        public IFormFile? file { get; set; }

        public List<int>? ClassIds { get; set; }
        public List<int>? LevelIds { get; set; }
        public List<int>? VideoIds { get; set; }
    }
}
