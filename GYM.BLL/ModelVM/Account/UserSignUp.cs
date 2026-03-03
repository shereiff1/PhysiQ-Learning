using Microsoft.AspNetCore.Authentication;
using System.ComponentModel.DataAnnotations;


namespace GYM.BLL.ModelVM.Account
{
    public class UserSignUp
    {
        [Required]
        public string Email { get; set; }

        [Required]
        public string Username { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; }

        [Required(ErrorMessage = "Please select a role.")]
        public string Role { get; set; }

        public IList<AuthenticationScheme>? ExternalLogins { get; set; }


    }
}
