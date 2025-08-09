using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataModel.Model.Lists
{
    public class NationList
    {
        public int NATION_ID { get; set; }
        public string NationName { get; set; }
        public string NationCode { get; set; }
        public string ISDCode { get; set; }
        public string UTCTimezone { get; set; }
    }
}
