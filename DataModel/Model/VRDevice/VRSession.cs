namespace DataModel.Model.VRDevice
{
    public class VRSession
    {
        public VRSession()
        {
            VRGroups = new List<VRGroup>();
            VRContents = new List<VRContent>();
        }
        public int SessionId { get; set; }
        public int DeviceId { get; set; }
        public Guid STUDENT_ID { get; set; }
        public Guid TEACHER_ID { get; set; }
        public string StartDate { get; set; }
        public string StartTime { get; set; }
        public string EndTDate { get; set; }
        public string EndTime { get; set; }
        public bool IsActive { get; set; }
        public ICollection<VRContent> VRContents { get; set; }
        public ICollection<VRGroup> VRGroups { get; set; }
    }
}
