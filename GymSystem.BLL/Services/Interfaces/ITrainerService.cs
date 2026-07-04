using GymSystem.BLL.Common;
using GymSystem.BLL.ViewModels.TrainersVMs;


namespace GymSystem.BLL.Services.Interfaces
{
    public interface ITrainerService
    {
        // Get all Trainers
        Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default);

        // Create a new trainer
        Task<Result> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default);

        // Get trainer details by id
        Task<Result<TrainerViewModel?>> GetTrainerDetailsByIdAsync(int trainerId, CancellationToken ct = default);

        // Get trainer to update
        Task<Result<TrainerToUpdateViewModel>> GetTrainerToUpdateAsync(int trainerId, CancellationToken ct = default);

        // Update trainer information
        Task<Result> UpdateTrainerAsync(int id, TrainerToUpdateViewModel model, CancellationToken ct = default);

        // Delete a trainer 
        Task<Result> DeleteTrainerAsync(int id, CancellationToken ct = default);
    }
}
