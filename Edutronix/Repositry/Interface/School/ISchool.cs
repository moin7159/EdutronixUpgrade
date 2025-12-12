using DataModel.DTO.Request.School;
using DataModel.Model.User;

namespace Edutronix.Repositry.Interface.School
{
    public interface ISchool
    {
        public Task<DataReturn> schoolProfile(Guid LoginId);
        public Task<DataReturn> updateSchool(UpdateSchoolDTO updateSchoolDTO);
        public Task<DataReturn> classList(Guid id);
    }
}
