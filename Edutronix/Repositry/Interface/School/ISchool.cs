using DataModel.Model.User;
using DataModel.Request.School;

namespace Edutronix.Repositry.Interface.School
{
    public interface ISchool
    {
        public Task<DataReturn> schoolProfile(Guid LoginId);
        public Task<DataReturn> updateSchool(UpdateSchoolDTO updateSchoolDTO);
        public Task<DataReturn> classList(Guid id);
    }
}
