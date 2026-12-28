using Gym_Management.ViewModels.Analytic;

namespace Gym_Management.Services.Interfaces
{
    public interface IAnalyticService
    {
      Task<AnalyticsViewModel>  GetAnalyticsDataAsync(CancellationToken ct = default);
    }
}
