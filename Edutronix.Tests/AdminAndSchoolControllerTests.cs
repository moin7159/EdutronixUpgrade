using DataModel.DTO.Request.Admin;
using DataModel.DTO.Request.Professional;
using DataModel.DTO.Request.School;
using DataModel.DTO.Request.Student;
using DataModel.DTO.Request.Teacher;
using DataModel.DTO.Response;
using DataModel.Model.User;
using Edutronix.Controllers.Admin;
using Edutronix.Controllers.School;
using Edutronix.Repositry.Interface.Admin;
using Edutronix.Repositry.Interface.School;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Moq;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace Edutronix.Tests;

public class AdminAndSchoolControllerTests
{
    private static DataReturn Success() => new()
    {
        IsSuccess = true,
        Message = "Success",
        Result = "repository-result"
    };

    private static APIResponse AssertSuccess(ActionResult<APIResponse> actionResult)
    {
        var ok = Assert.IsType<OkObjectResult>(actionResult.Result);
        var response = Assert.IsType<APIResponse>(ok.Value);
        Assert.True(response.IsSuccess);
        Assert.Equal(HttpStatusCode.OK, response.statusCode);
        Assert.Equal("Success", response.Messages);
        Assert.Equal("repository-result", response.Result);
        return response;
    }

    private static APIResponse AssertBadRequest(ActionResult<APIResponse> actionResult)
    {
        var badRequest = Assert.IsType<BadRequestObjectResult>(actionResult.Result);
        return Assert.IsType<APIResponse>(badRequest.Value);
    }

