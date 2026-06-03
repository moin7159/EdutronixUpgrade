using DataModel.DTO.Request.Content;
using DataModel.Model.User;

namespace Edutronix.Repositry.Interface.Content
{
    public interface IVideo
    {
        public Task<DataReturn> allVideos();
        public Task<DataReturn> videoByCls(int id);
        public Task<DataReturn> videoByStudent(Guid id);
        public Task<DataReturn> addVideo(VideoMasterDTO dto);
        public Task<DataReturn> updtVideo(int id, VideoMasterDTO dto);
        public Task<DataReturn> deleteVideo(int id);
    }
}
