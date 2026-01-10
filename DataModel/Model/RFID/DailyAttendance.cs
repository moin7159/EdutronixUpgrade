namespace DataModel.Model.RFID
{
    public class DailyAttendance
    {
        public int Id { get; set; }
        public Guid LOGIN_ID { get; set; }
        public DateOnly AttendanceDate { get; set; }
        public DateTime? FirstInTime { get; set; }
        public DateTime? LastOutTime { get; set; }
        public int TotalMinutes { get; set; }
        // e.g. Present, HalfDay, ShortDay, Absent
        public string Status { get; set; } = "Absent";
    }
}
