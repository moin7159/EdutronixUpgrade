using System.Net;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using DataModel.DTO;
using DataModel.DTO.Request.Professional;
using DataModel.DTO.Request.User;
using DataModel.DTO.Request.VR;
using DataModel.DTO.Response;
using DataModel.DTO.Response.User;
using DataModel.Model.User;
using Edutronix.Controllers.Professional;
using Edutronix.Controllers.User;
using Edutronix.Controllers.VRHeadset;
using Edutronix.Helper;
using Edutronix.Repositry.Interface.Professional;
using Edutronix.Repositry.Interface.User;
using Edutronix.Repositry.Interface.Vr;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Moq;
using Xunit;

namespace Edutronix.Tests;

public class AccountAndVrControllerTests
{
    private static DataReturn Success(object? result = null) => new()
    {
        IsSuccess = true,
        Message = "Success",
        Result = result ?? "repository-result"
    };

    private static DataReturn Failure(string message = "Operation failed") => new()
    {
        IsSuccess = false,
        Message = message,
        Result = null!
    };

    private static APIResponse AssertOk(ActionResult<APIResponse> result)
    {
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<APIResponse>(ok.Value);
        Assert.True(response.IsSuccess);
        Assert.Equal(HttpStatusCode.OK, response.statusCode);
        return response;
    }

    private static APIResponse AssertBadRequest(ActionResult<APIResponse> result)
    {
        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        return Assert.IsType<APIResponse>(badRequest.Value);
    }

    private static string CreateToken(Guid loginId)
    {
        var payload = JsonSerializer.Serialize(new Dictionary<string, string>
        {
            ["LOGIN_ID"] = loginId.ToString()
        });
        var header = Base64UrlEncoder.Encode(Encoding.UTF8.GetBytes("{\"alg\":\"none\"}"));
        var encodedPayload = Base64UrlEncoder.Encode(Encoding.UTF8.GetBytes(payload));
        return string.Concat(header, ".", encodedPayload, ".");
    }

    private static void AttachToken(ControllerBase controller, Guid loginId)
    {
        var properties = new AuthenticationProperties();
        properties.StoreTokens(new[]
        {
            new AuthenticationToken { Name = "access_token", Value = CreateToken(loginId) }
        });
        var authentication = new Mock<IAuthenticationService>();
        authentication.Setup(service => service.AuthenticateAsync(It.IsAny<HttpContext>(), It.IsAny<string>()))
            .ReturnsAsync(AuthenticateResult.Success(
                new AuthenticationTicket(new ClaimsPrincipal(), properties, "test")));
        var services = new ServiceCollection();
        services.AddSingleton(authentication.Object);
        var context = new DefaultHttpContext
        {
            RequestServices = services.BuildServiceProvider()
        };
        context.Connection.RemoteIpAddress = IPAddress.Loopback;
        controller.ControllerContext = new ControllerContext { HttpContext = context };
    }

    private static UserController CreateUserController(Mock<IUser> user, Guid? loginId = null)
    {
        var controller = new UserController(user.Object);
        if (loginId.HasValue)
        {
            AttachToken(controller, loginId.Value);
        }
        else
        {
            var context = new DefaultHttpContext();
            context.Connection.RemoteIpAddress = IPAddress.Loopback;
            controller.ControllerContext = new ControllerContext { HttpContext = context };
        }
        return controller;
    }

    private static ProfessionalController CreateProfessionalController(Mock<IProfessional> professional, Guid loginId)
    {
        var controller = new ProfessionalController(professional.Object);
        AttachToken(controller, loginId);
        return controller;
    }

    private static IFormFile CreateFile() => new FormFile(new MemoryStream(new byte[] { 1, 2, 3 }), 0, 3, "file", "profile.jpg");

