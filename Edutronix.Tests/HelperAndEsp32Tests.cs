using Edutronix.Controllers;
using Edutronix.Helper;
using Edutronix.MQTT;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

public class HelperAndEsp32Tests
{
    [Theory]
    [InlineData(2026, 4, "2026-27")]
    [InlineData(2027, 3, "2026-27")]
    [InlineData(2027, 1, "2026-27")]
    public void GetAcademicYear_ReturnsAcademicYearForBoundaryDates(int year, int month, string expected)
    {
        var result = new Calculation().GetAcademicYear(new DateTime(year, month, 1));

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(2026, 4, "31/03/2027")]
    [InlineData(2027, 3, "31/03/2027")]
    public void SessionEnd_ReturnsEndOfAcademicYear(int year, int month, string expected)
    {
        var result = new Calculation().SessionEnd(new DateTime(year, month, 1));

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void SafeTitle_EmptyTitle_ReturnsFallback(string? title)
    {
        Assert.Equal("file", FileNameHelper.SafeTitle(title!));
    }

    [Fact]
    public void SafeTitle_ReplacesSpacesWithUnderscores()
    {
        Assert.Equal("My_Video_Title", FileNameHelper.SafeTitle("My Video Title"));
    }

    [Fact]
    public void IndianZone_UsesIndianStandardOffset()
    {
        Assert.Equal(TimeSpan.FromHours(5.5), TimeZoneHelper.IndianZone.GetUtcOffset(new DateTime(2026, 1, 1)));
    }

    [Fact]
    public async Task SendCommand_EmptyPayload_ReturnsBadRequestWithoutPublishing()
    {
        var publisher = new Mock<IMqttClientPublisher>();
        var controller = new Esp32Controller(publisher.Object);

        var result = await controller.SendCommand(new Esp32Controller.Esp32CommandRequest { Payload = "  " });

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Payload is required.", badRequest.Value);
        publisher.Verify(x => x.PublishAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>()), Times.Never);
    }

    [Fact]
    public async Task SendCommand_OmittedTopic_UsesDefaultTopic()
    {
        var publisher = new Mock<IMqttClientPublisher>();
        var controller = new Esp32Controller(publisher.Object);

        var result = await controller.SendCommand(new Esp32Controller.Esp32CommandRequest { Payload = "on" });

        Assert.IsType<OkObjectResult>(result);
        publisher.Verify(x => x.PublishAsync("esp32/command", "on", false), Times.Once);
    }

    [Fact]
    public async Task SendCommand_ValidRequest_PublishesProvidedTopicAndRetainFlag()
    {
        var publisher = new Mock<IMqttClientPublisher>();
        var controller = new Esp32Controller(publisher.Object);

        var result = await controller.SendCommand(new Esp32Controller.Esp32CommandRequest
        {
            Topic = "device/42/command",
            Payload = "restart",
            Retain = true
        });

        Assert.IsType<OkObjectResult>(result);
        publisher.Verify(x => x.PublishAsync("device/42/command", "restart", true), Times.Once);
    }
}
