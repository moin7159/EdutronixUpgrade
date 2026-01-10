namespace DataModel.Model.RFID
{
    public class AttendanceSession
    {
        public int Id { get; set; }
        public Guid LOGIN_ID { get; set; }
        public DateTime InTime { get; set; }
        public DateTime? OutTime { get; set; }
        public int? DurationMinutes { get; set; }
    }
}