    [Fact]
    public async Task SingleProfessional_SuccessAndRepositoryFailure_AreMapped()
    {
        var id = Guid.NewGuid();
        var professional = new Mock<IProfessional>();
        professional.Setup(x => x.singleProfessional(id)).ReturnsAsync(Success("profile"));
        var controller = new ProfessionalController(professional.Object);

        var successful = AssertOk(await controller.SingleProfessional(id));
        Assert.Equal("profile", successful.Result);
        professional.Setup(x => x.singleProfessional(id)).ReturnsAsync(Failure("not found"));

        var failed = AssertBadRequest(await controller.SingleProfessional(id));
        Assert.False(failed.IsSuccess);
        Assert.Equal("not found", failed.Messages);
    }

    [Fact]
    public async Task ProfessionalProfile_RejectsMismatchedTokenAndMapsSuccess()
    {
        var loginId = Guid.NewGuid();
        var repository = new Mock<IProfessional>();
        var controller = CreateProfessionalController(repository, loginId);

        var rejected = AssertBadRequest(await controller.ProfessionalProfile(Guid.NewGuid()));
        Assert.Equal("Invalid Token / Login ID", rejected.Messages);
        repository.Verify(x => x.professionalProfile(It.IsAny<Guid>()), Times.Never);

        repository.Setup(x => x.professionalProfile(loginId)).ReturnsAsync(Success("profile"));
        Assert.Equal("profile", AssertOk(await controller.ProfessionalProfile(loginId)).Result);
    }

    [Fact]
    public async Task UpdateProfessional_RejectsMismatchedTokenAndMapsSuccess()
    {
        var loginId = Guid.NewGuid();
        var repository = new Mock<IProfessional>();
        var controller = CreateProfessionalController(repository, loginId);
        var request = new ProfessionalUpdateDTO { LOGIN_ID = Guid.NewGuid(), FirstName = "Ada" };

        Assert.Equal("Invalid Token / Login ID", AssertBadRequest(await controller.UpdateProfessional(request)).Messages);
        repository.Verify(x => x.updateProfessional(It.IsAny<ProfessionalUpdateDTO>()), Times.Never);

        request.LOGIN_ID = loginId;
        repository.Setup(x => x.updateProfessional(request)).ReturnsAsync(Success("updated"));
        Assert.Equal("updated", AssertOk(await controller.UpdateProfessional(request)).Result);
    }

    [Fact]
    public async Task ProfessionalPhotoUpload_RejectsMismatchedTokenAndMapsSuccess()
    {
        var loginId = Guid.NewGuid();
        var repository = new Mock<IProfessional>();
        var controller = CreateProfessionalController(repository, loginId);
        var file = CreateFile();

        Assert.Equal("Invalid Token / Login ID", AssertBadRequest(await controller.ProfessionalPhotoUpload(Guid.NewGuid(), file)).Messages);
        repository.Verify(x => x.professionalPhotoUpload(It.IsAny<Guid>(), It.IsAny<IFormFile>()), Times.Never);

        repository.Setup(x => x.professionalPhotoUpload(loginId, file)).ReturnsAsync(Success("uploaded.jpg"));
        Assert.Equal("uploaded.jpg", AssertOk(await controller.ProfessionalPhotoUpload(loginId, file)).Result);
    }

    [Fact]
    public async Task ProfessionalList_RejectsMismatchedTokenAndMapsSuccess()
    {
        var loginId = Guid.NewGuid();
        var repository = new Mock<IProfessional>();
        var controller = CreateProfessionalController(repository, loginId);

        Assert.Equal("Invalid Token / Login ID", AssertBadRequest(await controller.ProfessionalList(Guid.NewGuid())).Messages);
        repository.Verify(x => x.professionalList(It.IsAny<Guid>()), Times.Never);

        repository.Setup(x => x.professionalList(loginId)).ReturnsAsync(Success("professionals"));
        Assert.Equal("professionals", AssertOk(await controller.ProfessionalList(loginId)).Result);
    }

    [Fact]
    public async Task ProfListByProfession_MapsSuccessAndRepositoryFailure()
    {
        var repository = new Mock<IProfessional>();
        repository.Setup(x => x.profListByProfession("Engineer")).ReturnsAsync(Success("professionals"));
        var controller = new ProfessionalController(repository.Object);

        Assert.Equal("professionals", AssertOk(await controller.ProfListByProfession("Engineer")).Result);
        repository.Setup(x => x.profListByProfession("Unknown")).ReturnsAsync(Failure("not found"));
        Assert.Equal("not found", AssertBadRequest(await controller.ProfListByProfession("Unknown")).Messages);
    }

