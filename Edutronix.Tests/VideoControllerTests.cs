using DataModel.DTO.Request.Content;
using DataModel.DTO.Response;
using DataModel.Model.User;
using Edutronix.Controllers.Content;
using Edutronix.Repositry.Interface.Content;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using Xunit;

public class VideoControllerTests
{
    private IFormFile CreateFile(string fileName)
    {
        var bytes = new byte[] { 1, 2, 3 };
        var stream = new MemoryStream(bytes);
        return new FormFile(stream, 0, bytes.Length, "file", fileName);
    }

    [Fact]
    public async Task AddVideo_NullFile_ReturnsBadRequest()
    {
        // Arrange
        var mockVideo = new Mock<IVideo>();
        var controller = new VideoController(mockVideo.Object);
        var dto = new VideoMasterDTO { Image = null, file = null };

        // Act
        var result = await controller.AddVideo(dto);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task AddVideo_InvalidImage_ReturnsBadRequest()
    {
        // Arrange
        var mockVideo = new Mock<IVideo>();
        var controller = new VideoController(mockVideo.Object);
        var dto = new VideoMasterDTO
        {
            Image = CreateFile("test.txt"),
            file = CreateFile("test.mp4")
        };

        // Act
        var result = await controller.AddVideo(dto);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task AddVideo_InvalidVideo_ReturnsBadRequest()
    {
        // Arrange
        var mockVideo = new Mock<IVideo>();
        var controller = new VideoController(mockVideo.Object);
        var dto = new VideoMasterDTO
        {
            Image = CreateFile("test.jpg"),
            file = CreateFile("test.avi")
        };

        // Act
        var result = await controller.AddVideo(dto);

        // Assert
        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public async Task AddVideo_ValidFiles_ReturnsOk()
    {
        // Arrange
        var mockVideo = new Mock<IVideo>();
        mockVideo.Setup(x => x.addVideo(It.IsAny<VideoMasterDTO>()))
            .ReturnsAsync(new DataReturn { IsSuccess = true, Message = "Video Uploaded Successfully" });

        var controller = new VideoController(mockVideo.Object);
        var dto = new VideoMasterDTO
        {
            Title = "Test Video",
            Image = CreateFile("test.jpg"),
            file = CreateFile("test.mp4")
        };

        // Act
        var result = await controller.AddVideo(dto);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<APIResponse>(okResult.Value);
        Assert.True(response.IsSuccess);
        Assert.Equal(HttpStatusCode.OK, response.statusCode);
        mockVideo.Verify(x => x.addVideo(dto), Times.Once);
    }

    [Fact]
    public async Task AddVideo_RepositoryFailure_ReturnsBadRequest()
    {
        var mockVideo = new Mock<IVideo>();
        mockVideo.Setup(x => x.addVideo(It.IsAny<VideoMasterDTO>()))
            .ReturnsAsync(new DataReturn { IsSuccess = false, Message = "Upload failed", Result = null });
        var controller = new VideoController(mockVideo.Object);
        var dto = new VideoMasterDTO
        {
            Image = CreateFile("test.png"),
            file = CreateFile("test.mp4")
        };

        var result = await controller.AddVideo(dto);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        var response = Assert.IsType<APIResponse>(badRequest.Value);
        Assert.False(response.IsSuccess);
        Assert.Equal(HttpStatusCode.BadRequest, response.statusCode);
        Assert.Equal("Upload failed", response.Messages);
    }

    [Fact]
    public async Task AllVideos_Success_ReturnsOk()
    {
        var mockVideo = new Mock<IVideo>();
        mockVideo.Setup(x => x.allVideos())
            .ReturnsAsync(new DataReturn { IsSuccess = true, Message = "Videos found", Result = new[] { "video" } });
        var controller = new VideoController(mockVideo.Object);

        var result = await controller.AllVideos();

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<APIResponse>(okResult.Value);
        Assert.True(response.IsSuccess);
        Assert.Equal(HttpStatusCode.OK, response.statusCode);
        mockVideo.Verify(x => x.allVideos(), Times.Once);
    }

    [Fact]
    public async Task AllVideos_Failure_ReturnsBadRequest()
    {
        var mockVideo = new Mock<IVideo>();
        mockVideo.Setup(x => x.allVideos())
            .ReturnsAsync(new DataReturn { IsSuccess = false, Message = "No videos", Result = null });
        var controller = new VideoController(mockVideo.Object);

        var result = await controller.AllVideos();

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        var response = Assert.IsType<APIResponse>(badRequest.Value);
        Assert.False(response.IsSuccess);
        Assert.Equal("No videos", response.Messages);
    }

    [Fact]
    public async Task VideoByCls_Success_PassesClassId()
    {
        var mockVideo = new Mock<IVideo>();
        mockVideo.Setup(x => x.videoByCls(5))
            .ReturnsAsync(new DataReturn { IsSuccess = true, Message = "Found", Result = new[] { "video" } });
        var controller = new VideoController(mockVideo.Object);

        var result = await controller.VideoByCls(5);

        Assert.IsType<OkObjectResult>(result.Result);
        mockVideo.Verify(x => x.videoByCls(5), Times.Once);
    }

    [Fact]
    public async Task VideoByStudent_Success_PassesStudentId()
    {
        var studentId = Guid.NewGuid();
        var mockVideo = new Mock<IVideo>();
        mockVideo.Setup(x => x.videoByStudent(studentId))
            .ReturnsAsync(new DataReturn { IsSuccess = true, Message = "Found", Result = new[] { "video" } });
        var controller = new VideoController(mockVideo.Object);

        var result = await controller.VideoByStudent(studentId);

        Assert.IsType<OkObjectResult>(result.Result);
        mockVideo.Verify(x => x.videoByStudent(studentId), Times.Once);
    }

    [Theory]
    [InlineData("test.txt")]
    [InlineData("test.gif")]
    public async Task UpdtVideo_InvalidImage_ReturnsBadRequest(string fileName)
    {
        var mockVideo = new Mock<IVideo>();
        var controller = new VideoController(mockVideo.Object);
        var dto = new VideoMasterDTO { Image = CreateFile(fileName) };

        var result = await controller.UpdtVideo(10, dto);

        Assert.IsType<BadRequestObjectResult>(result.Result);
        mockVideo.Verify(x => x.updtVideo(It.IsAny<int>(), It.IsAny<VideoMasterDTO>()), Times.Never);
    }

    [Fact]
    public async Task UpdtVideo_InvalidVideo_ReturnsBadRequest()
    {
        var mockVideo = new Mock<IVideo>();
        var controller = new VideoController(mockVideo.Object);
        var dto = new VideoMasterDTO { file = CreateFile("test.avi") };

        var result = await controller.UpdtVideo(10, dto);

        Assert.IsType<BadRequestObjectResult>(result.Result);
        mockVideo.Verify(x => x.updtVideo(It.IsAny<int>(), It.IsAny<VideoMasterDTO>()), Times.Never);
    }

    [Fact]
    public async Task UpdtVideo_ValidRequest_PassesIdAndDto()
    {
        var mockVideo = new Mock<IVideo>();
        mockVideo.Setup(x => x.updtVideo(10, It.IsAny<VideoMasterDTO>()))
            .ReturnsAsync(new DataReturn { IsSuccess = true, Message = "Updated", Result = null });
        var controller = new VideoController(mockVideo.Object);
        var dto = new VideoMasterDTO
        {
            Title = "Updated",
            Image = CreateFile("test.jpeg"),
            file = CreateFile("test.mp4")
        };

        var result = await controller.UpdtVideo(10, dto);

        Assert.IsType<OkObjectResult>(result.Result);
        mockVideo.Verify(x => x.updtVideo(10, dto), Times.Once);
    }

    [Fact]
    public async Task DeleteVideo_Success_PassesId()
    {
        var mockVideo = new Mock<IVideo>();
        mockVideo.Setup(x => x.deleteVideo(12))
            .ReturnsAsync(new DataReturn { IsSuccess = true, Message = "Deleted", Result = null });
        var controller = new VideoController(mockVideo.Object);

        var result = await controller.DeleteVideo(12);

        Assert.IsType<OkObjectResult>(result.Result);
        mockVideo.Verify(x => x.deleteVideo(12), Times.Once);
    }

    [Fact]
    public async Task DeleteVideo_Failure_ReturnsBadRequest()
    {
        var mockVideo = new Mock<IVideo>();
        mockVideo.Setup(x => x.deleteVideo(12))
            .ReturnsAsync(new DataReturn { IsSuccess = false, Message = "Delete failed", Result = null });
        var controller = new VideoController(mockVideo.Object);

        var result = await controller.DeleteVideo(12);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        var response = Assert.IsType<APIResponse>(badRequest.Value);
        Assert.False(response.IsSuccess);
        Assert.Equal("Delete failed", response.Messages);
    }
}