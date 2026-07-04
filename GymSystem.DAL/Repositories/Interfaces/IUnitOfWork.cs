

using GymSystem.DAL.Models;

namespace GymSystem.DAL.Repositories.Interfaces
{
    public interface IUnitOfWork
    {
        // Get Repository
        IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity , new();

        // Save Changes
        Task<int> SaveChangesAsync(CancellationToken ct);

        // session repo

        public ISessionRepositorie SessionRepositorie { get; }
        // Membership repo
        public IMembershipRepositorie MembershipRepositorie { get; }
        // Booking repo
        public IBookingRepositorie BookingRepositorie { get; }
    }
}