    [Fact]
    public async Task GetToken_StoresRequestIpAndMapsSuccessOrInvalidCredentials()
    {
        var repository = new Mock<IVr>();
        var request = new VRLoginReqDTO { UniqueId = "headset", Password = "secret" };
        repository.Setup(x => x.Vrlogin(request)).ReturnsAsync(Success("token"));
        var controller = new VRHeadsetController(repository.Object);
        var context = new DefaultHttpContext();
        context.Connection.RemoteIpAddress = IPAddress.Parse("192.0.2.10");
        controller.ControllerContext = new ControllerContext { HttpContext = context };

        Assert.Equal("token", AssertOk(await controller.GetToken(request)).Result);
        Assert.Equal("192.0.2.10", request.RequestIp);

        repository.Setup(x => x.Vrlogin(request)).ReturnsAsync((DataReturn)null!);
        var rejected = AssertBadRequest(await controller.GetToken(request));
        Assert.Equal("Username or Password Incorrect", rejected.Messages);
    }

    [Fact]
    public async Task AddUID_MapsSuccessAndRepositoryFailure()
    {
        var request = new VRAddUIDReqDTO { UniqueId = "headset", SerialNumber = "serial", Password = "secret" };
        var repository = new Mock<IVr>();
        repository.Setup(x => x.addUID(request)).ReturnsAsync(Success("added"));
        var controller = new VRHeadsetController(repository.Object);

        Assert.Equal("added", AssertOk(await controller.AddUID(request)).Result);
        repository.Setup(x => x.addUID(request)).ReturnsAsync(Failure("already exists"));
        Assert.Equal("already exists", AssertBadRequest(await controller.AddUID(request)).Messages);
    }

    [Fact]
    public async Task Register_ValidAppRequestForwardsRequestAndMapsSuccessAndFailure()
    {
        var request = new RegisterationRequestDTO { Platform = "ANDROID", Email = "user@example.com" };
        var repository = new Mock<IUser>();
        repository.Setup(x => x.UserRegistration(request, It.IsAny<BrowserDTO>())).ReturnsAsync(Success("registered"));
        var controller = CreateUserController(repository);

        Assert.Equal("registered", AssertOk(await controller.Register(request)).Result);
        repository.Verify(x => x.UserRegistration(request, It.Is<BrowserDTO>(b =>
            b.Plaform == "ANDROID" && b.Browser == "ANDROID APP" && b.RequestIp == "127.0.0.1")), Times.Once);

        repository.Setup(x => x.UserRegistration(request, It.IsAny<BrowserDTO>())).ReturnsAsync(Failure("duplicate"));
        Assert.Equal("duplicate", AssertBadRequest(await controller.Register(request)).Messages);
    }

    [Fact]
    public async Task Register_RejectsInvalidPlatformAndMissingWebUserAgent()
    {
        var repository = new Mock<IUser>();
        var controller = CreateUserController(repository);

        Assert.Equal("Invalid Platform", AssertBadRequest(await controller.Register(new RegisterationRequestDTO { Platform = " " })).Messages);
        Assert.Equal("Request missing USER-AGENT", AssertBadRequest(await controller.Register(new RegisterationRequestDTO { Platform = "WEB" })).Messages);
        repository.Verify(x => x.UserRegistration(It.IsAny<RegisterationRequestDTO>(), It.IsAny<BrowserDTO>()), Times.Never);
    }

