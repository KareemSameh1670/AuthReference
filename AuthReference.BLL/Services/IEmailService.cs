using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthReference.BLL.Services
{
    public interface IEmailService
    {
        Task SendPasswordResetEmailAsync(string toEmail, string token);
    }
}
