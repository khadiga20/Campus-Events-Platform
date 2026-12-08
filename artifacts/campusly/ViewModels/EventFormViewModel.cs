
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Campusly.Models;

namespace Campusly.ViewModels;

public class EventFormViewModel : IValidatableObject
{
    public int Id { get; set; }

    public int ActiveRegistrations { get; set; }

    [Required, StringLength(160, MinimumLength = 5)]
    public string Title { get; set; } = "";

    [Required, StringLength(280)]
    public string ShortDescription { get; set; } = "";

    [Required, StringLength(12000, MinimumLength = 20)]
    public string Description { get; set; } = "";

    [Required, Range(1, int.MaxValue)]
    public int CategoryId { get; set; }

    [Required, StringLength(200)]
    public string Venue { get; set; } = "";

    [Range(1, 100000)]
    public int Capacity { get; set; } = 50;

    [DataType(DataType.DateTime)]
    public DateTime StartDate { get; set; } =
        DateTime.UtcNow.Date.AddDays(7).AddHours(10);

    [DataType(DataType.DateTime)]
    public DateTime EndDate { get; set; } =
        DateTime.UtcNow.Date.AddDays(7).AddHours(12);

    [StringLength(500)]
    public string ImagePath { get; set; } = "/images/event-default.svg";

    // Optional image uploaded from the user's device
    public IFormFile? UploadImage { get; set; }

    public bool RemoveImage { get; set; }

    public List<Category> Categories { get; set; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (EndDate <= StartDate)
        {
            yield return new ValidationResult(
                "End time must be after start time.",
                [nameof(EndDate)]);
        }

        if (StartDate <= DateTime.UtcNow)
        {
            yield return new ValidationResult(
                "Choose a future start time. All times are UTC.",
                [nameof(StartDate)]);
        }

        // Validate the library image only when no new image is uploaded
        if (UploadImage is null && !ImagePolicy.IsAllowed(ImagePath))
        {
            yield return new ValidationResult(
                "Choose one of the local event images.",
                [nameof(ImagePath)]);
        }
    }
}
