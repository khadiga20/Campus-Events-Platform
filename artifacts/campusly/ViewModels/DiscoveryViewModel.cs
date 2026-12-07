using Campusly.Models;

namespace Campusly.ViewModels;

public class DiscoveryViewModel
{
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public DateTime? Date { get; set; }
    public bool AvailableOnly { get; set; }
    public bool Upcoming { get; set; } = true;
    public string Sort { get; set; } = "date";
    public List<Category> Categories { get; set; } = [];
    public List<Event> Events { get; set; } = [];
    public int Students { get; set; }
    public int Organizers { get; set; }
    public int PublishedEvents { get; set; }
    public bool DatabaseReady { get; set; }
}
