using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModel.DTO.Request.School
{
    public class AssignTeacherClassDTO
    {
        public int CLASS_ID { get; set; }
        public Guid TEACHER_LOGIN_ID { get; set; }
    }
}
