using Campusly.Models;
using Campusly.Services.Interfaces;

namespace Campusly.Services.Implementations;

public class RegistrationService(IRegistrationStore store) : IRegistrationService
{
    public Task<OperationResult> RegisterAsync(int eventId, string studentId) => store.WithEventLockAsync(eventId, item =>
    {
        if (item is null) return Result(false, "Event not found.");
        if (item.Status != EventStatus.Published) return Result(false, "Registration is only available for published events.");
        if (item.StartDate <= DateTime.UtcNow) return Result(false, "Registration has closed because this event has started.");
        var existing = item.Registrations.SingleOrDefault(r => r.StudentId == studentId);
        if (existing is { Status: not RegistrationStatus.Cancelled }) return Result(false, "You are already registered for this event.");
        if (item.RemainingSeats <= 0) return Result(false, "This event is full.");
        if (existing is not null)
        {
            existing.Status = RegistrationStatus.Registered;
            existing.RegistrationDate = DateTime.UtcNow;
        }
        else item.Registrations.Add(new EventRegistration { StudentId = studentId, EventId = eventId });
        return Result(true, "You're on the list! Find this event in My Registrations.");
    });

    public Task<OperationResult> CancelAsync(int eventId, string studentId) => store.WithEventLockAsync(eventId, item =>
    {
        if (item is null) return Result(false, "Event not found.");
        // Ownership is derived from the signed-in user's ID, never from form input.
        var registration = item.Registrations.SingleOrDefault(r => r.StudentId == studentId);
        if (registration is null) return Result(false, "Your registration was not found.");
        if (registration.Status != RegistrationStatus.Registered) return Result(false, "This registration cannot be cancelled.");
        if (item.StartDate <= DateTime.UtcNow && item.Status != EventStatus.Cancelled) return Result(false, "Registrations can only be cancelled before the event starts.");
        registration.Status = RegistrationStatus.Cancelled;
        return Result(true, "Registration cancelled. Your seat has been released.");
    });

    public Task<OperationResult> MarkAttendanceAsync(int eventId, int registrationId, string actorId, bool isAdmin) => store.WithEventLockAsync(eventId, item =>
    {
        if (item is null) return Result(false, "Event not found.");
        if (!isAdmin && item.OrganizerId != actorId) return Result(false, "You cannot manage attendees for this event.");
        if (item.Status is not (EventStatus.Published or EventStatus.Completed) || item.StartDate > DateTime.UtcNow)
            return Result(false, "Attendance is available after a published event starts.");
        var registration = item.Registrations.SingleOrDefault(r => r.Id == registrationId);
        if (registration is null || registration.Status != RegistrationStatus.Registered) return Result(false, "An active registration was not found.");
        registration.Status = RegistrationStatus.Attended;
        return Result(true, "Attendance recorded.");
    });

    private static Task<OperationResult> Result(bool success, string message) => Task.FromResult(new OperationResult(success, message));
}
