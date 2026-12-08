using System.ComponentModel.DataAnnotations;
using Campusly.Models;
using Microsoft.AspNetCore.Http;

namespace Campusly.ViewModels;

public class ProfileViewModel
{
    [Required, StringLength(100, MinimumLength = 2)]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = "";

    public string Email { get; set; } = "";

    [Phone, StringLength(20)]
    [Display(Name = "Phone number")]
    public string? PhoneNumber { get; set; }

    [StringLength(100)]
    public string? University { get; set; }

    [StringLength(100)]
    public string? Faculty { get; set; }

    [StringLength(100)]
    public string? Department { get; set; }

    [StringLength(50)]
    [Display(Name = "Academic year")]
    public string? AcademicYear { get; set; }

    [StringLength(500)]
    public string? Bio { get; set; }

    public string? ProfileImagePath { get; set; }

    public IFormFile? ProfileImage { get; set; }

    public string Role { get; set; } = "";

    public string RequestedRole { get; set; } = Roles.Student;

    public OrganizerApprovalStatus ApprovalStatus { get; set; } = OrganizerApprovalStatus.NotRequired;

    public int RegisteredEvents { get; set; }

    public int AttendedEvents { get; set; }

    public int UpcomingEvents { get; set; }
}