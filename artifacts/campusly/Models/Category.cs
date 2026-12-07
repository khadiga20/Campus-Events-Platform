using System.ComponentModel.DataAnnotations;

namespace Campusly.Models;

public class Category
{
    public int Id { get; set; }
    [Required, StringLength(60)] public string Name { get; set; } = "";
    [StringLength(250)] public string Description { get; set; } = "";
    public bool IsActive { get; set; } = true;
    public List<Event> Events { get; set; } = [];
}
