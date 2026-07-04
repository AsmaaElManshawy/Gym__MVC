

using AutoMapper;
using GymSystem.BLL.Services.Interfaces;
using GymSystem.BLL.ViewModels.TrainersVMs;
using GymSystem.BLL.Common;
using GymSystem.DAL.Models;
using GymSystem.DAL.Repositories.Interfaces;
namespace GymSystem.BLL.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        // DB connection
        // _unitOfWork.GetRepository<Trainer>()
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public TrainerService(IUnitOfWork unitOfWork , IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        // create a new trainer
        public async Task<Result> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            var EmailExists = await _unitOfWork.GetRepository<Trainer>().AnyAsync(x => x.Email == model.Email);
            var PhoneExists = await _unitOfWork.GetRepository<Trainer>().AnyAsync(x => x.Phone == model.Phone);

            if (EmailExists) return Result.Validation("Email Already Exists");
            if (PhoneExists) return Result.Validation("Phone Already Exists");

            // Add trainer to the database
            var trainer = _mapper.Map<Trainer>(model);

            _unitOfWork.GetRepository<Trainer>().Add(trainer);

            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.OK() : Result.Fail("Failed to Create Trainer");
        }

        // delete a trainer by id
        public async Task<Result> DeleteTrainerAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(id, ct);
            if (trainer == null) return Result.NotFound("Trainer Not Found");

            // If the trainer has upcoming sessions, we can't delete it
            var HasUpcomingSession = await _unitOfWork.GetRepository<Session>().AnyAsync(x => x.TrainerId == id && x.StartDate > DateTime.Now);
            if (HasUpcomingSession) return Result.Fail("Can Not Delete Trainer Has Upcoming Sessions");

            _unitOfWork.GetRepository<Trainer>().Delete(trainer);

            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.OK() : Result.Fail(" Failed to Delete Trainer");
        }

        // get all trainers
        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainers = await _unitOfWork.GetRepository<Trainer>().GetAllAsync(ct: ct);
            // Check if there are any trainers
            if (!trainers.Any()) return [];

            // Map trainers to view models

            List<TrainerViewModel> trainerVM = new List<TrainerViewModel>();

            foreach (var trainer in trainers)
            {
                // Manually mapping properties from Trainer to TrainerViewModel
                var trainerVMItem = _mapper.Map<Trainer, TrainerViewModel>(trainer);
                trainerVM.Add(trainerVMItem);
            }

            return trainerVM;
        }

        // get trainer details by id
        public async Task<Result<TrainerViewModel?>> GetTrainerDetailsByIdAsync(int trainerId, CancellationToken ct = default)
        {
            // Get trainer by id
            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(trainerId, ct);

            if (trainer == null) return Result<TrainerViewModel>.NotFound("Trainer Not Found");

            // Map trainer to view model
            var model = _mapper.Map<Trainer, TrainerViewModel>(trainer);
            return Result<TrainerViewModel>.OK(model);
        }

        // get trainer to update by id
        public async Task<Result<TrainerToUpdateViewModel>> GetTrainerToUpdateAsync(int trainerId, CancellationToken ct = default)
        {
            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(trainerId, ct);

            if (trainer is null) return Result<TrainerToUpdateViewModel>.NotFound("Trainer Not Found");
            else return Result<TrainerToUpdateViewModel>.OK(_mapper.Map<Trainer, TrainerToUpdateViewModel>(trainer));
        }

        // update trainer details
        public async Task<Result> UpdateTrainerAsync(int id, TrainerToUpdateViewModel model, CancellationToken ct = default)
        {
            // Get trainer 
            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(id, ct);
            if (trainer is null) return Result.NotFound("Trainer Not Found");

            // check email and phone number if they exist for other trainers
            var EmailExists = await _unitOfWork.GetRepository<Trainer>().AnyAsync(x => x.Email == model.Email && x.Id != id);
            var PhoneExists = await _unitOfWork.GetRepository<Trainer>().AnyAsync(x => x.Phone == model.Phone && x.Id != id);

            if (EmailExists) return Result.Validation("Email Already Exists");
            if (PhoneExists) return Result.Validation("Phone Already Exists");

            // update trainer details
            _mapper.Map<Trainer>(model);
            trainer.UpdatedAt = DateTime.Now;

            _unitOfWork.GetRepository<Trainer>().Update(trainer);

            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.OK() : Result.Fail("Failed to Update Trainer");
        }
    }
}
