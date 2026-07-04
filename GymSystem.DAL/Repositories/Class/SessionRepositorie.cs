
using GymSystem.DAL.Context;
using GymSystem.DAL.Models;
using GymSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymSystem.DAL.Repositories.Class
{
    public class SessionRepositorie : GenericRepository<Session>, ISessionRepositorie
    {
        // DB connection
        private readonly GymDbContext dbContext;

        public SessionRepositorie(GymDbContext context) : base(context) 
        {
            dbContext = context;
        }

        // available slots
        public async Task<int> CountOfBookedSlotsAsync(int sessionId, CancellationToken ct)
            => await dbContext.Bookings.AsNoTracking().CountAsync(b => b.SessionId == sessionId);

        public async Task<IEnumerable<Session>> GetAllSessionWithTrainerAndCategory(Expression<Func<Session, bool>>? predicate = null, CancellationToken ct = default)
        {
            IQueryable<Session> query = dbContext.Sessions.AsNoTracking().Include(s => s.Trainer).Include(s => s.Category);

            if (predicate != null) query = query.Where(predicate);

            return await query.ToListAsync();
        }

        public async Task<Session> GetSessionByIdWithTrainerAndCategory(int sessionId, CancellationToken ct)
            => await dbContext.Sessions.AsNoTracking().Include(s => s.Trainer).Include(s => s.Category).FirstOrDefaultAsync(s => s.Id == sessionId);


        public async Task<IEnumerable<Session>> GetSessionWithTrainerAndCategory(CancellationToken ct)
        {
            // session includes trainer and category
            var query = dbContext.Sessions.AsNoTracking().Include(s => s.Trainer).Include(s => s.Category);

            return await query.ToListAsync();

        }


    }
}
