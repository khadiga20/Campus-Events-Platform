
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Campusly.Models;

public class ApplicationUser : IdentityUser
{
    [Required, MaxLength(100)]
    public string FullName { get; set; } = "";

  
    public string? ProfileImagePath { get; set; }

    [MaxLength(100)]
    public string? University { get; set; }

    [MaxLength(100)]
    public string? Faculty { get; set; }

    [MaxLength(100)]
    public string? Department { get; set; }

    [MaxLength(50)]
    public string? AcademicYear { get; set; }

    public string? Bio { get; set; }

    public bool IsActive { get; set; } = true;

    [Required, MaxLength(30)]
    public string RequestedRole { get; set; } = Roles.Student;

    public OrganizerApprovalStatus ApprovalStatus { get; set; } = OrganizerApprovalStatus.NotRequired;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
