using DataModel.DTO.Request.School;
using DataModel.DTO.Request.Student;
using DataModel.Model.User;

namespace Edutronix.Repositry.Interface.Teacher
{
    public interface ITeacherStudent
    {
        public Task<DataReturn> studentList(Guid id);
        public Task<DataReturn> studentListByClass(int classid, Guid LoginId);
        public Task<DataReturn> studentListByStatus(string status, Guid LoginId);
        public Task<DataReturn> addStudent(Guid LoginId, AddStudentDTO addStudentDTO);
        public Task<DataReturn> studentProfile(Guid LoginId, Guid schoolId);
        public Task<DataReturn> updateStudent(Guid schoolId, StudentUpdateDTO student);
        public Task<DataReturn> updateClass(Guid schoolId, UpdateClassDTO updateClassDTO);
        public Task<DataReturn> studentPhotoUpload(Guid teacherId, Guid studentLoginId, IFormFile file);
        public Task<DataReturn> studentActivationReq(Guid LoginId, StudentActivationReqDTO studentActivationReqDTO);

    }
}
