using GYM.DAL.Entities;

namespace GYM.DAL.Repository.Abstraction;

public interface ITopicRepo
{
    Task<Topic?> GetById(int id);
    Task<IEnumerable<Topic>> GetAll();
    Task<IEnumerable<Topic>> GetByCategory(Category category);
    Task<(string Message, bool Success)> Add(Topic topic);
}

