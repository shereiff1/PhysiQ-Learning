using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYM.BLL.ModelVM.Roles
{
    public class RoleVM
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string CreatedBy { get; set; }

        public DateTime? CreatedOn { get; set; }
    }
}
