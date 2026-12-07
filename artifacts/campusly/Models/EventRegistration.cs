namespace Campusly.Models;

public class EventRegistration
{
    public int Id { get; set; }
    public string StudentId { get; set; } = "";
    public ApplicationUser Student { get; set; } = null!;
    public int EventId { get; set; }
    public Event Event { get; set; } = null!;
    public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;
    public RegistrationStatus Status { get; set; } = RegistrationStatus.Registered;
}
