using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModel.DTO.Request.School
{
    public class UpdateClassDTO
    {
        public Guid Student_LoginId { get; set; }
        public int CLASS_ID { get; set; }
    }
}
