using GYM.DAL.Entities;

namespace GYM.DAL.Repository.Abstraction;

public interface IVideoRepo
{
    Task<IEnumerable<Video>> GetAll();
    Task<(string Message, bool Success)> Add(Video video);
    Task<IEnumerable<Video>> GetByTopicId(int topicId);
}