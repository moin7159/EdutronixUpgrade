namespace DataModel.DTO.Response.VR
{
    public class GroupRespDTO
    {
        public int GroupId { get; set; }
        public string GroupName { get; set; }
        public Guid CreatedByTEACHER_ID { get; set; }
        public string StartDate { get; set; }
        public string StartTime { get; set; }
        public bool IsActive { get; set; }
        public object VRContent { get; set; }
        public ICollection<SessionRespDTO> Sessions { get; set; }
    }
}
