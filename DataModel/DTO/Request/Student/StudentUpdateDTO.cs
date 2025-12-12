using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModel.DTO.Request.Student
{
    public class StudentUpdateDTO
    {
        public Guid LOGIN_ID { get; set; }
        public string? FirstName { get; set; }
        public string? MotherName { get; set; }
        public string? FatherName { get; set; }
        public string? SurName { get; set; }
        public string? Gender { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Pin { get; set; }
        public string? DOB { get; set; }
        public string? BloodGroup { get; set; }
        public string? IDNo { get; set; }
        public string? BirthPlace { get; set; }
        public string? Nationality { get; set; }
        public string? Religion { get; set; }
        public string? CastCatagory { get; set; }
        public string? Cast { get; set; }
        public string? MotherTongue { get; set; }
        public string? AdmissionDate { get; set; }
        public string? AlternateContact { get; set; }
        public string? AlternateEmail { get; set; }
        public string? Height { get; set; }
        public string? Weight { get; set; }
        public string? Remarks { get; set; }
    }
}
