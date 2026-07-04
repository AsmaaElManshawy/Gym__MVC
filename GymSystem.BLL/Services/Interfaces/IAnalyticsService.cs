

using GymSystem.BLL.ViewModels.AnalyticsVMs;

namespace GymSystem.BLL.Services.Interfaces
{
    public interface IAnalyticsService
    {
        Task<AnalyticsViewModel> GetAnalyticsDataAsync(CancellationToken ct = default);
    }
}
