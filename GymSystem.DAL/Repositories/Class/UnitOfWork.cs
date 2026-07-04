

using GymSystem.DAL.Context;
using GymSystem.DAL.Models;
using GymSystem.DAL.Repositories.Interfaces;

namespace GymSystem.DAL.Repositories.Class
{
    public class UnitOfWork : IUnitOfWork
    {
        // DB connection
        private readonly GymDbContext _dbContext;
        private readonly Dictionary<string, object> _repositories = [];

        public UnitOfWork(GymDbContext context , ISessionRepositorie SessionRepo , IMembershipRepositorie MembershipRepo , IBookingRepositorie BookingRepo) 
        {
            _dbContext = context;
            SessionRepositorie = SessionRepo;
            MembershipRepositorie = MembershipRepo;
            BookingRepositorie = BookingRepo;
        }
        // session repo
        public ISessionRepositorie SessionRepositorie { get; }
        // Booking repo
        public IBookingRepositorie BookingRepositorie { get; }
        // Membership repo
        public IMembershipRepositorie MembershipRepositorie { get; }

        public IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity, new()
        {
            // check if repo exist or not
            var TypeName = typeof(TEntity).Name;

            // if exist use it
            if (_repositories.TryGetValue(TypeName, out object? value))
                return (IGenericRepository<TEntity>)value;

            // if not  
            // create repo => add to dictionary => return repo
            else
            {
                var repo = new GenericRepository<TEntity>(_dbContext);
                _repositories[TypeName] = repo;
                return repo;
            }
        }

        public async Task<int> SaveChangesAsync(CancellationToken ct)
            => await _dbContext.SaveChangesAsync(ct);
    }
}
