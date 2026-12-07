namespace Campusly.Services.Interfaces;

public interface IRegistrationService
{
    Task<OperationResult> RegisterAsync(int eventId, string studentId);
    Task<OperationResult> CancelAsync(int eventId, string studentId);
    Task<OperationResult> MarkAttendanceAsync(int eventId, int registrationId, string actorId, bool isAdmin);
}
