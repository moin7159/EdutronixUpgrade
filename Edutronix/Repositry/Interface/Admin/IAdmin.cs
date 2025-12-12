using DataModel.DTO.Request.Admin;
using DataModel.DTO.Request.Professional;
using DataModel.Model.User;

namespace Edutronix.Repositry.Interface.Admin
{
    public interface IAdmin
    {
        public Task<DataReturn> adminProflList();
        public Task<DataReturn> adminProflListByProfession(string profession);
        public Task<DataReturn> adminProfProfile(Guid Id);
        public Task<DataReturn> adminUpdateProf(ProfessionalUpdateDTO professionalUpdateDTO);
        public Task<DataReturn> adminProfPhotoUpload(Guid professionalLoginId, IFormFile file);
        public Task<DataReturn> studActReqList();
        public Task<DataReturn> studActReqAll();
        public Task<DataReturn> teachActReqList();
        public Task<DataReturn> teachActReqAll();
        public Task<DataReturn> studentActivation(Guid adminId, StudActReqDTO studActReqDTO);
        public Task<DataReturn> teacherActivation(Guid adminId, StudActReqDTO studActReqDTO);
    }
}
