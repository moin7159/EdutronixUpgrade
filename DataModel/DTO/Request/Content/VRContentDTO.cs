using Microsoft.AspNetCore.Http;

namespace DataModel.DTO.Request.Content
{
    public class VRContentDTO
    {

        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Path { get; set; }
        public int TypeId { get; set; }
        public IFormFile? Image { get; set; }
        public List<int>? ClassIds { get; set; }
        public List<int>? SubjectIds { get; set; }
    }
}
