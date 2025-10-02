using GYM.BLL.ModelVM.Roles;
using IdentityResult = Microsoft.AspNetCore.Identity.IdentityResult;
using IdentityRole = Microsoft.AspNetCore.Identity.IdentityRole;

namespace GYM.BLL.Services.Abstraction
{
    public interface IRoleServices
    {
        Task<IdentityResult> CreateRoleAsync(CreateRoleVM model);
        public Task<List<RoleVM>?> GetAllRoles();
        Task<List<UserRoleVM>?> GetUsersInRoleAsync(string roleId);
        Task<Microsoft.AspNetCore.Identity.IdentityResult> UpdateUsersInRoleAsync(List<UserRoleVM> model, string roleId);
        Task<IdentityRole> GetRoleByIdAsync(string roleId);
        Task<bool> RoleExistsAsync(string roleId);
    }
}
