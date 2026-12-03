using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text.Encodings.Web;
using DataModel.DTO.Request.Content;
using DataModel.DTO.Request.School;
using DataModel.DTO.Request.Student;
using DataModel.DTO.Request.Teacher;
using DataModel.DTO.Response;
using DataModel.Model.User;
using Edutronix.Controllers.Content;
using Edutronix.Controllers.Student;
using Edutronix.Controllers.Teacher;
using Edutronix.Repositry.Interface.Content;
using Edutronix.Repositry.Interface.Student;
using Edutronix.Repositry.Interface.Teacher;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;

public class LearnerAndContentControllerTests
{
    private static DataReturn Success() => new()
    {
        IsSuccess = true,
        Message = "Success",
        Result = new { Id = 1 }
    };

    private static DataReturn Failure() => new()
    {
        IsSuccess = false,
        Message = "Operation failed",
        Result = null!
    };

    private static void AssertSuccess(ActionResult<APIResponse> result)
    {
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<APIResponse>(ok.Value);
        Assert.True(response.IsSuccess);
        Assert.Equal(HttpStatusCode.OK, response.statusCode);
        Assert.Equal("Success", response.Messages);
    }

    private static IFormFile CreateFile(string fileName)
    {
        var bytes = new byte[] { 1, 2, 3 };
        return new FormFile(new MemoryStream(bytes), 0, bytes.Length, "file", fileName);
    }

