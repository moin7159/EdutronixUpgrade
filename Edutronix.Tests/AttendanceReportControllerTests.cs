using System.Text.Json;
using ClosedXML.Excel;
using DataAccess.MSSQL_Data;
using DataModel.Model.Admin;
using DataModel.Model.RFID;
using Edutronix.Controllers.Admin;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Xunit;

public class AttendanceReportControllerTests
{
    private static readonly DateOnly JuneFirst = new(2026, 6, 1);
    private static readonly DateOnly JuneSecond = new(2026, 6, 2);
    private static readonly DateOnly JuneThird = new(2026, 6, 3);
    private static readonly DateOnly MayThirtieth = new(2026, 5, 30);

    [Fact]
    public async Task DailyReport_FiltersByDateAndEmployee()
    {
        await using var context = await CreateContextAsync();
        var controller = new AttendanceReportController(context);

        var result = Assert.IsType<OkObjectResult>(await controller.DailyReport(JuneFirst, AdaId));
        var rows = JsonSerializer.SerializeToElement(result.Value);

        Assert.Equal(1, rows.GetArrayLength());
        Assert.Equal(AdaId, rows[0].GetProperty("LOGIN_ID").GetGuid());
        Assert.Equal("Ada Lovelace", rows[0].GetProperty("EmployeeName").GetString());
        Assert.Equal(2.0, rows[0].GetProperty("TotalHours").GetDouble());
    }

    [Fact]
    public async Task DateRangeReport_ReturnsOnlyRowsWithinInclusiveRange()
    {
        await using var context = await CreateContextAsync();
        var controller = new AttendanceReportController(context);

        var result = Assert.IsType<OkObjectResult>(await controller.DateRangeReport(JuneFirst, JuneSecond));
        var rows = JsonSerializer.SerializeToElement(result.Value);

        Assert.Equal(3, rows.GetArrayLength());
        Assert.Equal("Ada Lovelace", rows[0].GetProperty("EmployeeName").GetString());
        Assert.Equal(JuneFirst.ToString("yyyy-MM-dd"), rows[0].GetProperty("AttendanceDate").GetString());
        Assert.Equal("Grace Hopper", rows[2].GetProperty("EmployeeName").GetString());
    }

    [Fact]
    public async Task MonthlyReport_GroupsAttendanceAndTotalsByEmployee()
    {
        await using var context = await CreateContextAsync();
        var controller = new AttendanceReportController(context);

        var result = Assert.IsType<OkObjectResult>(await controller.MonthlyReport(2026, 6));
        var rows = JsonSerializer.SerializeToElement(result.Value);

        Assert.Equal(2, rows.GetArrayLength());
        Assert.Equal("Ada Lovelace", rows[0].GetProperty("EmployeeName").GetString());
        Assert.Equal(1, rows[0].GetProperty("PresentDays").GetInt32());
        Assert.Equal(1, rows[0].GetProperty("HalfDays").GetInt32());
        Assert.Equal(0, rows[0].GetProperty("AbsentDays").GetInt32());
        Assert.Equal(5.5, rows[0].GetProperty("TotalHours").GetDouble());
        Assert.Equal("Grace Hopper", rows[1].GetProperty("EmployeeName").GetString());
        Assert.Equal(1, rows[1].GetProperty("AbsentDays").GetInt32());
    }

    [Fact]
    public async Task MonthlyDetail_ReturnsOneEmployeeChronologically()
    {
        await using var context = await CreateContextAsync();
        var controller = new AttendanceReportController(context);

        var result = Assert.IsType<OkObjectResult>(await controller.MonthlyDetail(2026, 6, AdaId));
        var rows = JsonSerializer.SerializeToElement(result.Value);

        Assert.Equal(2, rows.GetArrayLength());
        Assert.Equal(JuneFirst.ToString("yyyy-MM-dd"), rows[0].GetProperty("AttendanceDate").GetString());
        Assert.Equal(JuneSecond.ToString("yyyy-MM-dd"), rows[1].GetProperty("AttendanceDate").GetString());
        Assert.Equal("HalfDay", rows[1].GetProperty("Status").GetString());
    }

    [Fact]
    public async Task ExportAttendanceExcel_ReturnsWorkbookWithReportRows()
    {
        await using var context = await CreateContextAsync();
        var controller = new AttendanceReportController(context);

        var result = Assert.IsType<FileContentResult>(await controller.ExportAttendanceExcel(JuneFirst, JuneSecond));

        Assert.Equal("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", result.ContentType);
        Assert.NotEmpty(result.FileContents);
        using var stream = new MemoryStream(result.FileContents);
        using var workbook = new XLWorkbook(stream);
        var worksheet = workbook.Worksheet("Attendance Report");
        Assert.Equal("Employee Name", worksheet.Cell(1, 2).GetString());
        Assert.Equal("Ada Lovelace", worksheet.Cell(2, 2).GetString());
        Assert.Equal(2.0, worksheet.Cell(2, 6).GetDouble());
        Assert.Equal("Present", worksheet.Cell(2, 7).GetString());
        Assert.Equal(4, worksheet.LastRowUsed()!.RowNumber());
    }

    private static readonly Guid AdaId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
    private static readonly Guid GraceId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");

    private static async Task<ApplicationDbContext> CreateContextAsync()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var context = new ApplicationDbContext(options);
        context.employees.AddRange(
            new Employee { EMPLOYEE_ID = 1, LOGIN_ID = AdaId, FirstName = "Ada", SurName = "Lovelace" },
            new Employee { EMPLOYEE_ID = 2, LOGIN_ID = GraceId, FirstName = "Grace", SurName = "Hopper" });
        context.dailyAttendances.AddRange(
            new DailyAttendance { Id = 1, LOGIN_ID = AdaId, AttendanceDate = JuneFirst, TotalMinutes = 120, Status = "Present" },
            new DailyAttendance { Id = 2, LOGIN_ID = AdaId, AttendanceDate = JuneSecond, TotalMinutes = 210, Status = "HalfDay" },
            new DailyAttendance { Id = 3, LOGIN_ID = AdaId, AttendanceDate = MayThirtieth, TotalMinutes = 0, Status = "Absent" },
            new DailyAttendance { Id = 4, LOGIN_ID = GraceId, AttendanceDate = JuneFirst, TotalMinutes = 480, Status = "Present" },
            new DailyAttendance { Id = 5, LOGIN_ID = GraceId, AttendanceDate = JuneThird, TotalMinutes = 0, Status = "Absent" });
        await context.SaveChangesAsync();
        return context;
    }
}
