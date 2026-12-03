using System.ComponentModel.DataAnnotations;

namespace CampusEvents.Web.ViewModels.Authentication
{
    public class ForgotPasswordViewModel
    {
        [Required(ErrorMessage = "University email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email address")]
        public string UniversityEmail { get; set; } = string.Empty;
    }
}
