using DataModel.DTO;
using DataModel.DTO.Request.User;
using DataModel.Model.User;

namespace Edutronix.Repositry.Interface.User
{
    public interface IUser
    {
        public Task<LoginDTO> Userlogin(LoginReqestDTO loginRequestDTO, BrowserDTO browser);
        public Task<DataReturn> UserRegistration(RegisterationRequestDTO registerationRequestDTO, BrowserDTO browser);
        public Task<DataReturn> GetOTP(Guid id);
        public Task<DataReturn> UserActivate(Guid id);
        public Task<DataReturn> changePassword(ChangePasswordDTO changePasswordDTO);
        public Task<DataReturn> forgotPassword(string username);
        public Task<DataReturn> newPassword(Guid LOGIN_ID, string Password);
        public Task<DataReturn> sessionValidate(Guid id, string token);
        public Task<DataReturn> changeMobile(ChangeContactDTO changeContactDTO);
        public Task<DataReturn> changeEmail(ChangeContactDTO changeContactDTO);
        public Task<DataReturn> confirmChange(Guid LOGIN_ID, string contact, string type);
    }
}
