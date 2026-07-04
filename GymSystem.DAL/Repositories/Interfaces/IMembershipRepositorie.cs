

using GymSystem.DAL.Models;
using System.Linq.Expressions;

namespace GymSystem.DAL.Repositories.Interfaces
{
    public interface IMembershipRepositorie : IGenericRepository<Membership>
    {
        // get all memberships with members and plans
        Task<IEnumerable<Membership>> GetALLMembershipWithMembersAndPlans(
            Expression<Func<Membership, bool>>? predicate = null, CancellationToken ct = default);
    }
}
