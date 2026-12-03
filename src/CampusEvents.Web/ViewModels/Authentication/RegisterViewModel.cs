using System.ComponentModel.DataAnnotations;

namespace CampusEvents.Web.ViewModels.Authentication
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Full name is required")]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please choose your account type")]
        [RegularExpression("Student|Organizer",
    ErrorMessage = "Invalid account type")]
        public string AccountType { get; set; } = "Student";

        [Required(ErrorMessage = "University email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email address")]
        public string UniversityEmail { get; set; } = string.Empty;

       
    

        [Required(ErrorMessage = "Password is required")]
        [StringLength(100, MinimumLength = 8,
            ErrorMessage = "Password must be at least 8 characters")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please confirm your password")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password),
            ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; } = string.Empty;
        public bool AgreeToTerms { get; set; }


    }
}
