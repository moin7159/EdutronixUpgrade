using DataModel.DTO.Request.Student;
using DataModel.Model.User;

namespace Edutronix.Repositry.Interface.Student
{
    public interface IStudent
    {
        public Task<DataReturn> singleStudent(Guid id);
        public Task<DataReturn> updateClass(string loginid, int classid);
        public Task<DataReturn> updateStudent(StudentUpdateDTO student);
        public Task<DataReturn> studentProfile(Guid id);
        public Task<DataReturn> photoUpload(Guid id, IFormFile file);
        public Task<DataReturn> demoRequest(Guid id);
        public Task<DataReturn> classByStudent(Guid loginid);
    }
}
