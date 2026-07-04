
using GymSystem.DAL.Models;
using System.Linq.Expressions;


namespace GymSystem.DAL.Repositories.Interfaces
{
    public interface ISessionRepositorie : IGenericRepository<Session>
    {
        // getall , get by id , add , update , delete from     IGenericRepository

        // get session with category and trainer
        Task<IEnumerable<Session>> GetSessionWithTrainerAndCategory(CancellationToken ct);
        Task<IEnumerable<Session>> GetAllSessionWithTrainerAndCategory(
            Expression<Func<Session,bool>>? predicate = null,  CancellationToken ct = default);

        // get available slots
        Task<int> CountOfBookedSlotsAsync(int sessionId, CancellationToken ct);

        //  get session with category and trainer for this id
        Task<Session> GetSessionByIdWithTrainerAndCategory(int sessionId,CancellationToken ct);



    }
}
