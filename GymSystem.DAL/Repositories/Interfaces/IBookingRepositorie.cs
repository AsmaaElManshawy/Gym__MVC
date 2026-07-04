

using GymSystem.DAL.Models;

namespace GymSystem.DAL.Repositories.Interfaces
{
    public interface IBookingRepositorie : IGenericRepository<Booking>
    {
        public Task<List<Booking>> GetBySessionIdAsync(int sessionId, CancellationToken ct = default);

    }
}
