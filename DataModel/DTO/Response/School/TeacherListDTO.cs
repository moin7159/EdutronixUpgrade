using DataModel.Model.School;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModel.DTO.Response.School
{
    public class TeacherListDTO
    {
        public Guid LOGIN_ID { get; set; }
        public string USER_ID { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? SurName { get; set; }
        public string? Contact { get; set; }
        public string? Email { get; set; }
        public string? Designation { get; set; }
        public string? Status { get; set; }
        public string? Photo { get; set; }
        

    }
}
