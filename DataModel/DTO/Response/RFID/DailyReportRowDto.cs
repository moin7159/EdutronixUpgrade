namespace DataModel.DTO.Response.RFID
{
    public class DailyReportRowDto
    {
        public Guid LOGIN_ID { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public DateOnly Date { get; set; }
        public DateTime? FirstInTimeUtc { get; set; }
        public DateTime? LastOutTimeUtc { get; set; }
        public int TotalMinutes { get; set; }
        public decimal TotalHours => Math.Round(TotalMinutes / 60.0m, 2);
        public string Status { get; set; } = "Absent";
        public int PresentSessions { get; set; }    // number of closed sessions that day
        public int OpenSessions { get; set; }       // number of open sessions (if any)
        public int OvertimeMinutes { get; set; }    // positive if beyond standard
    }
}
