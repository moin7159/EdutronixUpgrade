using DataModel.DTO;
using DataModel.DTO.Request.User;
using DataModel.DTO.Response.User;
using Edutronix.Controllers.User;
using Edutronix.Repositry.Interface.User;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Net;
using System.Threading.Tasks;
using Xunit;

public class UserControllerTests
{
    private UserController CreateController(Mock<IUser> mockUser)
    {
        var httpContext = new DefaultHttpContext();
        httpContext.Connection.RemoteIpAddress = IPAddress.Parse("127.0.0.1");

        var controller = new UserController(mockUser.Object);
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = httpContext
        };
        return controller;
    }

    [Fact]
    public async Task Login_InvalidPlatform_ReturnsBadRequest()
    {
        // Arrange
        var mockUser = new Mock<IUser>();
        var controller = CreateController(mockUser);
        var request = new LoginReqestDTO { Platform = null };

        // Act
        var result = await controller.Login(request);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task Login_WrongUser_ReturnsBadRequest()
    {
        // Arrange
        var mockUser = new Mock<IUser>();
        mockUser.Setup(x => x.Userlogin(It.IsAny<LoginReqestDTO>(), It.IsAny<BrowserDTO>()))
            .ReturnsAsync((LoginDTO)null);

        var controller = CreateController(mockUser);
        var request = new LoginReqestDTO
        {
            UserName = "wrong",
            Password = "wrong",
            Platform = "ANDROID"
        };

        // Act
        var result = await controller.Login(request);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task Login_CorrectUser_ReturnsOk()
    {
        // Arrange
        var mockUser = new Mock<IUser>();
        mockUser.Setup(x => x.Userlogin(It.IsAny<LoginReqestDTO>(), It.IsAny<BrowserDTO>()))
            .ReturnsAsync(new LoginDTO());

        var controller = CreateController(mockUser);
        var request = new LoginReqestDTO
        {
            UserName = "moin",
            Password = "1234",
            Platform = "ANDROID"
        };

        // Act
        var result = await controller.Login(request);

        // Assert
        Assert.IsType<OkObjectResult>(result.Result);
    }
}