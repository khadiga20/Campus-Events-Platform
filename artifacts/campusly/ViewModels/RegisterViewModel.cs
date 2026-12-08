
using System.ComponentModel.DataAnnotations;
using Campusly.Models;

namespace Campusly.ViewModels;

public class RegisterViewModel : IValidatableObject
{
    [Required(ErrorMessage = "Please enter your full name.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters.")]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Please enter your email address.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Please choose an account type.")]
    [Display(Name = "Account type")]
    public string AccountType { get; set; } = Roles.Student;

    [Required(ErrorMessage = "Please enter a password.")]
    [MinLength(10, ErrorMessage = "Password must be at least 10 characters.")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z0-9]).{10,}$",
        ErrorMessage = "Password must include uppercase, lowercase, a number, and a symbol.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [Required(ErrorMessage = "Please confirm your password.")]
    [Compare(nameof(Password), ErrorMessage = "Passwords do not match.")]
    [DataType(DataType.Password)]
    [Display(Name = "Confirm password")]
    public string ConfirmPassword { get; set; } = "";

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (AccountType is not (Roles.Student or Roles.Organizer))
        {
            yield return new ValidationResult(
                "Please choose either Student or Organizer.",
                [nameof(AccountType)]);
        }
    }
}
