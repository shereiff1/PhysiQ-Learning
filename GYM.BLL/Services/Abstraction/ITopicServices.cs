using GYM.BLL.ModelVM.Topic;
using GYM.DAL.Entities;

namespace GYM.BLL.Services.Abstraction;

public interface ITopicServices
{
    Task<IEnumerable<TopicVM>> GetAll();
    Task<IEnumerable<TopicVM>> GetByCategory(Category category);
    Task<(bool Success, string Message)> Create(CreateTopicVM model);
}

