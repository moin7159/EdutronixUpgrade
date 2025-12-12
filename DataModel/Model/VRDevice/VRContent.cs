namespace DataModel.Model.VRDevice
{
    public class VRContent
    {
        public int VRContentId { get; set; }
        public int CLASS_ID { get; set; }
        public int LEVEL_ID { get; set; }
        public int SUBJECT_ID { get; set; }
        public string? GroupName { get; set; }
        public string? TestSerise { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string? Image { get; set; }
        public string? Path { get; set; }
        public string Status { get; set; }
        public ICollection<VRSession> VRSessions { get; set; }
        public ICollection<VRGroup> VRGroups { get; set; }

    }
}
