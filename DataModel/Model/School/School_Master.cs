using System.ComponentModel.DataAnnotations;

namespace DataModel.Model.School
{
    public class School_Master
    {
        public int SCHOOL_ID { get; set; }
        public Guid LOGIN_ID { get; set; }
        public string SCHOOL_CODE { get; set; }
        public int FRANCHISE_ID { get; set; }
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
        public string? SignupDate { get; set; }
        public string? SignupYear { get; set; }
        public string? SignupFees { get; set; }
        public string? Website { get; set; }
        public string? Revenue { get; set; }
        public string? Status { get; set; }
        public string? Logo { get; set; }
    }
}
