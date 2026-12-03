using CampusEvents.Web.Models;
using CampusEvents.Web.Services.Interfaces;
using CampusEvents.Web.ViewModels.Authentication;
using Microsoft.AspNetCore.Identity;

namespace CampusEvents.Web.Services.Implementations
{
    public class AccountService : IAccountService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountService(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<IdentityResult> RegisterAsync(RegisterViewModel model)
        {
            var user = new ApplicationUser
            {
                FullName = model.FullName,
                UserName = model.UniversityEmail,
                Email = model.UniversityEmail
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
                return result;

            var roleResult = await _userManager.AddToRoleAsync(user, "Student");

            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);
                return roleResult;
            }

            await _signInManager.SignInAsync(user, isPersistent: false);

            return IdentityResult.Success;
        }

        public async Task<SignInResult> LoginAsync(LoginViewModel model)
        {
            return await _signInManager.PasswordSignInAsync(
                model.UniversityEmail,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: false);
        }

        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
        }

        public async Task<string?> GeneratePasswordResetTokenAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);

            if (user == null)
                return null;

            return await _userManager.GeneratePasswordResetTokenAsync(user);
        }

        public async Task<IdentityResult> ResetPasswordAsync(
            ResetPasswordViewModel model)
        {
            var user = await _userManager.FindByEmailAsync(
                model.UniversityEmail);

            if (user == null)
                return IdentityResult.Failed(
                    new IdentityError
                    {
                        Description = "Invalid password reset request."
                    });

            return await _userManager.ResetPasswordAsync(
                user,
                model.Token,
                model.NewPassword);
        }
    }
}