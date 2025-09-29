using DataModel.Model.User;
using DataModel.Request.VR;

namespace Edutronix.Repositry.Interface.Vr
{
    public interface IVr
    {
        public Task<DataReturn> Vrlogin(VRLoginReqDTO vRLoginReqDTO);
    }
}
