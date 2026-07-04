using GymSystem.BLL.Common;
using GymSystem.BLL.ViewModels.PlansVMs;

namespace GymSystem.BLL.Services.Interfaces
{
    public interface IPlanService 
    {
        // Get all Plans
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);

        // Get Plan details by id
        Task<Result<PlanViewModel?>> GetPlanDetailsByIdAsync(int planId, CancellationToken ct = default);

        // Get member to update
        Task<Result<UpdatePlanViewModel>> GetPlanToUpdateAsync(int planId, CancellationToken ct = default);

        // Update member information
        Task<Result> UpdatePlanAsync(int id, UpdatePlanViewModel model, CancellationToken ct = default);

        // soft delete for a plan
        Task<Result<string>> SoftDeletePlanAsync(int id, CancellationToken ct = default);
    }
}