    private static T Authenticated<T>(T controller, Guid loginId) where T : ControllerBase
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = TestAuthenticationHandler.SchemeName;
                options.DefaultChallengeScheme = TestAuthenticationHandler.SchemeName;
            })
            .AddScheme<AuthenticationSchemeOptions, TestAuthenticationHandler>(TestAuthenticationHandler.SchemeName, _ => { });

        var context = new DefaultHttpContext
        {
            RequestServices = services.BuildServiceProvider()
        };
        context.Items[TestAuthenticationHandler.LoginIdItem] = loginId.ToString();
        controller.ControllerContext = new ControllerContext { HttpContext = context };
        return controller;
    }

    [Fact]
    public async Task Student_SingleStudent_Success()
    {
        var id = Guid.NewGuid();
        var repository = new Mock<IStudent>();
        repository.Setup(x => x.singleStudent(id)).ReturnsAsync(Success());
        var controller = new StudentController(repository.Object);

        AssertSuccess(await controller.SingleStudent(id));
        repository.Verify(x => x.singleStudent(id), Times.Once);
    }

    [Fact]
    public async Task Student_ClassByStudent_Success()
    {
        var id = Guid.NewGuid();
        var repository = new Mock<IStudent>();
        repository.Setup(x => x.classByStudent(id)).ReturnsAsync(Success());
        var controller = new StudentController(repository.Object);

        AssertSuccess(await controller.ClassByStudent(id));
        repository.Verify(x => x.classByStudent(id), Times.Once);
    }

    [Fact]
    public async Task Student_ClassUpdate_Success_UsesAuthenticatedLoginId()
    {
        var loginId = Guid.NewGuid();
        var repository = new Mock<IStudent>();
        repository.Setup(x => x.updateClass(loginId.ToString(), 4)).ReturnsAsync(Success());
        var controller = Authenticated(new StudentController(repository.Object), loginId);

        AssertSuccess(await controller.ClassUpdate(4));
        repository.Verify(x => x.updateClass(loginId.ToString(), 4), Times.Once);
    }

    [Fact]
    public async Task Student_UpdateStudent_Success()
    {
        var dto = new StudentUpdateDTO { LOGIN_ID = Guid.NewGuid(), FirstName = "Sam" };
        var repository = new Mock<IStudent>();
        repository.Setup(x => x.updateStudent(dto)).ReturnsAsync(Success());
        var controller = new StudentController(repository.Object);

        AssertSuccess(await controller.UpdateStudent(dto));
        repository.Verify(x => x.updateStudent(dto), Times.Once);
    }

    [Fact]
    public async Task Student_StudentProfile_Success()
    {
        var id = Guid.NewGuid();
        var repository = new Mock<IStudent>();
        repository.Setup(x => x.studentProfile(id)).ReturnsAsync(Success());
        var controller = new StudentController(repository.Object);

        AssertSuccess(await controller.StudentProfile(id));
        repository.Verify(x => x.studentProfile(id), Times.Once);
    }

    [Fact]
    public async Task Student_PhotoUpload_Success()
    {
        var id = Guid.NewGuid();
        var file = CreateFile("student.jpg");
        var repository = new Mock<IStudent>();
        repository.Setup(x => x.photoUpload(id, file)).ReturnsAsync(Success());
        var controller = new StudentController(repository.Object);

        AssertSuccess(await controller.PhotoUpload(id, file, "S"));
        repository.Verify(x => x.photoUpload(id, file), Times.Once);
    }

    [Fact]
    public async Task Student_PhotoUpload_InvalidPerson_DoesNotCallRepository()
    {
        var repository = new Mock<IStudent>();
        var controller = new StudentController(repository.Object);

        var result = await controller.PhotoUpload(Guid.NewGuid(), CreateFile("student.jpg"), "X");

        Assert.IsType<BadRequestObjectResult>(result.Result);
        repository.Verify(x => x.photoUpload(It.IsAny<Guid>(), It.IsAny<IFormFile>()), Times.Never);
    }

    [Fact]
    public async Task Student_DemoRequest_Success()
    {
        var loginId = Guid.NewGuid();
        var repository = new Mock<IStudent>();
        repository.Setup(x => x.demoRequest(loginId)).ReturnsAsync(Success());
        var controller = Authenticated(new StudentController(repository.Object), loginId);

        AssertSuccess(await controller.DemoRequest(loginId));
        repository.Verify(x => x.demoRequest(loginId), Times.Once);
    }

    [Fact]
    public async Task Teacher_SingleTeacher_Success()
    {
        var id = Guid.NewGuid();
        var repository = new Mock<ITeacher>();
        repository.Setup(x => x.singleTeacher(id)).ReturnsAsync(Success());
        var controller = new TeacherController(repository.Object);

        AssertSuccess(await controller.SingleTeacher(id));
        repository.Verify(x => x.singleTeacher(id), Times.Once);
    }

    [Fact]
    public async Task Teacher_TeacherProfile_Success()
    {
        var loginId = Guid.NewGuid();
        var repository = new Mock<ITeacher>();
        repository.Setup(x => x.teacherProfile(loginId)).ReturnsAsync(Success());
        var controller = Authenticated(new TeacherController(repository.Object), loginId);

        AssertSuccess(await controller.TeacherProfile(loginId));
        repository.Verify(x => x.teacherProfile(loginId), Times.Once);
    }

    [Fact]
    public async Task Teacher_UpdateTeacher_Success()
    {
        var loginId = Guid.NewGuid();
        var dto = new TeacherUpdateDTO { LOGIN_ID = loginId, FirstName = "Taylor" };
        var repository = new Mock<ITeacher>();
        repository.Setup(x => x.updateTeacher(dto)).ReturnsAsync(Success());
        var controller = Authenticated(new TeacherController(repository.Object), loginId);

        AssertSuccess(await controller.UpdateTeacher(dto));
        repository.Verify(x => x.updateTeacher(dto), Times.Once);
    }

    [Fact]
    public async Task Teacher_TeacherPhotoUpload_Success()
    {
        var loginId = Guid.NewGuid();
        var file = CreateFile("teacher.png");
        var repository = new Mock<ITeacher>();
        repository.Setup(x => x.teacherPhotoUpload(loginId, file)).ReturnsAsync(Success());
        var controller = Authenticated(new TeacherController(repository.Object), loginId);

        AssertSuccess(await controller.TeacherPhotoUpload(loginId, file));
        repository.Verify(x => x.teacherPhotoUpload(loginId, file), Times.Once);
    }

    [Fact]
    public async Task Teacher_ClassByTeacher_Success()
    {
        var loginId = Guid.NewGuid();
        var repository = new Mock<ITeacher>();
        repository.Setup(x => x.classByTeacher(loginId)).ReturnsAsync(Success());
        var controller = Authenticated(new TeacherController(repository.Object), loginId);

        AssertSuccess(await controller.ClassByTeacher(loginId));
        repository.Verify(x => x.classByTeacher(loginId), Times.Once);
    }

    [Fact]
    public async Task TeacherStudent_StudentList_Success()
    {
        var loginId = Guid.NewGuid();
        var repository = new Mock<ITeacherStudent>();
        repository.Setup(x => x.studentList(loginId)).ReturnsAsync(Success());
        var controller = Authenticated(new TeacherStudentController(repository.Object), loginId);

        AssertSuccess(await controller.StudentList(loginId));
        repository.Verify(x => x.studentList(loginId), Times.Once);
    }

    [Fact]
    public async Task TeacherStudent_StudentListByClass_Success()
    {
        var loginId = Guid.NewGuid();
        var repository = new Mock<ITeacherStudent>();
        repository.Setup(x => x.studentListByClass(5, loginId)).ReturnsAsync(Success());
        var controller = Authenticated(new TeacherStudentController(repository.Object), loginId);

        AssertSuccess(await controller.StudentListByClass(5));
        repository.Verify(x => x.studentListByClass(5, loginId), Times.Once);
    }

    [Fact]
    public async Task TeacherStudent_StudentListByStatus_Success()
    {
        var loginId = Guid.NewGuid();
        var repository = new Mock<ITeacherStudent>();
        repository.Setup(x => x.studentListByStatus("ACTIVE", loginId)).ReturnsAsync(Success());
        var controller = Authenticated(new TeacherStudentController(repository.Object), loginId);

        AssertSuccess(await controller.StudentListByStatus("ACTIVE"));
        repository.Verify(x => x.studentListByStatus("ACTIVE", loginId), Times.Once);
    }

    [Fact]
    public async Task TeacherStudent_AddStudent_Success()
    {
        var loginId = Guid.NewGuid();
        var dto = new AddStudentDTO { FirstName = "Ari", CLASS_ID = 3 };
        var repository = new Mock<ITeacherStudent>();
        repository.Setup(x => x.addStudent(loginId, dto)).ReturnsAsync(Success());
        var controller = Authenticated(new TeacherStudentController(repository.Object), loginId);

        AssertSuccess(await controller.AddStudent(dto));
        repository.Verify(x => x.addStudent(loginId, dto), Times.Once);
    }

    [Fact]
    public async Task TeacherStudent_StudentProfile_Success()
    {
        var loginId = Guid.NewGuid();
        var studentId = Guid.NewGuid();
        var repository = new Mock<ITeacherStudent>();
        repository.Setup(x => x.studentProfile(studentId, loginId)).ReturnsAsync(Success());
        var controller = Authenticated(new TeacherStudentController(repository.Object), loginId);

        AssertSuccess(await controller.StudentProfile(studentId));
        repository.Verify(x => x.studentProfile(studentId, loginId), Times.Once);
    }

    [Fact]
    public async Task TeacherStudent_UpdateStudent_Success()
    {
        var loginId = Guid.NewGuid();
        var dto = new StudentUpdateDTO { LOGIN_ID = Guid.NewGuid(), FirstName = "Ari" };
        var repository = new Mock<ITeacherStudent>();
        repository.Setup(x => x.updateStudent(loginId, dto)).ReturnsAsync(Success());
        var controller = Authenticated(new TeacherStudentController(repository.Object), loginId);

        AssertSuccess(await controller.UpdateStudent(dto));
        repository.Verify(x => x.updateStudent(loginId, dto), Times.Once);
    }

    [Fact]
    public async Task TeacherStudent_UpdateClass_Success()
    {
        var loginId = Guid.NewGuid();
        var dto = new UpdateClassDTO { Student_LoginId = Guid.NewGuid(), CLASS_ID = 6 };
        var repository = new Mock<ITeacherStudent>();
        repository.Setup(x => x.updateClass(loginId, dto)).ReturnsAsync(Success());
        var controller = Authenticated(new TeacherStudentController(repository.Object), loginId);

        AssertSuccess(await controller.UpdateClass(dto));
        repository.Verify(x => x.updateClass(loginId, dto), Times.Once);
    }

    [Fact]
    public async Task TeacherStudent_StudentPhotoUpload_Success()
    {
        var teacherId = Guid.NewGuid();
        var studentId = Guid.NewGuid();
        var file = CreateFile("student.jpg");
        var repository = new Mock<ITeacherStudent>();
        repository.Setup(x => x.studentPhotoUpload(teacherId, studentId, file)).ReturnsAsync(Success());
        var controller = Authenticated(new TeacherStudentController(repository.Object), teacherId);

        AssertSuccess(await controller.StudentPhotoUpload(studentId, file));
        repository.Verify(x => x.studentPhotoUpload(teacherId, studentId, file), Times.Once);
    }

    [Fact]
    public async Task TeacherStudent_StudentActivationReq_Success()
    {
        var loginId = Guid.NewGuid();
        var dto = new StudentActivationReqDTO { LOGIN_ID = Guid.NewGuid(), RollNo = "12" };
        var repository = new Mock<ITeacherStudent>();
        repository.Setup(x => x.studentActivationReq(loginId, dto)).ReturnsAsync(Success());
        var controller = Authenticated(new TeacherStudentController(repository.Object), loginId);

        AssertSuccess(await controller.StudentActivationReq(dto));
        repository.Verify(x => x.studentActivationReq(loginId, dto), Times.Once);
    }

    [Fact]
    public async Task Subject_AllSubjects_Success()
    {
        var repository = new Mock<ISubject>();
        repository.Setup(x => x.allSubjects()).ReturnsAsync(Success());
        var controller = new SubjectController(repository.Object);

        AssertSuccess(await controller.AllSubjects());
        repository.Verify(x => x.allSubjects(), Times.Once);
    }

    [Fact]
    public async Task Subject_SubjectByCls_Success()
    {
        var repository = new Mock<ISubject>();
        repository.Setup(x => x.subjectByCls(4)).ReturnsAsync(Success());
        var controller = new SubjectController(repository.Object);

        AssertSuccess(await controller.SubjectByCls(4));
        repository.Verify(x => x.subjectByCls(4), Times.Once);
    }

    [Fact]
    public async Task Subject_SubjectByStudent_Success()
    {
        var id = Guid.NewGuid();
        var repository = new Mock<ISubject>();
        repository.Setup(x => x.subjectByStudent(id)).ReturnsAsync(Success());
        var controller = new SubjectController(repository.Object);

        AssertSuccess(await controller.SubjectByStudent(id));
        repository.Verify(x => x.subjectByStudent(id), Times.Once);
    }

    [Fact]
    public async Task Subject_AddSubject_Success()
    {
        var dto = new SubjectMasterDTO { SubjectName = "Science", Image = CreateFile("science.jpg"), file = CreateFile("notes.pdf") };
        var repository = new Mock<ISubject>();
        repository.Setup(x => x.addSubject(dto)).ReturnsAsync(Success());
        var controller = new SubjectController(repository.Object);

        AssertSuccess(await controller.AddSubject(dto));
        repository.Verify(x => x.addSubject(dto), Times.Once);
    }

    [Fact]
    public async Task Subject_AddSubject_InvalidFile_DoesNotCallRepository()
    {
        var repository = new Mock<ISubject>();
        var controller = new SubjectController(repository.Object);
        var dto = new SubjectMasterDTO { Image = CreateFile("science.jpg"), file = CreateFile("notes.txt") };

        var result = await controller.AddSubject(dto);

        Assert.IsType<BadRequestObjectResult>(result.Result);
        repository.Verify(x => x.addSubject(It.IsAny<SubjectMasterDTO>()), Times.Never);
    }

    [Fact]
    public async Task Subject_UpdtSubject_Success()
    {
        var dto = new SubjectMasterDTO { Image = CreateFile("science.png"), file = CreateFile("notes.pdf") };
        var repository = new Mock<ISubject>();
        repository.Setup(x => x.updtSubject(9, dto)).ReturnsAsync(Success());
        var controller = new SubjectController(repository.Object);

        AssertSuccess(await controller.UpdtSubject(9, dto));
        repository.Verify(x => x.updtSubject(9, dto), Times.Once);
    }

    [Fact]
    public async Task Subject_DeleteSubject_Success()
    {
        var repository = new Mock<ISubject>();
        repository.Setup(x => x.deleteSubject(9)).ReturnsAsync(Success());
        var controller = new SubjectController(repository.Object);

        AssertSuccess(await controller.DeleteSubject(9));
        repository.Verify(x => x.deleteSubject(9), Times.Once);
    }

    [Fact]
    public async Task VRContent_AllContent_Success()
    {
        var repository = new Mock<IVRContent>();
        repository.Setup(x => x.allContent()).ReturnsAsync(Success());
        var controller = new VRContentController(repository.Object);

        AssertSuccess(await controller.AllContent());
        repository.Verify(x => x.allContent(), Times.Once);
    }

    [Fact]
    public async Task VRContent_ContentByCls_Success()
    {
        var repository = new Mock<IVRContent>();
        repository.Setup(x => x.contentByCls(2)).ReturnsAsync(Success());
        var controller = new VRContentController(repository.Object);

        AssertSuccess(await controller.ContentByCls(2));
        repository.Verify(x => x.contentByCls(2), Times.Once);
    }

    [Fact]
    public async Task VRContent_ContentByStudent_Success()
    {
        var id = Guid.NewGuid();
        var repository = new Mock<IVRContent>();
        repository.Setup(x => x.contentByStudent(id)).ReturnsAsync(Success());
        var controller = new VRContentController(repository.Object);

        AssertSuccess(await controller.ContentByStudent(id));
        repository.Verify(x => x.contentByStudent(id), Times.Once);
    }

    [Fact]
    public async Task VRContent_AddContent_Success()
    {
        var dto = new VRContentDTO { Title = "Solar System", Image = CreateFile("space.jpeg"), TypeId = 1 };
        var repository = new Mock<IVRContent>();
        repository.Setup(x => x.addContent(dto)).ReturnsAsync(Success());
        var controller = new VRContentController(repository.Object);

        AssertSuccess(await controller.AddContent(dto));
        repository.Verify(x => x.addContent(dto), Times.Once);
    }

    [Fact]
    public async Task VRContent_AddContent_InvalidImage_DoesNotCallRepository()
    {
        var repository = new Mock<IVRContent>();
        var controller = new VRContentController(repository.Object);
        var dto = new VRContentDTO { Image = CreateFile("space.gif") };

        var result = await controller.AddContent(dto);

        Assert.IsType<BadRequestObjectResult>(result.Result);
        repository.Verify(x => x.addContent(It.IsAny<VRContentDTO>()), Times.Never);
    }

    [Fact]
    public async Task VRContent_UpdtContent_Success()
    {
        var dto = new VRContentDTO { Title = "Updated", Image = CreateFile("space.png") };
        var repository = new Mock<IVRContent>();
        repository.Setup(x => x.updtContent(7, dto)).ReturnsAsync(Success());
        var controller = new VRContentController(repository.Object);

        AssertSuccess(await controller.UpdtContent(7, dto));
        repository.Verify(x => x.updtContent(7, dto), Times.Once);
    }

    [Fact]
    public async Task VRContent_DeleteContent_Success()
    {
        var repository = new Mock<IVRContent>();
        repository.Setup(x => x.deleteContent(7)).ReturnsAsync(Success());
        var controller = new VRContentController(repository.Object);

        AssertSuccess(await controller.DeleteContent(7));
        repository.Verify(x => x.deleteContent(7), Times.Once);
    }

    [Fact]
    public async Task Student_SingleStudent_RepositoryFailure_ReturnsBadRequest()
    {
        var id = Guid.NewGuid();
        var repository = new Mock<IStudent>();
        repository.Setup(x => x.singleStudent(id)).ReturnsAsync(Failure());
        var controller = new StudentController(repository.Object);

        var result = await controller.SingleStudent(id);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        var response = Assert.IsType<APIResponse>(badRequest.Value);
        Assert.False(response.IsSuccess);
        Assert.Equal(HttpStatusCode.BadRequest, response.statusCode);
    }

    [Fact]
    public async Task Teacher_SingleTeacher_RepositoryFailure_ReturnsBadRequest()
    {
        var id = Guid.NewGuid();
        var repository = new Mock<ITeacher>();
        repository.Setup(x => x.singleTeacher(id)).ReturnsAsync(Failure());
        var controller = new TeacherController(repository.Object);

        var result = await controller.SingleTeacher(id);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.False(Assert.IsType<APIResponse>(badRequest.Value).IsSuccess);
    }

    [Fact]
    public async Task TeacherStudent_StudentListByClass_RepositoryFailure_ReturnsBadRequest()
    {
        var loginId = Guid.NewGuid();
        var repository = new Mock<ITeacherStudent>();
        repository.Setup(x => x.studentListByClass(5, loginId)).ReturnsAsync(Failure());
        var controller = Authenticated(new TeacherStudentController(repository.Object), loginId);

        var result = await controller.StudentListByClass(5);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.False(Assert.IsType<APIResponse>(badRequest.Value).IsSuccess);
    }

    [Fact]
    public async Task Subject_DeleteSubject_RepositoryFailure_ReturnsBadRequest()
    {
        var repository = new Mock<ISubject>();
        repository.Setup(x => x.deleteSubject(9)).ReturnsAsync(Failure());
        var controller = new SubjectController(repository.Object);

        var result = await controller.DeleteSubject(9);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.False(Assert.IsType<APIResponse>(badRequest.Value).IsSuccess);
    }

    [Fact]
    public async Task VRContent_DeleteContent_RepositoryFailure_ReturnsBadRequest()
    {
        var repository = new Mock<IVRContent>();
        repository.Setup(x => x.deleteContent(7)).ReturnsAsync(Failure());
        var controller = new VRContentController(repository.Object);

        var result = await controller.DeleteContent(7);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.False(Assert.IsType<APIResponse>(badRequest.Value).IsSuccess);
    }

    private sealed class TestAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        public const string SchemeName = "ControllerUnitTest";
        public const string LoginIdItem = "ControllerUnitTest.LoginId";

        public TestAuthenticationHandler(
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder)
            : base(options, logger, encoder)
        {
        }

        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            var loginId = Context.Items[LoginIdItem]?.ToString() ?? Guid.Empty.ToString();
            var jwt = new JwtSecurityToken(claims: new[] { new Claim("LOGIN_ID", loginId) });
            var token = new JwtSecurityTokenHandler().WriteToken(jwt);
            var properties = new AuthenticationProperties();
            properties.StoreTokens(new[] { new AuthenticationToken { Name = "access_token", Value = token } });
            var identity = new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, loginId) }, Scheme.Name);
            var ticket = new AuthenticationTicket(new ClaimsPrincipal(identity), properties, Scheme.Name);
            return Task.FromResult(AuthenticateResult.Success(ticket));
        }
    }
}
