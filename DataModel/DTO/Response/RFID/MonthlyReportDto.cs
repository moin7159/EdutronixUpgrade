namespace DataModel.DTO.Response.RFID
{
    public class MonthlyReportDto
    {
        public int LOGIN_ID { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public int Year { get; set; }
        public int Month { get; set; }
        public int WorkingDays { get; set; }
        public int PresentDays { get; set; }
        public int HalfDays { get; set; }
        public int AbsentDays { get; set; }
        public int TotalMinutes { get; set; }
        public decimal TotalHours => Math.Round(TotalMinutes / 60.0m, 2);
        public int OvertimeMinutes { get; set; }
    }
}
