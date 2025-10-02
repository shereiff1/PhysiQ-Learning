using System.ComponentModel.DataAnnotations;

namespace GYM.BLL.ModelVM.Roles
{
    public  class CreateRoleVM
    {
        [Required]
        [Display(Name = "Role Name")]
        public string RoleName { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? CreatedOn { get; set; } = DateTime.Now;
    }
}
