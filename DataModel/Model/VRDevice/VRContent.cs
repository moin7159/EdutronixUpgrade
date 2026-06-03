using DataModel.Model.Content;
using DataModel.Model.School;

namespace DataModel.Model.VRDevice
{
    public class VRContent
    {
        public int VRContentId { get; set; }
        public string? GroupName { get; set; }
        public string? TestSerise { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string? Image { get; set; }
        public string? Path { get; set; }
        public string Status { get; set; }
        public int TypeId { get; set; }
        public ICollection<Class_Master> Classes { get; set; } = new List<Class_Master>();
        public ICollection<Subject_Master> Subjects { get; set; } = new List<Subject_Master>();
        public ICollection<VRSession> VRSessions { get; set; }
        public ICollection<VRGroup> VRGroups { get; set; }

    }
}
