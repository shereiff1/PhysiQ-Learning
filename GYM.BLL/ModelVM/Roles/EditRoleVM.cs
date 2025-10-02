using GYM.BLL.ModelVM.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYM.BLL.ModelVM.Roles
{
    public class EditRoleVM
    {
        public EditRoleVM()
        {
            Users = new List<UserPublicInfo>();
        }

        public string Id { get; set; }

        public List<UserPublicInfo> Users { get; set; }
    }
}
