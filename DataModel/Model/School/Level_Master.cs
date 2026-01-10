using DataModel.Model.Content;

namespace DataModel.Model.School
{
    public class Level_Master
    {
        public int LEVEL_ID { get; set; }
        public string? LevelName { get; set; }
        public string? Description { get; set; }
        public ICollection<Class_Master> Classes { get; set; } = new List<Class_Master>();
        public ICollection<Subject_Master> Subjects { get; set; } = new List<Subject_Master>();
    }
}
