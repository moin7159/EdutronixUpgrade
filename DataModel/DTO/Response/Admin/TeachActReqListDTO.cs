using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModel.DTO.Response.Admin
{
    public class TeachActReqListDTO
    {
        public int REQUEST_ID { get; set; }
        public Guid TEACHER_LOGIN_ID { get; set; }
        public string? USER_ID { get; set; }
        public string? TeacherName { get; set; }
        public string? SchoolName { get; set; }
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
