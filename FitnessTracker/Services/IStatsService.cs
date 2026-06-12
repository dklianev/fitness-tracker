using FitnessTracker.Models.ViewModels;

namespace FitnessTracker.Services;

public interface IStatsService
{
    Task<DashboardViewModel> GetDashboardAsync(string userId);

    Task<DashboardChartsViewModel> GetDashboardChartsAsync(string userId);

    Task<AdminStatsViewModel> GetAdminStatsAsync();
}
