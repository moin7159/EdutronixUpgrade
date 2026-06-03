using DataModel.DTO.Request.Content;
using DataModel.Model.User;

namespace Edutronix.Repositry.Interface.Content
{
    public interface IVRContent
    {
        public Task<DataReturn> allContent();
        public Task<DataReturn> contentByCls(int id);
        public Task<DataReturn> contentByStudent(Guid id);
        public Task<DataReturn> addContent(VRContentDTO dto);
        public Task<DataReturn> updtContent(int id, VRContentDTO dto);
        public Task<DataReturn> deleteContent(int id);
    }
}
