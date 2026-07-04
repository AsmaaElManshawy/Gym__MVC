using GymSystem.BLL.Common;
using GymSystem.BLL.ViewModels.SessionsVMs;

namespace GymSystem.BLL.Services.Interfaces
{
    public interface ISessionsService
    {
        // Get all Sessions
        Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default);

        // Create a new session
        Task<Result> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default);

        // get trainer from drop down
        Task<IEnumerable<TrainerSelectViewModel>> GetTrainerFromDropDown(CancellationToken ct);
        Task<IEnumerable<CategorySelectViewModel>> GetCategoryFromDropDown(CancellationToken ct);

        // get session by id
        Task<Result<SessionViewModel>> GetSessionByIdAsync( int sessionId, CancellationToken ct = default);

        // get session to update 
        Task<Result<UpdateSessionViewModel>> GetSessionToUpdate( int sessionId, CancellationToken ct = default);
        
        // update session
        Task<Result> UpdateSessionAsync( int id, UpdateSessionViewModel model, CancellationToken ct = default);

        // delete session
        Task<Result> DeleteSessionAsync(int id, CancellationToken ct = default);

    }
}
