using DataModel.DTO.Request.VR;
using DataModel.Model.User;

namespace Edutronix.Repositry.Interface.Teacher
{
    public interface ITeacherVR
    {
        public Task<bool> vrMode(Guid id);
        public Task<DataReturn> vrList(Guid id);
        public Task<DataReturn> groupHistory(Guid id);
        public Task<DataReturn> historyByGroup(int groupId, Guid teacherId);
        public Task<DataReturn> historyByStudent(Guid studentId, Guid teacherId);
        public Task<DataReturn> createGroup(VRCreateGrpReqDTO dto);
        public Task<DataReturn> listGroup(Guid id);
        public Task<DataReturn> vrAssign(VrAssignReqDTO vrAssignReqDTO);
        public Task<DataReturn> contAssign(ContAssignReqDTO contAssignReqDTO);
        public Task<DataReturn> startSession(int groupId, Guid teacherId);
        public Task<DataReturn> endSession(int groupId, Guid teacherId);
        public Task<DataReturn> removeGroup(int groupId, Guid teacherId);

    }
}
