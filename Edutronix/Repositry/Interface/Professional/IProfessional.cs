using DataModel.DTO.Request.Professional;
using DataModel.Model.User;

namespace Edutronix.Repositry.Interface.Professional
{
    public interface IProfessional
    {
        public Task<DataReturn> singleProfessional(Guid id);
        public Task<DataReturn> professionalProfile(Guid Id);
        public Task<DataReturn> updateProfessional(ProfessionalUpdateDTO professionalUpdateDTO);
        public Task<DataReturn> professionalPhotoUpload(Guid professionalLoginId, IFormFile file);
        public Task<DataReturn> professionalList(Guid id);
        public Task<DataReturn> profListByProfession(string profession);
    }
}
