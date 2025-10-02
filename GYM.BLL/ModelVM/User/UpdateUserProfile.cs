using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYM.BLL.ModelVM.User
{
    public class UpdateUserProfile
    {
        public string Id { get; set; }
        public string? Name { get; set; }
        public string? UserName { get; set; }
        public string? Password { get; set; }
        public IFormFile? ImageFile { get; set; }

        public string? ProfilePicture { get; set; }
    }
}
