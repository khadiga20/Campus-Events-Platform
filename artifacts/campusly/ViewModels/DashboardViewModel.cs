using Campusly.Models;

namespace Campusly.ViewModels;

public class DashboardViewModel
{
    public string Role { get; set; } = "";
    public string Name { get; set; } = "";
    public Dictionary<string, int> Statistics { get; set; } = [];
    public List<Event> Events { get; set; } = [];
    public List<EventRegistration> Registrations { get; set; } = [];
}
