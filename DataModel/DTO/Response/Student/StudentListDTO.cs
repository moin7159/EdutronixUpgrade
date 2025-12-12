namespace DataModel.DTO.Response.Student
{
    public class StudentListDTO
    {
        public Guid LOGIN_ID { get; set; }
        public string USER_ID { get; set; }
        public string? ClassName { get; set; }
        public string? FirstName { get; set; }
        public string? FatherName { get; set; }
        public string? SurName { get; set; }
        public string? Contact { get; set; }
        public string? Email { get; set; }
        public string? Status { get; set; }
        public string? Photo { get; set; }
    }
}
