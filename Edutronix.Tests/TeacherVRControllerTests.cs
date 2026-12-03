using System.Security.Claims;
using DataModel.DTO.Request.VR;
using DataModel.Model.User;
using Edutronix.Controllers.Teacher;
using Edutronix.Repositry.Interface.Teacher;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

public class TeacherVRControllerTests
{
    private static TeacherVRController CreateController(Mock<ITeacherVR> repository, Guid teacherId)
    {
        var controller = new TeacherVRController(repository.Object);
        var identity = new ClaimsIdentity(new[] { new Claim("LOGIN_ID", teacherId.ToString()) }, "test");
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
        };
        return controller;
    }

    [Fact]
    public async Task VrList_MismatchedLoginId_ReturnsUnauthorizedWithoutRepositoryCall()
    {
        var id = Guid.NewGuid();
        var repository = new Mock<ITeacherVR>();
        var controller = CreateController(repository, Guid.NewGuid());

        var result = await controller.VrList(id);

        Assert.IsType<UnauthorizedObjectResult>(result.Result);
        repository.Verify(x => x.vrList(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task VrList_DisabledVrMode_ReturnsUnauthorized()
    {
        var teacherId = Guid.NewGuid();
        var repository = new Mock<ITeacherVR>();
        repository.Setup(x => x.vrMode(teacherId)).ReturnsAsync(false);
        var controller = CreateController(repository, teacherId);

        var result = await controller.VrList(teacherId);

        Assert.IsType<UnauthorizedObjectResult>(result.Result);
        repository.Verify(x => x.vrList(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task VrList_EnabledAndSuccessful_ReturnsOkAndPassesId()
    {
        var teacherId = Guid.NewGuid();
        var repository = new Mock<ITeacherVR>();
        repository.Setup(x => x.vrMode(teacherId)).ReturnsAsync(true);
        repository.Setup(x => x.vrList(teacherId))
            .ReturnsAsync(new DataReturn { IsSuccess = true, Message = "Found", Result = new[] { "device" } });
        var controller = CreateController(repository, teacherId);

        var result = await controller.VrList(teacherId);

        Assert.IsType<OkObjectResult>(result.Result);
        repository.Verify(x => x.vrList(teacherId), Times.Once);
    }

    [Fact]
    public async Task CreateGroup_LoginIdMismatch_ReturnsBadRequest()
    {
        var teacherId = Guid.NewGuid();
        var dto = new VRCreateGrpReqDTO { TEACHER_ID = Guid.NewGuid(), GroupName = "Group" };
        var repository = new Mock<ITeacherVR>();
        var controller = CreateController(repository, teacherId);

        var result = await controller.CreateGroup(dto);

        Assert.IsType<BadRequestObjectResult>(result.Result);
        repository.Verify(x => x.createGroup(It.IsAny<VRCreateGrpReqDTO>()), Times.Never);
    }

    [Fact]
    public async Task CreateGroup_ValidRequest_ForwardsDto()
    {
        var teacherId = Guid.NewGuid();
        var dto = new VRCreateGrpReqDTO { TEACHER_ID = teacherId, GroupName = "Group" };
        var repository = new Mock<ITeacherVR>();
        repository.Setup(x => x.vrMode(teacherId)).ReturnsAsync(true);
        repository.Setup(x => x.createGroup(dto))
            .ReturnsAsync(new DataReturn { IsSuccess = true, Message = "Created", Result = 1 });
        var controller = CreateController(repository, teacherId);

        var result = await controller.CreateGroup(dto);

        Assert.IsType<OkObjectResult>(result.Result);
        repository.Verify(x => x.createGroup(dto), Times.Once);
    }
}
