using Campusly.Models;

namespace Campusly.ViewModels;

public class EventDetailsViewModel
{
    public Event Event { get; set; } = null!;
    public EventRegistration? Registration { get; set; }
    public string? ReturnUrl { get; set; }
    public int Remaining => Event.RemainingSeats;
}
