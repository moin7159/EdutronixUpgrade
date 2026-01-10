namespace DataModel.DTO.Request.Content
{
    public class VideoUpdtDTO
    {

        public int? id { get; set; }
        public string? Title { get; set; }
        public List<int>? ClassIds { get; set; }
        public List<int>? SubjectIds { get; set; }
    }
}
