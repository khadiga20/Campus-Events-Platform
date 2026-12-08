using Campusly.Models;

namespace Campusly.ViewModels;

public class UserRowViewModel
{
    public string Id { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public bool IsActive { get; set; }
    public string Role { get; set; } = "";
    public string RequestedRole { get; set; } = Roles.Student;
    public OrganizerApprovalStatus ApprovalStatus { get; set; } = OrganizerApprovalStatus.NotRequired;
}
