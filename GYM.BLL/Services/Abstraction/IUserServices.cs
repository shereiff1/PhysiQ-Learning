using GYM.BLL.ModelVM.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYM.BLL.Services.Abstraction
{
    public interface IUserServices
    {
        public Task<(List<UserPublicInfo>?, string)> GetAllUsers();
        public Task<(bool, string?)> UpdateUserProfile(UpdateUserProfile user);
        public Task<(List<UserProfile>?, string)> GetAllUsersProfiles();

        public Task<(UserProfile?, string?)> GetProfile(string id);

        public Task<(UserPublicInfo?, string?)> GetPublicInfo(string id);
        public Task<(UpdateUserProfile?, string?)> GetUserInfo(string id);

        public Task<(List<UserPublicInfo>?, string)> GetAllAdmins();

        public Task<(bool, string?)> DeleteUser(string userId);

        public Task<(UserPublicInfo, string?)> GetUserById(string id);
    }
}
