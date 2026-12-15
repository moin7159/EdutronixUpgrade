using DataModel.DTO.Request.RFID;
using DataModel.DTO.Request.User;
using DataModel.DTO.Response;
using DataModel.Model.User;
using Edutronix.Controllers.Datalist;
using Edutronix.Controllers.RFID;
using Edutronix.MQTT;
using Edutronix.Repositry.Interface.Datalist;
using Edutronix.Repositry.Interface.User;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Moq;
using StackExchange.Redis;
using System.Net;
using Xunit;

public class DatalistAndRfidControllerTests
{
    [Fact]
    public async Task StateList_Success_CachesRepositoryResult()
    {
        var expected = new[] { "state" };
        var datalist = new Mock<IDatalist>();
        datalist.Setup(x => x.stateList())
            .ReturnsAsync(new DataReturn { IsSuccess = true, Message = "Loaded", Result = expected });
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var controller = new DatalistController(datalist.Object, cache, Mock.Of<IConnectionMultiplexer>());

        var result = await controller.StateList();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<APIResponse>(ok.Value);
        Assert.True(response.IsSuccess);
        Assert.Equal(expected, response.Result);
        Assert.Same(expected, cache.Get("StateList_All"));
        datalist.Verify(x => x.stateList(), Times.Once);
    }

    [Fact]
    public async Task StateList_CacheHit_DoesNotCallRepositoryAgain()
    {
        var cached = new[] { "cached" };
        var datalist = new Mock<IDatalist>();
        using var cache = new MemoryCache(new MemoryCacheOptions());
        cache.Set("StateList_All", cached);
        var controller = new DatalistController(datalist.Object, cache, Mock.Of<IConnectionMultiplexer>());

        var result = await controller.StateList();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<APIResponse>(ok.Value);
        Assert.True(response.IsSuccess);
        Assert.Same(cached, response.Result);
        datalist.Verify(x => x.stateList(), Times.Never);
    }

    [Fact]
    public async Task StateList_RepositoryFailure_ReturnsBadRequestAndDoesNotCache()
    {
        var datalist = new Mock<IDatalist>();
        datalist.Setup(x => x.stateList())
            .ReturnsAsync(new DataReturn { IsSuccess = false, Message = "Unavailable", Result = Array.Empty<string>() });
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var controller = new DatalistController(datalist.Object, cache, Mock.Of<IConnectionMultiplexer>());

        var result = await controller.StateList();

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        var response = Assert.IsType<APIResponse>(badRequest.Value);
        Assert.False(response.IsSuccess);
        Assert.Equal(HttpStatusCode.BadRequest, response.statusCode);
        Assert.Null(cache.Get("StateList_All"));
    }

    [Fact]
    public async Task RFIDSend_Success_ForwardsRequest()
    {
        var request = new SendRFIDReqDTO { ClientId = "reader-7", RF_ID = "card-9" };
        var repository = new Mock<IRFIDUser>();
        repository.Setup(x => x.rfidSend(request))
            .ReturnsAsync(new DataReturn { IsSuccess = true, Message = "Sent", Result = "queued" });
        var controller = new RFIDController(repository.Object, Mock.Of<IMqttClientPublisher>());

        var result = await controller.RFIDSend(request);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<APIResponse>(ok.Value);
        Assert.True(response.IsSuccess);
        Assert.Equal(HttpStatusCode.OK, response.statusCode);
        repository.Verify(x => x.rfidSend(request), Times.Once);
    }

    [Fact]
    public async Task RFIDLogin_Success_ReturnsRepositoryResult()
    {
        var request = new RFIDLoginReqDTO { UserName = "user", Password = "password" };
        var repository = new Mock<IRFIDUser>();
        repository.Setup(x => x.rfidLogin(request))
            .ReturnsAsync(new DataReturn { IsSuccess = true, Message = "Logged in", Result = "token" });
        var controller = new RFIDController(repository.Object, Mock.Of<IMqttClientPublisher>());

        var result = await controller.RFIDLogin(request);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<APIResponse>(ok.Value);
        Assert.True(response.IsSuccess);
        Assert.Equal("token", response.Result);
    }

    [Fact]
    public async Task ReadNewRFID_PublishesScanRequest()
    {
        var request = new ReadNewRFIDReqDTO { ClientId = "reader-7", USER_ID = "student-3" };
        var publisher = new Mock<IMqttClientPublisher>();
        var controller = new RFIDController(Mock.Of<IRFIDUser>(), publisher.Object);

        var result = await controller.ReadNewRFID(request);

        Assert.IsType<OkObjectResult>(result.Result);
        publisher.Verify(x => x.PublishAsync(
            "rfid/control/reader-7",
            It.Is<string>(payload => payload.Contains("\"action\":\"scan\"") && payload.Contains("\"USER_ID\":\"student-3\"")),
            false), Times.Once);
    }

    [Fact]
    public async Task AssignRFID_RepositoryFailure_DoesNotPublishAcknowledgement()
    {
        var request = new AssignRFIDReqDTO { ClientId = "reader-7", RF_ID = "card-9", USER_ID = "student-3" };
        var repository = new Mock<IRFIDUser>();
        repository.Setup(x => x.assignRFID(request))
            .ReturnsAsync(new DataReturn { IsSuccess = false, Message = "Not assigned", Result = null });
        var publisher = new Mock<IMqttClientPublisher>();
        var controller = new RFIDController(repository.Object, publisher.Object);

        var result = await controller.AssignRFID(request);

        Assert.IsType<BadRequestObjectResult>(result.Result);
        publisher.Verify(x => x.PublishAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>()), Times.Never);
    }

    [Fact]
    public async Task GetIP_ReturnsRequestIpAddress()
    {
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var controller = new DatalistController(Mock.Of<IDatalist>(), cache, Mock.Of<IConnectionMultiplexer>());
        var httpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext();
        httpContext.Connection.RemoteIpAddress = IPAddress.Parse("127.0.0.1");
        controller.ControllerContext = new Microsoft.AspNetCore.Mvc.ControllerContext { HttpContext = httpContext };

        var result = await controller.GetIP();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<APIResponse>(ok.Value);
        Assert.Equal("127.0.0.1", response.Result);
    }

    [Fact]
    public async Task GetUserAgent_ReturnsRequestHeader()
    {
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var controller = new DatalistController(Mock.Of<IDatalist>(), cache, Mock.Of<IConnectionMultiplexer>());
        var httpContext = new Microsoft.AspNetCore.Http.DefaultHttpContext();
        httpContext.Request.Headers.UserAgent = "Test Client";
        controller.ControllerContext = new Microsoft.AspNetCore.Mvc.ControllerContext { HttpContext = httpContext };

        var result = await controller.GetUserAgent();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<APIResponse>(ok.Value);
        Assert.Equal("Test Client", response.Result);
    }
}
