using AuthReference.BLL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthReference.BLL.Services
{
    public interface IAuthService
    {
        Task RegisterAsync(string email, string password,string FirstName,string LastName);
        Task<AuthResponseDto> LoginAsync(string email, string password);
        Task<AuthResponseDto> RefreshTokenAsync(string refreshToken);
        Task<UserProfileDto?> GetUserProfileAsync(int userId);
        Task <bool> ForgetPasswordAsync(string email);
       
        Task<bool> ResetPasswordAsync(string token, string newPassword);
    }
}
