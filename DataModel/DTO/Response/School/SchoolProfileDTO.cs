using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModel.DTO.Response.School
{
    public class SchoolProfileDTO
    {
        public Guid LOGIN_ID { get; set; }
        public string SCHOOL_CODE { get; set; }
        public string? SchoolName { get; set; }
        public string? Address { get; set; }
        public string? ContactPerson { get; set; }
        public string? ContactNo { get; set; }
        public string? AlternateContact { get; set; }
        public string? Email { get; set; }
        public string? AlternateEmail { get; set; }
        public string? RegistrationNo { get; set; }
        public string? Website { get; set; }
        public string? Status { get; set; }
        public string? Logo { get; set; }
    }
}
