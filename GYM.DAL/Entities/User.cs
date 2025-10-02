using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace GYM.DAL.Entities
{
    public class User : IdentityUser
    {
        [MaxLength(150)]
        public string? Name { get; private set; }
        public DateTime CreatedOn { get; private set; } = DateTime.Now;
        public DateTime? ModifiedOn { get; private set; }
        public bool? IsDeleted { get; private set; } = false;
        public DateTime? DeletedOn { get; private set; }
        public string? ProfilePicture { get; private set; }

        public User() { }

        public void UpdateProfile(string? username, string? name, string? imagePath)
        {
            if (!string.IsNullOrEmpty(name))
                this.Name = name;

            if (!string.IsNullOrEmpty(username))
                this.UserName = username;

            this.ModifiedOn = DateTime.Now;

            if (!string.IsNullOrEmpty(imagePath))
                this.ProfilePicture = imagePath;
        }

        public void DeleteUser()
        {
            this.IsDeleted = true;
            this.DeletedOn = DateTime.Now;
        }
    }
}
