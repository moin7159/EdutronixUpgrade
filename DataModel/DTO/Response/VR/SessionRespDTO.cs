namespace DataModel.DTO.Response.VR
{
    public class SessionRespDTO
    {
        public int SessionId { get; set; }
        public Guid STUDENT_ID { get; set; }
        public string StudentName { get; set; }
        public Guid DeviceId { get; set; }
        public string StartDate { get; set; }
        public string StartTime { get; set; }
        public bool IsActive { get; set; }

    }
}
