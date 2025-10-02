using System.ComponentModel.DataAnnotations;

namespace GYM.BLL.ModelVM.Account
{
    public class ForgetPassword
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}
