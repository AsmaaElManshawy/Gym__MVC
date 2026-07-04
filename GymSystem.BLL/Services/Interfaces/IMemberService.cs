using GymSystem.BLL.Common;
using GymSystem.BLL.ViewModels.MembersVMs;

namespace GymSystem.BLL.Services.Interfaces
{
    public interface IMemberService
    {
        // Get all members
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);

        // Create a new member
        Task<Result> CreateMemberAsync(CreateMemberViewModel member, CancellationToken ct = default);

        // Get member details by id
        Task<Result<MemberViewModel?>> GetMemberDetailsByIdAsync(int memberId, CancellationToken ct = default);

        // Get health record details of a specific member
        Task<Result<HealthRecordViewModel?>> GetMemberHealthRecordAsync(int memberId, CancellationToken ct = default);

        // Get member to update
        Task<Result<MemberToUpdateViewModel>> GetMemberToUpdateAsync(int memberId,  CancellationToken ct = default);

        // Update member information
        Task<Result> UpdateMemberAsync(int id, MemberToUpdateViewModel model, CancellationToken ct = default);

        // Delete a member 
        Task<Result> DeleteMemberAsync(int id, CancellationToken ct = default);

    }
}
