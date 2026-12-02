namespace DataModel.Model.VRDevice
{
    public class VRGroup
    {
        public int GroupId { get; set; }
        public Guid CreatedByTEACHER_ID { get; set; }
        public string GroupName { get; set; }
        public string StartDate { get; set; }
        public string StartTime { get; set; }
        public string EndTDate { get; set; }
        public string EndTime { get; set; }
        public bool IsActive { get; set; }
        public ICollection<VRSession> VRSessions { get; set; }
        public ICollection<VRContent> VRContents { get; set; } = new List<VRContent>();

    }
}