    [Fact]
    public async Task GetOTP_MismatchedTokenIsRejectedWithoutCallingOutboundOtpService()
    {
        var loginId = Guid.NewGuid();
        var repository = new Mock<IUser>();
        var controller = CreateUserController(repository, loginId);

        Assert.Equal("Invalid ID or Token", AssertBadRequest(await controller.GetOTP(Guid.NewGuid())).Messages);
        repository.Verify(x => x.GetOTP(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task SubmitOTP_RejectsInvalidOtpAndActivatesMatchingAccount()
    {
        var loginId = Guid.NewGuid();
        var repository = new Mock<IUser>();
        var controller = CreateUserController(repository, loginId);
        var otp = new Otp();
        var invalidOtp = new SubmitOtpDTO { LOGIN_ID = loginId, OTP_Key = otp.Encrypt("123456"), OTP = "000000" };

        Assert.Equal("Invalid OTP", AssertBadRequest(await controller.SubmitOTP(invalidOtp)).Messages);
        repository.Verify(x => x.UserActivate(It.IsAny<Guid>()), Times.Never);

        var validOtp = new SubmitOtpDTO { LOGIN_ID = loginId, OTP_Key = otp.Encrypt("123456"), OTP = "123456" };
        repository.Setup(x => x.UserActivate(loginId)).ReturnsAsync(Success("activated"));
        Assert.Equal("activated", AssertOk(await controller.SubmitOTP(validOtp)).Result);
    }

    [Fact]
    public async Task ChangePassword_RejectsSamePasswordAndMapsSuccessfulChange()
    {
        var loginId = Guid.NewGuid();
        var repository = new Mock<IUser>();
        var controller = CreateUserController(repository, loginId);

        var unchanged = new ChangePasswordDTO { LOGIN_ID = loginId, CurrentPassword = "same", NewPassword = "same" };
        Assert.Equal("Current Password and New Password can not be same.", AssertBadRequest(await controller.ChangePassword(unchanged)).Result);
        repository.Verify(x => x.changePassword(It.IsAny<ChangePasswordDTO>()), Times.Never);

        var request = new ChangePasswordDTO { LOGIN_ID = loginId, CurrentPassword = "old", NewPassword = "new" };
        repository.Setup(x => x.changePassword(request)).ReturnsAsync(Success("changed"));
        Assert.Equal("changed", AssertOk(await controller.ChangePassword(request)).Result);
    }

    [Fact]
    public async Task ChangePassword_RejectsMismatchedLoginId()
    {
        var repository = new Mock<IUser>();
        var controller = CreateUserController(repository, Guid.NewGuid());
        var request = new ChangePasswordDTO { LOGIN_ID = Guid.NewGuid(), CurrentPassword = "old", NewPassword = "new" };

        Assert.Equal("Invalid ID or Token", AssertBadRequest(await controller.ChangePassword(request)).Messages);
        repository.Verify(x => x.changePassword(It.IsAny<ChangePasswordDTO>()), Times.Never);
    }

    [Fact]
    public async Task NewPassword_ValidOtpUpdatesPasswordAndRejectsMismatchedConfirmation()
    {
        var loginId = Guid.NewGuid();
        var repository = new Mock<IUser>();
        var controller = CreateUserController(repository);
        var key = new Otp().Encrypt("654321");
        var mismatch = new NewPasswordDTO
        {
            LOGIN_ID = loginId, OTP_Key = key, OTP = "654321", Password = "new", ConfirmPassword = "different"
        };

        Assert.Equal("New Password and Confirm Password not Maching", AssertBadRequest(await controller.NewPassword(mismatch)).Messages);
        repository.Verify(x => x.newPassword(It.IsAny<Guid>(), It.IsAny<string>()), Times.Never);

        var request = new NewPasswordDTO
        {
            LOGIN_ID = loginId, OTP_Key = key, OTP = "654321", Password = "new", ConfirmPassword = "new"
        };
        repository.Setup(x => x.newPassword(loginId, "new")).ReturnsAsync(Success("password changed"));
        Assert.Equal("password changed", AssertOk(await controller.NewPassword(request)).Result);
    }

    [Fact]
    public async Task NewPassword_RejectsInvalidOtp()
    {
        var repository = new Mock<IUser>();
        var controller = CreateUserController(repository);
        var request = new NewPasswordDTO
        {
            LOGIN_ID = Guid.NewGuid(), OTP_Key = new Otp().Encrypt("654321"), OTP = "000000",
            Password = "new", ConfirmPassword = "new"
        };

        Assert.Equal("Invalid OTP", AssertBadRequest(await controller.NewPassword(request)).Messages);
        repository.Verify(x => x.newPassword(It.IsAny<Guid>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task SessionValidate_RejectsMismatchedTokenAndMapsSuccess()
    {
        var loginId = Guid.NewGuid();
        var repository = new Mock<IUser>();
        var controller = CreateUserController(repository, loginId);

        Assert.Equal("Invalid ID or Token", AssertBadRequest(await controller.SessionValidate(Guid.NewGuid())).Messages);
        repository.Verify(x => x.sessionValidate(It.IsAny<Guid>(), It.IsAny<string>()), Times.Never);

        repository.Setup(x => x.sessionValidate(loginId, It.Is<string>(token => token == CreateToken(loginId))))
            .ReturnsAsync(Success("valid"));
        Assert.Equal("valid", AssertOk(await controller.SessionValidate(loginId)).Result);
    }

    [Fact]
    public async Task ChangeMobileAndChangeEmail_RejectMismatchedTokenWithoutRequestingOtp()
    {
        var repository = new Mock<IUser>();
        var controller = CreateUserController(repository, Guid.NewGuid());
        var request = new ChangeContactDTO { LOGIN_ID = Guid.NewGuid(), NewContact = "new", Password = "secret" };

        Assert.Equal("Invalid Token / Login ID", AssertBadRequest(await controller.ChangeMobile(request)).Messages);
        Assert.Equal("Invalid Token / Login ID", AssertBadRequest(await controller.ChangeEmail(request)).Messages);
        repository.Verify(x => x.changeMobile(It.IsAny<ChangeContactDTO>()), Times.Never);
        repository.Verify(x => x.changeEmail(It.IsAny<ChangeContactDTO>()), Times.Never);
    }

    [Fact]
    public async Task ConfirmChange_RejectsInvalidOtpAndMapsValidMobileConfirmation()
    {
        var loginId = Guid.NewGuid();
        var repository = new Mock<IUser>();
        var controller = CreateUserController(repository, loginId);
        var otp = new Otp();
        var invalid = new ConfirmChangeReqDTO
        {
            LOGIN_ID = loginId, OTP_Key = otp.Encrypt("123456"), OTP = "000000", Contact_key = otp.Encrypt("5551234")
        };

        Assert.Equal("Invalid OTP", AssertBadRequest(await controller.ConfirmChange(invalid)).Messages);
        repository.Verify(x => x.confirmChange(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);

        var valid = new ConfirmChangeReqDTO
        {
            LOGIN_ID = loginId, OTP_Key = otp.Encrypt("123456"), OTP = "123456", Contact_key = otp.Encrypt("5551234")
        };
        repository.Setup(x => x.confirmChange(loginId, "5551234", "MOBILE")).ReturnsAsync(Success("confirmed"));
        Assert.Equal("confirmed", AssertOk(await controller.ConfirmChange(valid)).Result);
    }

    [Fact]
    public async Task ConfirmChange_RejectsMismatchedToken()
    {
        var repository = new Mock<IUser>();
        var controller = CreateUserController(repository, Guid.NewGuid());
        var request = new ConfirmChangeReqDTO { LOGIN_ID = Guid.NewGuid() };

        Assert.Equal("Invalid Token / Login ID", AssertBadRequest(await controller.ConfirmChange(request)).Messages);
        repository.Verify(x => x.confirmChange(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public void DownloadGLB_RejectsTraversalAndReportsMissingFile()
    {
        var controller = new UserController(Mock.Of<IUser>());

        Assert.IsType<BadRequestResult>(controller.DownloadGLB(Path.Combine("..", "outside.glb")));
        Assert.IsType<NotFoundResult>(controller.DownloadGLB("missing-" + Guid.NewGuid() + ".glb"));
    }

    [Fact]
    public void Android_RejectsTraversalAndReportsMissingFile()
    {
        var controller = new UserController(Mock.Of<IUser>());

        Assert.IsType<BadRequestResult>(controller.Android(Path.Combine("..", "outside.apk")));
        Assert.IsType<NotFoundResult>(controller.Android("missing-" + Guid.NewGuid() + ".apk"));
    }
}
