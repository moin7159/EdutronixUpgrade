using DataModel.DTO.Request.VR;
using DataModel.Model.User;

namespace Edutronix.Repositry.Interface.Vr
{
    public interface IVr
    {
        public Task<DataReturn> Vrlogin(VRLoginReqDTO vRLoginReqDTO);
        public Task<DataReturn> addUID(VRAddUIDReqDTO vRAddUIDReqDTO);
    }
}
