using System.ComponentModel.DataAnnotations;

namespace CampusEvents.Web.ViewModels.Authentication
{
    public class ResetPasswordViewModel
    {
        [Required(ErrorMessage = "University email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email address")]
        public string UniversityEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [StringLength(100, MinimumLength = 8,
            ErrorMessage = "Password must be at least 8 characters")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please confirm your password")]
        [DataType(DataType.Password)]
        [Compare(nameof(NewPassword),
            ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required]
        public string Token { get; set; } = string.Empty;
    }
}
