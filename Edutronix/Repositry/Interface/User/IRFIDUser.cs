using DataModel.DTO.Request.RFID;
using DataModel.DTO.Request.User;
using DataModel.Model.User;

namespace Edutronix.Repositry.Interface.User
{
    public interface IRFIDUser
    {
        public Task<DataReturn> rfidSend(SendRFIDReqDTO sendRFIDReqDTO);
        public Task<DataReturn> addRFID(Guid LoginId, AddRFIDReqDTO addRFIDReqDTO);
        public Task<DataReturn> rfidLogin(RFIDLoginReqDTO rFIDLoginReqDTO);
        public Task<DataReturn> assignRFID(AssignRFIDReqDTO assignRFIDReqDTO);



    }
}
