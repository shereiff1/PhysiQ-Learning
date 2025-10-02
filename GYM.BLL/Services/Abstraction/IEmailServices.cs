using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYM.BLL.Services.Abstraction
{
    public interface IEmailServices
    {
        Task SendEmailAsync(string to, string subject, string htmlMessage);
    }
}
