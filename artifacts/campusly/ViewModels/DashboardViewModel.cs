using Campusly.Models;

namespace Campusly.ViewModels;

public class DashboardViewModel
{
    public string Role { get; set; } = "";
    public string Name { get; set; } = "";
    public string RequestedRole { get; set; } = Roles.Student;
    public OrganizerApprovalStatus ApprovalStatus { get; set; } = OrganizerApprovalStatus.NotRequired;
    public Dictionary<string, int> Statistics { get; set; } = [];
    public List<Event> Events { get; set; } = [];
    public List<EventRegistration> Registrations { get; set; } = [];
    public List<OrganizerRequestViewModel> OrganizerRequests { get; set; } = [];
}

public class OrganizerRequestViewModel
{
    public string Id { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string RequestedRole { get; set; } = Roles.Organizer;
    public DateTime RegisteredAt { get; set; }
    public OrganizerApprovalStatus ApprovalStatus { get; set; }
}
