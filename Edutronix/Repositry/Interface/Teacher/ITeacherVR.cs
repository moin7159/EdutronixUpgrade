using DataModel.DTO.Request.VR;
using DataModel.Model.User;

namespace Edutronix.Repositry.Interface.Teacher
{
    public interface ITeacherVR
    {
        public Task<bool> vrMode(Guid id);
        public Task<DataReturn> vrList(Guid id);
        public Task<DataReturn> createGroup(Guid id);
        public Task<DataReturn> listGroup(Guid id);
        public Task<DataReturn> vrAssign(VrAssignReqDTO vrAssignReqDTO);

    }
}
