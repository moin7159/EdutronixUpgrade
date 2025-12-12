using DataModel.DTO.Request.Teacher;
using DataModel.Model.User;

namespace Edutronix.Repositry.Interface.Teacher
{
    public interface ITeacher
    {
        public Task<DataReturn> singleTeacher(Guid id);
        public Task<DataReturn> teacherProfile(Guid Id);
        public Task<DataReturn> updateTeacher(TeacherUpdateDTO teacherUpdateDTO);
        public Task<DataReturn> teacherPhotoUpload(Guid teacherLoginId, IFormFile file);
        public Task<DataReturn> classByTeacher(Guid id);
    }
}
