using System.ComponentModel.DataAnnotations;

namespace DataModel.DTO.Request.School
{
    public class UpdateSchoolDTO
    {
        public Guid LOGIN_ID { get; set; }
        [Required]
        public string? SchoolName { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Pin { get; set; }
        public string? ContactPerson { get; set; }
        [Required]
        public string? ContactNo { get; set; }
        [Required]
        public string? Email { get; set; }
        public string? RegistrationNo { get; set; }
        public string? Website { get; set; }
    }
}
