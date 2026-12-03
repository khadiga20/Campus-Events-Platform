using CampusEvents.Web.ViewModels.Authentication;
using Microsoft.AspNetCore.Identity;

namespace CampusEvents.Web.Services.Interfaces
{
    public interface IAccountService
    {
        Task<IdentityResult> RegisterAsync(RegisterViewModel model);

        Task<SignInResult> LoginAsync(LoginViewModel model);

        Task LogoutAsync();

        Task<string?> GeneratePasswordResetTokenAsync(string email);

        Task<IdentityResult> ResetPasswordAsync(ResetPasswordViewModel model);
    }
}