
using GymSystem.DAL.Context;
using GymSystem.DAL.Models;
using GymSystem.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymSystem.DAL.Repositories.Class
{
    public class BookingRepositorie : GenericRepository<Booking>, IBookingRepositorie
    {
        // DB connection
        private readonly GymDbContext _context;

        public BookingRepositorie(GymDbContext context) : base(context)
        {
            _context = context;
        }

        public Task<List<Booking>> GetBySessionIdAsync(int sessionId, CancellationToken ct = default)
             => _context.Bookings.AsNoTracking().Include(b => b.Member).Where(b => b.SessionId == sessionId).ToListAsync(ct);

    }
}