    private static void AttachLogin(ControllerBase controller, Guid loginId)
    {
        var tokenPayload = JsonSerializer.Serialize(new Dictionary<string, string>
        {
            ["LOGIN_ID"] = loginId.ToString()
        });
        var tokenHeader = Base64UrlEncoder.Encode(Encoding.UTF8.GetBytes("{\"alg\":\"none\"}"));
        var encodedPayload = Base64UrlEncoder.Encode(Encoding.UTF8.GetBytes(tokenPayload));
        var token = string.Concat(tokenHeader, ".", encodedPayload, ".");
        var properties = new AuthenticationProperties();
        properties.StoreTokens(new[]
        {
            new AuthenticationToken { Name = "access_token", Value = token }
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
        controller.ControllerContext = new ControllerContext { HttpContext = context };
    }

    private static IFormFile CreateFile()
    {
        var bytes = new byte[] { 1, 2, 3 };
        return new FormFile(new MemoryStream(bytes), 0, bytes.Length, "file", "profile.jpg");
    }

    [Fact]
    public async Task AdminProflList_Success_UsesRepository()
    {
        var loginId = Guid.NewGuid();
        var admin = new Mock<IAdmin>();
        admin.Setup(repo => repo.adminProflList()).ReturnsAsync(Success());
        var controller = new AdminController(admin.Object);
        AttachLogin(controller, loginId);

        AssertSuccess(await controller.AdminProflList(loginId));
        admin.Verify(repo => repo.adminProflList(), Times.Once);
    }

    [Fact]
    public async Task AdminProflList_InvalidLogin_DoesNotCallRepository()
    {
        var admin = new Mock<IAdmin>();
        var controller = new AdminController(admin.Object);
        AttachLogin(controller, Guid.NewGuid());

        var response = AssertBadRequest(await controller.AdminProflList(Guid.NewGuid()));

        Assert.False(response.IsSuccess);
        Assert.Equal(HttpStatusCode.Unauthorized, response.statusCode);
        Assert.Equal("Invalid Token / Login ID", response.Messages);
        admin.Verify(repo => repo.adminProflList(), Times.Never);
    }

    [Fact]
    public async Task AdminProflListByProfession_Success_PassesProfession()
    {
        const string profession = "Teacher";
        var admin = new Mock<IAdmin>();
        admin.Setup(repo => repo.adminProflListByProfession(profession)).ReturnsAsync(Success());
        var controller = new AdminController(admin.Object);

        AssertSuccess(await controller.AdminProflListByProfession(profession));
        admin.Verify(repo => repo.adminProflListByProfession(profession), Times.Once);
    }

    [Fact]
    public async Task AdminProfProfile_Success_PassesId()
    {
        var id = Guid.NewGuid();
        var admin = new Mock<IAdmin>();
        admin.Setup(repo => repo.adminProfProfile(id)).ReturnsAsync(Success());
        var controller = new AdminController(admin.Object);

        AssertSuccess(await controller.AdminProfProfile(id));
        admin.Verify(repo => repo.adminProfProfile(id), Times.Once);
    }

    [Fact]
    public async Task AdminUpdateProf_Success_PassesRequest()
    {
        var loginId = Guid.NewGuid();
        var request = new ProfessionalUpdateDTO { LOGIN_ID = loginId };
        var admin = new Mock<IAdmin>();
        admin.Setup(repo => repo.adminUpdateProf(request)).ReturnsAsync(Success());
        var controller = new AdminController(admin.Object);
        AttachLogin(controller, loginId);

        AssertSuccess(await controller.AdminUpdateProf(request));
        admin.Verify(repo => repo.adminUpdateProf(request), Times.Once);
    }

    [Fact]
    public async Task AdminUpdateProf_MismatchedLogin_DoesNotCallRepository()
    {
        var admin = new Mock<IAdmin>();
        var controller = new AdminController(admin.Object);
        AttachLogin(controller, Guid.NewGuid());

        var response = AssertBadRequest(await controller.AdminUpdateProf(new ProfessionalUpdateDTO { LOGIN_ID = Guid.NewGuid() }));

        Assert.False(response.IsSuccess);
        Assert.Equal(HttpStatusCode.Unauthorized, response.statusCode);
        admin.Verify(repo => repo.adminUpdateProf(It.IsAny<ProfessionalUpdateDTO>()), Times.Never);
    }

    [Fact]
    public async Task AdminProfPhotoUpload_Success_PassesFileAndLoginId()
    {
        var id = Guid.NewGuid();
        var file = CreateFile();
        var admin = new Mock<IAdmin>();
        admin.Setup(repo => repo.adminProfPhotoUpload(id, file)).ReturnsAsync(Success());
        var controller = new AdminController(admin.Object);

        AssertSuccess(await controller.AdminProfPhotoUpload(id, file));
        admin.Verify(repo => repo.adminProfPhotoUpload(id, file), Times.Once);
    }

    [Fact]
    public async Task Admins_ReturnsRequestedId()
    {
        var id = Guid.NewGuid();
        var controller = new AdminController(new Mock<IAdmin>().Object);

        var result = await controller.Admins(id);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var response = Assert.IsType<APIResponse>(ok.Value);
        Assert.True(response.IsSuccess);
        Assert.Equal(HttpStatusCode.OK, response.statusCode);
        Assert.Equal(id, response.Result);
    }

    [Fact]
    public async Task StudActReqList_Success_UsesRepository()
    {
        var loginId = Guid.NewGuid();
        var admin = new Mock<IAdmin>();
        admin.Setup(repo => repo.studActReqList()).ReturnsAsync(Success());
        var controller = new AdminController(admin.Object);
        AttachLogin(controller, loginId);

        AssertSuccess(await controller.StudActReqList(loginId));
        admin.Verify(repo => repo.studActReqList(), Times.Once);
    }

    [Fact]
    public async Task StudActReqAll_Success_UsesRepository()
    {
        var loginId = Guid.NewGuid();
        var admin = new Mock<IAdmin>();
        admin.Setup(repo => repo.studActReqAll()).ReturnsAsync(Success());
        var controller = new AdminController(admin.Object);
        AttachLogin(controller, loginId);

        AssertSuccess(await controller.StudActReqAll(loginId));
        admin.Verify(repo => repo.studActReqAll(), Times.Once);
    }

    [Fact]
    public async Task TeachActReqList_Success_UsesRepository()
    {
        var loginId = Guid.NewGuid();
        var admin = new Mock<IAdmin>();
        admin.Setup(repo => repo.teachActReqList()).ReturnsAsync(Success());
        var controller = new AdminController(admin.Object);
        AttachLogin(controller, loginId);

        AssertSuccess(await controller.TeachActReqList(loginId));
        admin.Verify(repo => repo.teachActReqList(), Times.Once);
    }

    [Fact]
    public async Task TeachActReqAll_Success_UsesRepository()
    {
        var loginId = Guid.NewGuid();
        var admin = new Mock<IAdmin>();
        admin.Setup(repo => repo.teachActReqAll()).ReturnsAsync(Success());
        var controller = new AdminController(admin.Object);
        AttachLogin(controller, loginId);

        AssertSuccess(await controller.TeachActReqAll(loginId));
        admin.Verify(repo => repo.teachActReqAll(), Times.Once);
    }

    [Fact]
    public async Task StudentActivation_Success_PassesAdminAndRequest()
    {
        var loginId = Guid.NewGuid();
        var request = new StudActReqDTO();
        var admin = new Mock<IAdmin>();
        admin.Setup(repo => repo.studentActivation(loginId, request)).ReturnsAsync(Success());
        var controller = new AdminController(admin.Object);
        AttachLogin(controller, loginId);

        AssertSuccess(await controller.StudentActivation(request));
        admin.Verify(repo => repo.studentActivation(loginId, request), Times.Once);
    }

    [Fact]
    public async Task TeacherActivation_Success_PassesAdminAndRequest()
    {
        var loginId = Guid.NewGuid();
        var request = new StudActReqDTO();
        var admin = new Mock<IAdmin>();
        admin.Setup(repo => repo.teacherActivation(loginId, request)).ReturnsAsync(Success());
        var controller = new AdminController(admin.Object);
        AttachLogin(controller, loginId);

        AssertSuccess(await controller.TeacherActivation(request));
        admin.Verify(repo => repo.teacherActivation(loginId, request), Times.Once);
    }

    [Fact]
    public async Task SchoolProfile_Success_UsesRepository()
    {
        var loginId = Guid.NewGuid();
        var school = new Mock<ISchool>();
        school.Setup(repo => repo.schoolProfile(loginId)).ReturnsAsync(Success());
        var controller = new SchoolController(school.Object);
        AttachLogin(controller, loginId);

        AssertSuccess(await controller.SchoolProfile(loginId));
        school.Verify(repo => repo.schoolProfile(loginId), Times.Once);
    }

    [Fact]
    public async Task SchoolProfile_MismatchedLogin_DoesNotCallRepository()
    {
        var school = new Mock<ISchool>();
        var controller = new SchoolController(school.Object);
        AttachLogin(controller, Guid.NewGuid());

        var response = AssertBadRequest(await controller.SchoolProfile(Guid.NewGuid()));

        Assert.False(response.IsSuccess);
        Assert.Equal(HttpStatusCode.Unauthorized, response.statusCode);
        school.Verify(repo => repo.schoolProfile(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task UpdateSchool_Success_PassesRequest()
    {
        var loginId = Guid.NewGuid();
        var request = new UpdateSchoolDTO { LOGIN_ID = loginId };
        var school = new Mock<ISchool>();
        school.Setup(repo => repo.updateSchool(request)).ReturnsAsync(Success());
        var controller = new SchoolController(school.Object);
        AttachLogin(controller, loginId);

        AssertSuccess(await controller.UpdateSchool(request));
        school.Verify(repo => repo.updateSchool(request), Times.Once);
    }

    [Fact]
    public async Task ClassList_Success_PassesSchoolId()
    {
        var loginId = Guid.NewGuid();
        var school = new Mock<ISchool>();
        school.Setup(repo => repo.classList(loginId)).ReturnsAsync(Success());
        var controller = new SchoolController(school.Object);
        AttachLogin(controller, loginId);

        AssertSuccess(await controller.ClassList(loginId));
        school.Verify(repo => repo.classList(loginId), Times.Once);
    }

    [Fact]
    public async Task StudentList_Success_UsesRepository()
    {
        var loginId = Guid.NewGuid();
        var repository = new Mock<ISchoolStudent>();
        repository.Setup(repo => repo.studentList(loginId)).ReturnsAsync(Success());
        var controller = new SchoolStudentController(repository.Object);
        AttachLogin(controller, loginId);

        AssertSuccess(await controller.StudentList(loginId));
        repository.Verify(repo => repo.studentList(loginId), Times.Once);
    }

    [Fact]
    public async Task StudentListByClass_Success_PassesClassAndSchoolId()
    {
        var loginId = Guid.NewGuid();
        var repository = new Mock<ISchoolStudent>();
        repository.Setup(repo => repo.studentListByClass(7, loginId)).ReturnsAsync(Success());
        var controller = new SchoolStudentController(repository.Object);
        AttachLogin(controller, loginId);

        AssertSuccess(await controller.StudentListByClass(7));
        repository.Verify(repo => repo.studentListByClass(7, loginId), Times.Once);
    }

    [Fact]
    public async Task StudentListByStatus_Success_PassesStatusAndSchoolId()
    {
        const string status = "ACTIVE";
        var loginId = Guid.NewGuid();
        var repository = new Mock<ISchoolStudent>();
        repository.Setup(repo => repo.studentListByStatus(status, loginId)).ReturnsAsync(Success());
        var controller = new SchoolStudentController(repository.Object);
        AttachLogin(controller, loginId);

        AssertSuccess(await controller.StudentListByStatus(status));
        repository.Verify(repo => repo.studentListByStatus(status, loginId), Times.Once);
    }

    [Fact]
    public async Task AddStudent_Success_PassesSchoolIdAndRequest()
    {
        var loginId = Guid.NewGuid();
        var request = new AddStudentDTO();
        var repository = new Mock<ISchoolStudent>();
        repository.Setup(repo => repo.addStudent(loginId, request)).ReturnsAsync(Success());
        var controller = new SchoolStudentController(repository.Object);
        AttachLogin(controller, loginId);

        AssertSuccess(await controller.AddStudent(request));
        repository.Verify(repo => repo.addStudent(loginId, request), Times.Once);
    }

    [Fact]
    public async Task StudentProfile_Success_PassesStudentAndSchoolIds()
    {
        var studentId = Guid.NewGuid();
        var schoolId = Guid.NewGuid();
        var repository = new Mock<ISchoolStudent>();
        repository.Setup(repo => repo.studentProfile(studentId, schoolId)).ReturnsAsync(Success());
        var controller = new SchoolStudentController(repository.Object);
        AttachLogin(controller, schoolId);

        AssertSuccess(await controller.StudentProfile(studentId));
        repository.Verify(repo => repo.studentProfile(studentId, schoolId), Times.Once);
    }

    [Fact]
    public async Task UpdateStudent_Success_PassesSchoolIdAndRequest()
    {
        var schoolId = Guid.NewGuid();
        var request = new StudentUpdateDTO();
        var repository = new Mock<ISchoolStudent>();
        repository.Setup(repo => repo.updateStudent(schoolId, request)).ReturnsAsync(Success());
        var controller = new SchoolStudentController(repository.Object);
        AttachLogin(controller, schoolId);

        AssertSuccess(await controller.UpdateStudent(request));
        repository.Verify(repo => repo.updateStudent(schoolId, request), Times.Once);
    }

    [Fact]
    public async Task UpdateClass_Success_PassesSchoolIdAndRequest()
    {
        var schoolId = Guid.NewGuid();
        var request = new UpdateClassDTO();
        var repository = new Mock<ISchoolStudent>();
        repository.Setup(repo => repo.updateClass(schoolId, request)).ReturnsAsync(Success());
        var controller = new SchoolStudentController(repository.Object);
        AttachLogin(controller, schoolId);

        AssertSuccess(await controller.UpdateClass(request));
        repository.Verify(repo => repo.updateClass(schoolId, request), Times.Once);
    }

    [Fact]
    public async Task StudentPhotoUpload_Success_PassesSchoolStudentAndFile()
    {
        var schoolId = Guid.NewGuid();
        var studentId = Guid.NewGuid();
        var file = CreateFile();
        var repository = new Mock<ISchoolStudent>();
        repository.Setup(repo => repo.studentPhotoUpload(schoolId, studentId, file)).ReturnsAsync(Success());
        var controller = new SchoolStudentController(repository.Object);
        AttachLogin(controller, schoolId);

        AssertSuccess(await controller.StudentPhotoUpload(studentId, file));
        repository.Verify(repo => repo.studentPhotoUpload(schoolId, studentId, file), Times.Once);
    }

    [Fact]
    public async Task StudentActivationReq_Success_PassesSchoolAndRequest()
    {
        var schoolId = Guid.NewGuid();
        var request = new StudentActivationReqDTO();
        var repository = new Mock<ISchoolStudent>();
        repository.Setup(repo => repo.studentActivationReq(schoolId, request)).ReturnsAsync(Success());
        var controller = new SchoolStudentController(repository.Object);
        AttachLogin(controller, schoolId);

        AssertSuccess(await controller.StudentActivationReq(request));
        repository.Verify(repo => repo.studentActivationReq(schoolId, request), Times.Once);
    }

    [Fact]
    public async Task TeacherList_Success_UsesRepository()
    {
        var loginId = Guid.NewGuid();
        var repository = new Mock<ISchoolTeacher>();
        repository.Setup(repo => repo.teacherList(loginId)).ReturnsAsync(Success());
        var controller = new SchoolTeacherController(repository.Object);
        AttachLogin(controller, loginId);

        AssertSuccess(await controller.TeacherList(loginId));
        repository.Verify(repo => repo.teacherList(loginId), Times.Once);
    }

    [Fact]
    public async Task AddTeacher_Success_PassesSchoolIdAndRequest()
    {
        var loginId = Guid.NewGuid();
        var request = new AddTeacherDTO();
        var repository = new Mock<ISchoolTeacher>();
        repository.Setup(repo => repo.addTeacher(loginId, request)).ReturnsAsync(Success());
        var controller = new SchoolTeacherController(repository.Object);
        AttachLogin(controller, loginId);

        AssertSuccess(await controller.AddTeacher(request));
        repository.Verify(repo => repo.addTeacher(loginId, request), Times.Once);
    }

    [Fact]
    public async Task TeacherProfile_Success_PassesTeacherAndSchoolIds()
    {
        var teacherId = Guid.NewGuid();
        var schoolId = Guid.NewGuid();
        var repository = new Mock<ISchoolTeacher>();
        repository.Setup(repo => repo.teacherProfile(teacherId, schoolId)).ReturnsAsync(Success());
        var controller = new SchoolTeacherController(repository.Object);
        AttachLogin(controller, schoolId);

        AssertSuccess(await controller.TeacherProfile(teacherId));
        repository.Verify(repo => repo.teacherProfile(teacherId, schoolId), Times.Once);
    }

    [Fact]
    public async Task UpdateTeacher_Success_PassesSchoolIdAndRequest()
    {
        var schoolId = Guid.NewGuid();
        var request = new TeacherUpdateDTO();
        var repository = new Mock<ISchoolTeacher>();
        repository.Setup(repo => repo.updateTeacher(schoolId, request)).ReturnsAsync(Success());
        var controller = new SchoolTeacherController(repository.Object);
        AttachLogin(controller, schoolId);

        AssertSuccess(await controller.UpdateTeacher(request));
        repository.Verify(repo => repo.updateTeacher(schoolId, request), Times.Once);
    }

    [Fact]
    public async Task TeacherPhotoUpload_Success_PassesSchoolTeacherAndFile()
    {
        var schoolId = Guid.NewGuid();
        var teacherId = Guid.NewGuid();
        var file = CreateFile();
        var repository = new Mock<ISchoolTeacher>();
        repository.Setup(repo => repo.teacherPhotoUpload(schoolId, teacherId, file)).ReturnsAsync(Success());
        var controller = new SchoolTeacherController(repository.Object);
        AttachLogin(controller, schoolId);

        AssertSuccess(await controller.TeacherPhotoUpload(teacherId, file));
        repository.Verify(repo => repo.teacherPhotoUpload(schoolId, teacherId, file), Times.Once);
    }

    [Fact]
    public async Task AssignTeacherClass_Success_PassesSchoolAndRequest()
    {
        var schoolId = Guid.NewGuid();
        var request = new AssignTeacherClassDTO();
        var repository = new Mock<ISchoolTeacher>();
        repository.Setup(repo => repo.assignTeacherClass(schoolId, request)).ReturnsAsync(Success());
        var controller = new SchoolTeacherController(repository.Object);
        AttachLogin(controller, schoolId);

        AssertSuccess(await controller.AssignTeacherClass(request));
        repository.Verify(repo => repo.assignTeacherClass(schoolId, request), Times.Once);
    }

    [Fact]
    public async Task RemoveTeacherClass_Success_PassesSchoolAndRequest()
    {
        var schoolId = Guid.NewGuid();
        var request = new AssignTeacherClassDTO();
        var repository = new Mock<ISchoolTeacher>();
        repository.Setup(repo => repo.removeTeacherClass(schoolId, request)).ReturnsAsync(Success());
        var controller = new SchoolTeacherController(repository.Object);
        AttachLogin(controller, schoolId);

        AssertSuccess(await controller.RemoveTeacherClass(request));
        repository.Verify(repo => repo.removeTeacherClass(schoolId, request), Times.Once);
    }

    [Fact]
    public async Task TeacherListByClass_Success_PassesClassAndSchoolId()
    {
        var schoolId = Guid.NewGuid();
        var repository = new Mock<ISchoolTeacher>();
        repository.Setup(repo => repo.teacherListByClass(4, schoolId)).ReturnsAsync(Success());
        var controller = new SchoolTeacherController(repository.Object);
        AttachLogin(controller, schoolId);

        AssertSuccess(await controller.TeacherListByClass(4));
        repository.Verify(repo => repo.teacherListByClass(4, schoolId), Times.Once);
    }

    [Fact]
    public async Task TeacherActivationReq_Success_PassesSchoolAndTeacherIds()
    {
        var schoolId = Guid.NewGuid();
        var teacherId = Guid.NewGuid();
        var repository = new Mock<ISchoolTeacher>();
        repository.Setup(repo => repo.teacherActivationReq(schoolId, teacherId)).ReturnsAsync(Success());
        var controller = new SchoolTeacherController(repository.Object);
        AttachLogin(controller, schoolId);

        AssertSuccess(await controller.TeacherActivationReq(teacherId));
        repository.Verify(repo => repo.teacherActivationReq(schoolId, teacherId), Times.Once);
    }

    [Fact]
    public async Task AdminActivationLists_MismatchedLogin_DoesNotCallRepositories()
    {
        var adminId = Guid.NewGuid();
        var wrongId = Guid.NewGuid();
        var repository = new Mock<IAdmin>();
        var controller = new AdminController(repository.Object);
        AttachLogin(controller, adminId);

        Assert.Equal(HttpStatusCode.Unauthorized, AssertBadRequest(await controller.StudActReqList(wrongId)).statusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, AssertBadRequest(await controller.StudActReqAll(wrongId)).statusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, AssertBadRequest(await controller.TeachActReqList(wrongId)).statusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, AssertBadRequest(await controller.TeachActReqAll(wrongId)).statusCode);
        repository.Verify(repo => repo.studActReqList(), Times.Never);
        repository.Verify(repo => repo.studActReqAll(), Times.Never);
        repository.Verify(repo => repo.teachActReqList(), Times.Never);
        repository.Verify(repo => repo.teachActReqAll(), Times.Never);
    }

    [Fact]
    public async Task SchoolUpdateAndClassList_MismatchedLogin_DoesNotCallRepositories()
    {
        var schoolId = Guid.NewGuid();
        var wrongId = Guid.NewGuid();
        var repository = new Mock<ISchool>();
        var controller = new SchoolController(repository.Object);
        AttachLogin(controller, schoolId);

        var updateResponse = AssertBadRequest(await controller.UpdateSchool(new UpdateSchoolDTO { LOGIN_ID = wrongId }));
        var classResponse = AssertBadRequest(await controller.ClassList(wrongId));

        Assert.Equal(HttpStatusCode.Unauthorized, updateResponse.statusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, classResponse.statusCode);
        repository.Verify(repo => repo.updateSchool(It.IsAny<UpdateSchoolDTO>()), Times.Never);
        repository.Verify(repo => repo.classList(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task StudentAndTeacherLists_MismatchedLogin_DoesNotCallRepositories()
    {
        var schoolId = Guid.NewGuid();
        var wrongId = Guid.NewGuid();
        var studentRepository = new Mock<ISchoolStudent>();
        var studentController = new SchoolStudentController(studentRepository.Object);
        AttachLogin(studentController, schoolId);
        var studentResponse = AssertBadRequest(await studentController.StudentList(wrongId));

        var teacherRepository = new Mock<ISchoolTeacher>();
        var teacherController = new SchoolTeacherController(teacherRepository.Object);
        AttachLogin(teacherController, schoolId);
        var teacherResponse = AssertBadRequest(await teacherController.TeacherList(wrongId));

        Assert.Equal(HttpStatusCode.Unauthorized, studentResponse.statusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, teacherResponse.statusCode);
        studentRepository.Verify(repo => repo.studentList(It.IsAny<Guid>()), Times.Never);
        teacherRepository.Verify(repo => repo.teacherList(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task AdminProfProfile_RepositoryFailure_ReturnsBadRequestResponse()
    {
        var id = Guid.NewGuid();
        var repository = new Mock<IAdmin>();
        repository.Setup(repo => repo.adminProfProfile(id)).ReturnsAsync(new DataReturn
        {
            IsSuccess = false,
            Message = "Profile unavailable",
            Result = null
        });
        var controller = new AdminController(repository.Object);

        var response = AssertBadRequest(await controller.AdminProfProfile(id));

        Assert.False(response.IsSuccess);
        Assert.Equal("Profile unavailable", response.Messages);
        Assert.Equal("Profile unavailable", response.Result);
        Assert.Equal(HttpStatusCode.BadRequest, response.statusCode);
        repository.Verify(repo => repo.adminProfProfile(id), Times.Once);
    }
}
