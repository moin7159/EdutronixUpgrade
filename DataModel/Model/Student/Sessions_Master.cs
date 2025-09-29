namespace DataModel.Model.Student
{
    public class Sessions_Master
    {
        public int SESSIONS_ID { get; set; }
        public Guid LOGIN_ID { get; set; }
        public int SCHOOL_ID { get; set; }
        public int CLASS_ID { get; set; }
        public int LEVEL_ID { get; set; }
        public string? RollNo { get; set; }
        public string? AcademicYear { get; set; }
        public string? AdmissionDate { get; set; }
        public string? EndDate { get; set; }
        public string? Fees { get; set; }
        public string? Result { get; set; }
    }
}
