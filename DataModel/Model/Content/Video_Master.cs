using DataModel.Model.School;

namespace DataModel.Model.Content
{
    public class Video_Master
    {
        public int VideoId { get; set; }
        public string Title { get; set; }
        public string GroupName { get; set; }
        public string? Image { get; set; }
        public string Path { get; set; }
        public int VRContentId { get; set; }
        public ICollection<Class_Master> Classes { get; set; } = new List<Class_Master>();
        public ICollection<Subject_Master> Subjects { get; set; } = new List<Subject_Master>();
    }
}
