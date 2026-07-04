

using GymSystem.DAL.Context;
using GymSystem.DAL.Models;
using GymSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymSystem.DAL.Repositories.Class
{
    public class MembershipRepositorie : GenericRepository<Membership>, IMembershipRepositorie
    {
        // DB connection
        private readonly GymDbContext dbContext;
        public MembershipRepositorie(GymDbContext context) : base(context)
        {
            dbContext = context;
        }
        // get all memberships 
        public async Task<IEnumerable<Membership>> GetALLMembershipWithMembersAndPlans(Expression<Func<Membership, bool>>? predicate = null, CancellationToken ct = default)
        {
            IQueryable<Membership> query = dbContext.Memberships.AsNoTracking().Include(m => m.Member).Include(m => m.Plan);

            if (predicate != null) query = query.Where(predicate);

            return await query.ToListAsync();
        }

    }
}
