using DataModel.DTO.Request.Content;
using DataModel.Model.User;

namespace Edutronix.Repositry.Interface.Content
{
    public interface ISubject
    {
        public Task<DataReturn> allSubjects();
        public Task<DataReturn> subjectByCls(int id);
        public Task<DataReturn> subjectByStudent(Guid id);
        public Task<DataReturn> addSubject(SubjectMasterDTO dto);
        public Task<DataReturn> updtSubject(int id, SubjectMasterDTO dto);
        public Task<DataReturn> deleteSubject(int id);
    }
}
