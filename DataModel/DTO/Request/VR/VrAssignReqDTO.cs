namespace DataModel.DTO.Request.VR
{
    public class VrAssignReqDTO
    {
        public Guid UniqueId { get; set; }
        public Guid STUDENT_ID { get; set; }
        public Guid TEACHER_ID { get; set; }
        public int GroupId { get; set; }
    }
}
