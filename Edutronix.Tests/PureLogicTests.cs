using DataModel.DTO.Response.RFID;
using Edutronix.Helper;
using Edutronix.MQTT;
using Xunit;

public class PureLogicTests
{
    [Fact]
    public void Otp_EncryptAndDecrypt_RoundTripsText()
    {
        var otp = new Otp();
        const string value = "123456";

        var encrypted = otp.Encrypt(value);

        Assert.NotEqual(value, encrypted);
        Assert.Equal(value, otp.Decrypt(encrypted));
    }

    [Fact]
    public void Otp_GenerateOtp_ReturnsSixDigitNumber()
    {
        var otp = new Otp();

        var generated = otp.GenerateOTP();

        Assert.Matches("^[0-9]{6}$", generated);
        Assert.InRange(int.Parse(generated), 100000, 999998);
    }

    [Fact]
    public void Otp_RandomString_ReturnsRequestedLengthAndAllowedCharacters()
    {
        const string allowedCharacters = "ABCDEFGHJKMNPQRSTUVWXYZ123456789abcdefghjkmnpqrstuvwxyz@#$";

        var generated = Otp.RandomString(40);

        Assert.Equal(40, generated.Length);
        Assert.All(generated, character => Assert.Contains(character, allowedCharacters));
    }

    [Fact]
    public async Task Esp32CommandService_ServerNotStarted_ThrowsInvalidOperationException()
    {
        var service = new Esp32CommandService(new MqttServerHolder());

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.SendCommandAsync("device/command", "start"));

        Assert.Equal("MQTT server not started", exception.Message);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 2)]
    [InlineData(90, 150)]
    [InlineData(125, 208)]
    public void DailyReportRowDto_TotalHours_RoundsMinutesToTwoDecimals(int minutes, int expectedHundredths)
    {
        var row = new DailyReportRowDto { TotalMinutes = minutes };

        Assert.Equal(expectedHundredths / 100m, row.TotalHours);
    }
}
