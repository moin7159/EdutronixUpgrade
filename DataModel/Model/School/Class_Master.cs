using DataModel.Model.Teacher;

namespace DataModel.Model.School
{
    public class Class_Master
    {
        public int CLASS_ID { get; set; }
        public int SCHOOL_ID { get; set; }
        public int LEVEL_ID { get; set; }
        public string? ClassName { get; set; }
        public string? GroupName { get; set; }
        public ICollection<Teacher_Master> Teachers { get; set; }
    }
}
