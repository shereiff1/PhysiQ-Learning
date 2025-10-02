using AutoMapper;
using GYM.BLL.Helpers.UploadFile;
using GYM.BLL.ModelVM.User;
using GYM.BLL.Services.Abstraction;
using GYM.DAL.Entities;
using Microsoft.AspNetCore.Identity;
using GYM.DAL.Repository.Abstraction;

namespace GYM.BLL.Services.Implementation
{
    public class UserServices : IUserServices
    {
        private readonly IUserRepo userrepo;
        private readonly UserManager<User> userManager;
        private readonly IMapper mapper;

        public UserServices(IUserRepo repo, IMapper mapper, UserManager<User> userManager)
        {
            this.userrepo = repo;
            this.mapper = mapper;
            this.userManager = userManager;
        }


        public async Task<(bool, string?)> UpdateUserProfile(UpdateUserProfile user)
        {
            try
            {
                if (user == null)
                    return (false, "Ivalid Update, please try again");
                user.ProfilePicture = Upload.UploadFile("Images", user.ImageFile);
                var User = await userrepo.GetUserById(user.Id);
                User.UpdateProfile(user.UserName, user.Name, user.ProfilePicture);
                return (await userrepo.Update(User), null);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<(List<UserProfile>?, string)> GetAllUsersProfiles()
        {
            try
            {
                var users = await userrepo.GetAll();
                if (users == null)
                    return (null, "There are no users yet");
                var map = mapper.Map<List<UserProfile>>(users);
                return (map, null);
            }
            catch (Exception ex)
            {
                return (null, ex.Message);
            }
        }

        public async Task<(List<UserPublicInfo>?, string)> GetAllUsers()
        {
            try
            {
                var users = await userrepo.GetAll();
                if (users == null)
                    return (null, "There are no users yet");
                var map = mapper.Map<List<UserPublicInfo>>(users);
                return (map, null);
            }
            catch (Exception ex)
            {
                return (null, ex.Message);
            }
        }
        public async Task<(UserPublicInfo?, string?)> GetPublicInfo(string id)
        {
            try
            {
                var user = await userrepo.GetUserById(id);
                if (user == null)
                    return (null, "Error, User not found");
                var map = mapper.Map<UserPublicInfo>(user);
                return (map, null);
            }
            catch (Exception ex)
            {
                return (null, ex.Message);
            }
        }
        public async Task<(UserProfile?, string?)> GetProfile(string id)
        {
            try
            {
                var user = await userrepo.GetUserById(id);
                if (user == null)
                    return (null, "Error, User not found");
                var map = mapper.Map<UserProfile>(user);
                return (map, null);
            }
            catch (Exception ex)
            {
                return (null, ex.Message);
            }
        }
        public async Task<(UpdateUserProfile?, string?)> GetUserInfo(string id)
        {
            try
            {
                var user = await userrepo.GetUserById(id);
                if (user == null)
                    return (null, "Error, User not found");
                var map = mapper.Map<UpdateUserProfile>(user);
                return (map, null);
            }
            catch (Exception ex)
            {
                return (null, ex.Message);
            }
        }



        public async Task<(List<UserPublicInfo>?, string)> GetAllAdmins()
        {
            try
            {
                var users = await userManager.GetUsersInRoleAsync("Admin");
                if (users == null)
                    return (null, "There are no admins yet");
                var map = mapper.Map<List<UserPublicInfo>>(users);
                return (map, null);
            }
            catch (Exception ex)
            {
                return (null, ex.Message);
            }
        }

        public async Task<(bool, string?)> DeleteUser(string userId)
        {
            try
            {
                var user = await userrepo.GetUserById(userId);

                if (user == null)
                    return (false, "Error,User Doesn't Exist");

                await userrepo.Delete(user);
                return (true, null);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<(UserPublicInfo, string?)> GetUserById(string id)
        {
            try
            {
                var user = await userrepo.GetUserById(id);
                if (user == null)
                    return (null, "Error, User not found");
                var map = mapper.Map<UserPublicInfo>(user);
                return (map, null);
            }
            catch (Exception ex)
            {
                return (null, ex.Message);
            }

        }
    }
}
