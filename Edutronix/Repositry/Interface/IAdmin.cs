using DataModel.Model.User;
using DataModel.Request.Professional;

namespace Edutronix.Repositry.Interface
{
    public interface IAdmin
    {
        public Task<DataReturn> adminProflList();
        public Task<DataReturn> adminProflListByProfession(string profession);
        public Task<DataReturn> adminProfProfile(Guid Id);
        public Task<DataReturn> adminUpdateProf(ProfessionalUpdateDTO professionalUpdateDTO);
        public Task<DataReturn> adminProfPhotoUpload(Guid professionalLoginId, IFormFile file);
    }
}
