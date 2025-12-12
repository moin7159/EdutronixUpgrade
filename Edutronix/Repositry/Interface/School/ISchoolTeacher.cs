using DataModel.DTO.Request.School;
using DataModel.DTO.Request.Teacher;
using DataModel.Model.User;

namespace Edutronix.Repositry.Interface.School
{
    public interface ISchoolTeacher
    {
        public Task<DataReturn> teacherList(Guid id);
        public Task<DataReturn> addTeacher(Guid LoginId, AddTeacherDTO addTeacherDTO);
        public Task<DataReturn> teacherProfile(Guid teachId, Guid schoolId);
        public Task<DataReturn> updateTeacher(Guid schoolId, TeacherUpdateDTO teacherUpdateDTO);
        public Task<DataReturn> teacherPhotoUpload(Guid schoolId, Guid teacherLoginId, IFormFile file);
        public Task<DataReturn> assignTeacherClass(Guid schoolId, AssignTeacherClassDTO assignTeacherClassDTO);
        public Task<DataReturn> removeTeacherClass(Guid schoolId, AssignTeacherClassDTO assignTeacherClassDTO);
        public Task<DataReturn> teacherListByClass(int classid, Guid LoginId);
        public Task<DataReturn> teacherActivationReq(Guid LoginId, Guid teacherId);
    }
}
