
using GYM.DAL.Database;
using GYM.DAL.Entities;
using GYM.DAL.Repository.Abstraction;
using Microsoft.EntityFrameworkCore;

namespace GYM.DAL.Repository.Implementation
{
        public class UserRepo : IUserRepo
        {
            private readonly GYMDbContext db;


            public UserRepo(GYMDbContext db)
            {
                this.db = db;
            }
            public async Task<bool> AddUser(User user)
            {
                try
                {
                    await db.Users.AddAsync(user);
                    await db.SaveChangesAsync();
                    return true;
                }
                catch (Exception)
                {
                    return false;
                }
            }
            public async Task<List<User>?> GetAll()
            {
                try
                {
                    var users = await db.Users.Where(a => a.IsDeleted == false).ToListAsync();
                    return users;
                }
                catch (Exception)
                {
                    return null;
                }
            }

            public async Task<User?> GetUserById(string userId)
            {
                try
                {
                    return await db.Users
                        .FirstOrDefaultAsync(u => u.Id == userId && u.IsDeleted != true);
                }
                catch (Exception)
                {
                    return null;
                }
            }
            public async Task<bool> Update(User user)
            {
                try
                {
                    db.Users.Update(user);
                    await db.SaveChangesAsync();
                    return true;
                }
                catch (Exception)
                {
                    return false;
                }
            }

            public async Task<bool> Delete(User user)
            {
                try
                {
                    user.DeleteUser();
                    db.Users.Update(user);
                    await db.SaveChangesAsync();
                    return true;
                }
                catch (Exception)
                {
                    return false;
                }
            }
          
           
            public async Task<bool> IsUserInRole(User user, string rolename)
            {
                try
                {
                    var inRole = await db.UserRoles
                     .AnyAsync(ur => ur.UserId == user.Id &&
                      ur.RoleId == db.Roles
                          .Where(r => r.Name == rolename)
                          .Select(r => r.Id)
                          .FirstOrDefault());
                    return inRole;
                }
                catch (Exception)
                {
                    throw;
                }


            }
            
        }
    
}
