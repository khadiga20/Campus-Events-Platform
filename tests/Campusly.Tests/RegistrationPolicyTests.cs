using System.ComponentModel.DataAnnotations;
using Campusly.Models;
using Campusly.ViewModels;
using Microsoft.AspNetCore.Http;
using Xunit;

namespace Campusly.Tests;

public class RegistrationPolicyTests
{
    private static RegisterViewModel ValidRegistration(string accountType) => new()
    {
        FullName = "Sara Ahmed",
        Email = "sara@university.edu.eg",
        AccountType = accountType,
        Password = "Password@123",
        ConfirmPassword = "Password@123"
    };

    [Theory]
    [InlineData(Roles.Student)]
    [InlineData(Roles.Organizer)]
    public void AllowsStudentAndOrganizerRegistrationOptions(string accountType)
    {
        var model = ValidRegistration(accountType);
        var results = new List<ValidationResult>();
        var valid = Validator.TryValidateObject(model, new ValidationContext(model), results, true);
        Assert.True(valid);
        Assert.Empty(results);
    }

    [Theory]
    [InlineData(Roles.Administrator)]
    [InlineData("SuperAdmin")]
    [InlineData("")]
    public void RejectsUnauthorizedAccountTypeDuringRegistration(string accountType)
    {
        var model = ValidRegistration(accountType);
        var results = new List<ValidationResult>();
        var valid = Validator.TryValidateObject(model, new ValidationContext(model), results, true);
        Assert.False(valid);
    }

    [Fact]
    public void EventFormAllowsCustomUploadWithoutLibrarySelection()
    {
        var stream = new MemoryStream([0x89, 0x50, 0x4E, 0x47]);
        var file = new FormFile(stream, 0, stream.Length, "UploadImage", "poster.png");
        var model = new EventFormViewModel
        {
            Title = "Campus Hackathon",
            ShortDescription = "Build solutions in 24 hours.",
            Description = "Join student teams to prototype solutions for campus challenges.",
            CategoryId = 1,
            Venue = "Innovation Hub",
            Capacity = 50,
            StartDate = DateTime.UtcNow.AddDays(5),
            EndDate = DateTime.UtcNow.AddDays(5).AddHours(4),
            ImagePath = "",
            UploadImage = file
        };
        var results = new List<ValidationResult>();
        var valid = Validator.TryValidateObject(model, new ValidationContext(model), results, true);
        Assert.True(valid);
    }
}
