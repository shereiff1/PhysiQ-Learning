
using GYM.DAL.Entities;

namespace GYM.DAL.Repository.Abstraction
{
    public interface IUserRepo
    {
        Task<bool> AddUser(User user);
        Task<List<User>?> GetAll();
        Task<bool> Update(User user);
        Task<bool> Delete(User user);
        Task<User?> GetUserById(string id);

        public Task<bool> IsUserInRole(User user, string rolename);
    }
}
