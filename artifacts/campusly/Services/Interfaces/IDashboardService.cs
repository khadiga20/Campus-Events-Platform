using Campusly.ViewModels;

namespace Campusly.Services.Interfaces;

public interface IDashboardService
{
    Task<DashboardViewModel> GetAsync(string userId, string name, string role);
}
