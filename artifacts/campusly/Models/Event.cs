using System.ComponentModel.DataAnnotations;

namespace Campusly.Models;

public class Event
{
    public int Id { get; set; }
    [MaxLength(160)] public string Title { get; set; } = "";
    [MaxLength(12000)] public string Description { get; set; } = "";
    [MaxLength(280)] public string ShortDescription { get; set; } = "";
    [MaxLength(500)] public string ImagePath { get; set; } = "/images/event-default.svg";
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    [MaxLength(200)] public string Venue { get; set; } = "";
    public int Capacity { get; set; }
    public EventStatus Status { get; set; } = EventStatus.Draft;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public string OrganizerId { get; set; } = "";
    public ApplicationUser Organizer { get; set; } = null!;
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    public List<EventRegistration> Registrations { get; set; } = [];
    public int RemainingSeats => Capacity - Registrations.Count(r => r.Status is RegistrationStatus.Registered or RegistrationStatus.Attended);
}
