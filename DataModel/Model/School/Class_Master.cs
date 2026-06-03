using DataModel.Model.Content;
using DataModel.Model.Teacher;
using DataModel.Model.VRDevice;

namespace DataModel.Model.School
{
    public class Class_Master
    {
        public int CLASS_ID { get; set; }
        public int SCHOOL_ID { get; set; }
        public int LEVEL_ID { get; set; }
        public Level_Master Level { get; set; }
        public string? ClassName { get; set; }
        public string? GroupName { get; set; }
        public ICollection<Teacher_Master> Teachers { get; set; } = new List<Teacher_Master>();
        public ICollection<Subject_Master> Subjects { get; set; } = new List<Subject_Master>();
        public ICollection<Video_Master> Videos { get; set; } = new List<Video_Master>();
        public ICollection<VRContent> VRContents { get; set; } = new List<VRContent>();
    }
}
