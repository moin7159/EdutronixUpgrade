namespace DataModel.DTO.Response.Admin
{
    public class StudActReqListDTO
    {
        public int REQUEST_ID { get; set; }
        public Guid STUDENT_LOGIN_ID { get; set; }
        public string? USER_ID { get; set; }
        public string? StudentName { get; set; }
        public string? SchoolName { get; set; }
        public string? ClassName { get; set; }
        public int CLASS_ID { get; set; }
        public int LEVEL_ID { get; set; }
        public int SESSION_ID { get; set; }
        public string? Session { get; set; }
        public Guid? ReqBy_ID { get; set; }
        public string? ReqBy_UserId { get; set; }
        public string? ReqBy_Name { get; set; }
        public string? ReqBy_Role { get; set; }
        public string? ReqOn { get; set; }
        public Guid? ActionBy_ID { get; set; }
        public string? ActionOn { get; set; }
        public string? Status { get; set; }
        public string? Comment { get; set; }


    }
}
