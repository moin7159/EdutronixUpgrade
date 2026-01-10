using ClosedXML.Excel;
using DataAccess.MSSQL_Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Edutronix.Controllers.Admin
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AttendanceReportController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AttendanceReportController(ApplicationDbContext context)
        {
            _context = context;
        }

        // =========================================================
        // 1️⃣ DAILY ATTENDANCE REPORT
        // =========================================================
        // GET: api/attendance-report/daily?date=2025-12-12
        [HttpGet]
        public async Task<IActionResult> DailyReport(
            DateOnly date,
            Guid? employeeId = null)
        {
            var query =
                from d in _context.dailyAttendances
                join e in _context.employees
                    on d.LOGIN_ID equals e.LOGIN_ID
                where d.AttendanceDate == date
                select new
                {
                    d.LOGIN_ID,
                    EmployeeName = e.FirstName + " " + e.SurName,
                    Date = d.AttendanceDate,
                    d.FirstInTime,
                    d.LastOutTime,
                    TotalHours = Math.Round(d.TotalMinutes / 60.0, 2),
                    d.Status
                };

            if (employeeId.HasValue)
                query = query.Where(x => x.LOGIN_ID == employeeId.Value);

            var result = await query
                .OrderBy(x => x.EmployeeName)
                .ToListAsync();

            return Ok(result);
        }

        // =========================================================
        // 2️⃣ DATE RANGE REPORT
        // =========================================================
        // GET: api/attendance-report/range?from=2025-12-01&to=2025-12-31
        [HttpGet]
        public async Task<IActionResult> DateRangeReport(
            DateOnly froms,
            DateOnly to,
            Guid? employeeId = null)
        {
            var query =
                from d in _context.dailyAttendances
                join e in _context.employees
                    on d.LOGIN_ID equals e.LOGIN_ID
                where d.AttendanceDate >= froms &&
                      d.AttendanceDate <= to
                select new
                {
                    d.LOGIN_ID,
                    EmployeeName = e.FirstName + " " + e.SurName,
                    d.AttendanceDate,
                    TotalHours = Math.Round(d.TotalMinutes / 60.0, 2),
                    d.Status
                };

            if (employeeId.HasValue)
                query = query.Where(x => x.LOGIN_ID == employeeId.Value);

            var result = await query
                .OrderBy(x => x.EmployeeName)
                .ThenBy(x => x.AttendanceDate)
                .ToListAsync();

            return Ok(result);
        }

        // =========================================================
        // 3️⃣ MONTHLY SUMMARY REPORT
        // =========================================================
        // GET: api/attendance-report/monthly?year=2025&month=12
        [HttpGet]
        public async Task<IActionResult> MonthlyReport(
            int year,
            int month,
            Guid? employeeId = null)
        {
            var start = new DateOnly(year, month, 1);
            var end = start.AddMonths(1).AddDays(-1);

            var query =
                from d in _context.dailyAttendances
                join e in _context.employees
                    on d.LOGIN_ID equals e.LOGIN_ID
                where d.AttendanceDate >= start &&
                      d.AttendanceDate <= end
                select new
                {
                    d.LOGIN_ID,
                    EmployeeName = e.FirstName + " " + e.SurName,
                    d.Status,
                    d.TotalMinutes
                };

            if (employeeId.HasValue)
                query = query.Where(x => x.LOGIN_ID == employeeId.Value);

            var result = await query
                .GroupBy(x => new { x.LOGIN_ID, x.EmployeeName })
                .Select(g => new
                {
                    g.Key.LOGIN_ID,
                    g.Key.EmployeeName,
                    Year = year,
                    Month = month,
                    PresentDays = g.Count(x => x.Status == "Present"),
                    HalfDays = g.Count(x => x.Status == "HalfDay"),
                    AbsentDays = g.Count(x => x.Status == "Absent"),
                    TotalHours = Math.Round(g.Sum(x => x.TotalMinutes) / 60.0, 2)
                })
                .OrderBy(x => x.EmployeeName)
                .ToListAsync();

            return Ok(result);
        }

        // =========================================================
        // 4️⃣ MONTHLY DETAIL (ONE EMPLOYEE)
        // =========================================================
        // GET: api/attendance-report/monthly-detail?year=2025&month=12&employeeId=1
        [HttpGet]
        public async Task<IActionResult> MonthlyDetail(
            int year,
            int month,
            Guid employeeId)
        {
            var start = new DateOnly(year, month, 1);
            var end = start.AddMonths(1).AddDays(-1);

            var result = await _context.dailyAttendances
                .Where(d => d.LOGIN_ID == employeeId &&
                            d.AttendanceDate >= start &&
                            d.AttendanceDate <= end)
                .Select(d => new
                {
                    d.AttendanceDate,
                    d.FirstInTime,
                    d.LastOutTime,
                    TotalHours = Math.Round(d.TotalMinutes / 60.0, 2),
                    d.Status
                })
                .OrderBy(d => d.AttendanceDate)
                .ToListAsync();

            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> ExportAttendanceExcel(
    DateOnly froms,
    DateOnly to,
    Guid? employeeId = null)
        {
            // Fetch data using JOIN (since no navigation exists)
            var query =
                from d in _context.dailyAttendances
                join e in _context.employees
                    on d.LOGIN_ID equals e.LOGIN_ID
                where d.AttendanceDate >= froms &&
                      d.AttendanceDate <= to
                select new
                {
                    d.LOGIN_ID,
                    EmployeeName = e.FirstName + " " + e.SurName,
                    d.AttendanceDate,
                    d.FirstInTime,
                    d.LastOutTime,
                    d.TotalMinutes,
                    d.Status
                };

            if (employeeId.HasValue)
                query = query.Where(x => x.LOGIN_ID == employeeId.Value);

            var data = await query
                .OrderBy(x => x.EmployeeName)
                .ThenBy(x => x.AttendanceDate)
                .ToListAsync();

            // Create Excel workbook
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Attendance Report");

            // Header row
            worksheet.Cell(1, 1).Value = "Employee ID";
            worksheet.Cell(1, 2).Value = "Employee Name";
            worksheet.Cell(1, 3).Value = "Date";
            worksheet.Cell(1, 4).Value = "First In";
            worksheet.Cell(1, 5).Value = "Last Out";
            worksheet.Cell(1, 6).Value = "Total Hours";
            worksheet.Cell(1, 7).Value = "Status";

            // Style header
            var headerRange = worksheet.Range("A1:G1");
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;
            headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            worksheet.SheetView.FreezeRows(1);

            // Fill data
            int row = 2;
            foreach (var item in data)
            {
                worksheet.Cell(row, 1).Value = item.LOGIN_ID.ToString();
                worksheet.Cell(row, 2).Value = item.EmployeeName;
                worksheet.Cell(row, 3).Value = item.AttendanceDate.ToString("yyyy-MM-dd");
                worksheet.Cell(row, 4).Value = item.FirstInTime?.ToString("HH:mm");
                worksheet.Cell(row, 5).Value = item.LastOutTime?.ToString("HH:mm");
                worksheet.Cell(row, 6).Value = Math.Round(item.TotalMinutes / 60.0, 2);
                worksheet.Cell(row, 7).Value = item.Status;

                if (item.Status == "Present")
                    worksheet.Cell(row, 7).Style.Fill.BackgroundColor = XLColor.LightGreen;
                else if (item.Status == "HalfDay")
                    worksheet.Cell(row, 7).Style.Fill.BackgroundColor = XLColor.LightYellow;
                else if (item.Status == "ShortDay")
                    worksheet.Cell(row, 7).Style.Fill.BackgroundColor = XLColor.LightSalmon;
                else // Absent or others
                    worksheet.Cell(row, 7).Style.Fill.BackgroundColor = XLColor.LightPink;

                row++;
            }

            // Auto-fit columns
            worksheet.Columns().AdjustToContents();

            // Export to stream
            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Position = 0;

            var fileName = $"Attendance_{froms}_{to}.xlsx";

            return File(
                stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName);
        }
    }
}
