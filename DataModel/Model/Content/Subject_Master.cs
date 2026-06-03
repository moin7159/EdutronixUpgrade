using DataModel.Model.School;
using DataModel.Model.VRDevice;

namespace DataModel.Model.Content
{
    public class Subject_Master
    {
        public int SubjectId { get; set; }
        public string? SubjectName { get; set; }
        public string? GroupName { get; set; }
        public string? Image { get; set; }
        public string? Path { get; set; }
        public ICollection<Class_Master> Classes { get; set; } = new List<Class_Master>();
        public ICollection<Level_Master> Levels { get; set; } = new List<Level_Master>();
        public ICollection<Video_Master> Videos { get; set; } = new List<Video_Master>();
        public ICollection<VRContent> VRContents { get; set; } = new List<VRContent>();

    }
}
