using System.ComponentModel.DataAnnotations;

namespace CampusEvents.Web.ViewModels.Authentication
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "University email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email address")]
        public string UniversityEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; }
    }
}
