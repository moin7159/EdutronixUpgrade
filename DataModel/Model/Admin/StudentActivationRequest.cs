using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModel.Model.Admin
{
    public class StudentActivationRequest
    {
        public int REQUEST_ID { get; set; }
        public Guid STUDENT_LOGIN_ID { get; set; }
        public int SESSIONS_ID { get; set; }
        public int CLASS_ID { get; set; }
        public Guid ReqBy_ID { get; set; }
        public string? ReqOn { get; set; }
        public Guid? ActionBy_ID { get; set; }
        public string? ActionOn { get; set; }
        public string? Status { get; set; }
        public string? Comment { get; set; }
    }
}
