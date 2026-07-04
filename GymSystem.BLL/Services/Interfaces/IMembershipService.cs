

using GymSystem.BLL.Common;
using GymSystem.BLL.ViewModels.MembershipVMs;

namespace GymSystem.BLL.Services.Interfaces
{
    public interface IMembershipService
    {
        // Get all Memberships
        Task<IEnumerable<MemberShipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default);
        // Create a new Membership
        Task<Result> CreateMembershipAsync(CreateMemberShipViewModel model, CancellationToken ct = default);
        // get member from drop down
        Task<IEnumerable<MemberSelectListViewModel>> GetMemberFromDropDown(CancellationToken ct);
        // get plan from drop down
        Task<IEnumerable<PlanSelectListViewModel>> GetPlanFromDropDown(CancellationToken ct);
         //delete active Membership
        Task<Result> DeleteActiveMembershipAsync(int memberId, CancellationToken ct = default);
        
    }
}
