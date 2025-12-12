using DataModel.DTO.Response.Student;

namespace DataModel.DTO.Response.Teacher
{
    public class TeacherProfileDTO
    {
        public Guid LOGIN_ID { get; set; }
        public string? USER_ID { get; set; }
        public string? School { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? SurName { get; set; }
        public string? Gender { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Pin { get; set; }
        public string? Contact { get; set; }
        public string? AlternateContact { get; set; }
        public string? Email { get; set; }
        public string? AlternateEmail { get; set; }
        public string? DOB { get; set; }
        public string? JoiningDate { get; set; }
        public string? Qualification { get; set; }
        public string? Designation { get; set; }
        public string? Salary { get; set; }
        public string? IDNo { get; set; }
        public string? Status { get; set; }
        public string? Photo { get; set; }
        public ICollection<ClassByStudentDTO> Classes { get; set; }
    }
}
