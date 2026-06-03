using DataModel.Model.User;

namespace Edutronix.Repositry.Interface.Datalist
{
    public interface IDatalist
    {
        public Task<DataReturn> stateList();
        public Task<DataReturn> countryList();
        public Task<DataReturn> castList();
        public Task<DataReturn> genderList();
        public Task<DataReturn> governmentIDList();
        public Task<DataReturn> bloodGroupIDList();
        public Task<DataReturn> occupationsList();
        public Task<DataReturn> qualificationList();
        public Task<DataReturn> professionList();
        public Task<DataReturn> religionList();
        public Task<DataReturn> contentTypeList();
        public Task<DataReturn> statusList(int level);
        public Task<DataReturn> designationList(int level);
    }
}
