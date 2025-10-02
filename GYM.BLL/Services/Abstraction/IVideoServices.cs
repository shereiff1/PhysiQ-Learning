using GYM.BLL.ModelVM.Video;

namespace GYM.BLL.Services.Abstraction;

public interface IVideoServices
{
    Task<IEnumerable<DisplayVideo>> GetAllVideos();
    Task<(bool Success, string Message)> AddVideo(UploadVideo video);
    Task<IEnumerable<DisplayVideo>> GetByTopic(int topicId);
}