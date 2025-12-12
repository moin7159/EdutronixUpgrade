using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModel.DTO.Request.School
{
    public class AddTeacherDTO
    {
        public string? Email { get; set; }
        public string? Contact { get; set; }
        public string? FirstName { get; set; }
        public string? SurName { get; set; }
    }
}
