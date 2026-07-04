using AutoMapper;
using GymSystem.BLL.Common;
using GymSystem.BLL.Services.Interfaces;
using GymSystem.BLL.ViewModels.SessionsVMs;
using GymSystem.DAL.Models;
using GymSystem.DAL.Models.Enums;
using GymSystem.DAL.Repositories.Interfaces;

namespace GymSystem.BLL.Services.Classes
{
    public class SessionsService : ISessionsService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SessionsService(IUnitOfWork unitOfWork , IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        // Create new session
        public async Task<Result> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default)
        {
            // validations
            if (model.EndDate <= model.StartDate) return Result.Validation("End Date Must Be Greater Than Start Date");
            if (model.StartDate <= DateTime.Now) return Result.Validation("Start Date Must Be In The Future");
            if (model.Capacity < 1 || model.Capacity > 25) return Result.Validation("Capacity Must Be Between 1 and 25");

            //  get trainer
            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(model.TrainerId);
            if (trainer == null) return Result.NotFound("Trainer Not Found");

            //  get Category
            var category = await _unitOfWork.GetRepository<Category>().GetByIdAsync(model.CategoryId);
            if (category == null) return Result.NotFound("Category Not Found");

            // check if trainer Specialties =  category name
            var isValid = Enum.TryParse<Specialty>(category.CategoryName, true, out var CategorySpecialty);
            if (!isValid || trainer.Specialty != CategorySpecialty) return Result.Validation("Trainer And Category Must Be The Same !");
            
            // create sessionvm
            var session = _mapper.Map<Session>(model);

            // Add Member to the database
            _unitOfWork.GetRepository<Session>().Add(session);

            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.OK() : Result.Fail("Failed To Create Session");
        }
        // delet session
        public async Task<Result> DeleteSessionAsync(int id, CancellationToken ct = default)
        {
            var session = await _unitOfWork.SessionRepositorie.GetByIdAsync(id, ct);
            if (session is null) return Result.NotFound("Session Not Found");

            // If the session is on going we can't delete it
            if (session.StartDate <= DateTime.Now && session.EndDate >= DateTime.Now) return Result.Validation("Cannot Delete Ongoing Session");

            //x => x.SessionId == id
            // delete bookings of a deleted session 
            var bookings = (await _unitOfWork.GetRepository<Booking>().GetAllAsync()).Where(b => b.SessionId == id).ToList();

            // Delete bookings
            if (bookings.Any())
            {
                foreach (var item in bookings)
                    _unitOfWork.GetRepository<Booking>().Delete(item);
            }

            // Delete session
             _unitOfWork.SessionRepositorie.Delete(session);

            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.OK() : Result.Fail("Failed To Delete Session");
        }
        // Get all sessions
        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions = await _unitOfWork.SessionRepositorie.GetSessionWithTrainerAndCategory(ct);

            // Check if there are any sessions
            if (sessions == null || !sessions.Any()) return null;

            var mappedSession = sessions.Select(s =>   new SessionViewModel ()
            {
                Id = s.Id,
                Description = s.Description,
                StartDate = s.StartDate,
                EndDate = s.EndDate,
                Capacity = s.Capacity,
                CategoryName = s.Category.CategoryName,
                TrainerName = s.Trainer.Name,
            });

            // Available slots
            foreach (var session in mappedSession)
                session.AvailableSlots = session.Capacity - await _unitOfWork.SessionRepositorie.CountOfBookedSlotsAsync(session.Id, ct);

            return mappedSession;
        }
        // get category
        public async Task<IEnumerable<CategorySelectViewModel>> GetCategoryFromDropDown(CancellationToken ct)
        {
            var result = await _unitOfWork.GetRepository<Category>().GetAllAsync();
            return _mapper.Map<IEnumerable<CategorySelectViewModel>>(result);
        }
        // get session details
        public async Task<Result<SessionViewModel>> GetSessionByIdAsync(int sessionId, CancellationToken ct = default)
        {
            var session = await _unitOfWork.SessionRepositorie.GetSessionByIdWithTrainerAndCategory(sessionId , ct);

            if (session is null) return Result<SessionViewModel>.NotFound("Session Not Found");
            else
            {
                var mappedSession = _mapper.Map<Session,SessionViewModel>(session);

                mappedSession.AvailableSlots = mappedSession.Capacity - await _unitOfWork.SessionRepositorie.CountOfBookedSlotsAsync(sessionId, ct);

                return Result<SessionViewModel>.OK(mappedSession);
            }

        }
        // get session to update
        public async Task<Result<UpdateSessionViewModel>> GetSessionToUpdate(int sessionId, CancellationToken ct = default)
        {
            var session = await _unitOfWork.SessionRepositorie.GetByIdAsync(sessionId, ct);
            if (session is null) return Result<UpdateSessionViewModel>.NotFound("Session Not Found");

            if (session.StartDate <= DateTime.Now) 
                return Result<UpdateSessionViewModel>.Fail("Cannot Update Ongoing Session !");

            // cant update session has already booking
            var bookingCount = await _unitOfWork.SessionRepositorie.CountOfBookedSlotsAsync(sessionId, ct);
            if (bookingCount > 0)
                return Result<UpdateSessionViewModel>.Fail("Cannot Update Session Already Booked !");

            // mapped session to  UpdateSessionViewModel
            var mappedSession = _mapper.Map<Session,UpdateSessionViewModel>(session);
            return Result<UpdateSessionViewModel>.OK(mappedSession);
        }
        // get trainer
        public async Task<IEnumerable<TrainerSelectViewModel>> GetTrainerFromDropDown(CancellationToken ct)
        {
            var result = await _unitOfWork.GetRepository<Trainer>().GetAllAsync();
            return _mapper.Map<IEnumerable<TrainerSelectViewModel>>(result);
        }
        // update session
        public async Task<Result> UpdateSessionAsync(int id, UpdateSessionViewModel model, CancellationToken ct = default)
        {
            var session = await _unitOfWork.SessionRepositorie.GetByIdAsync(id, ct);

            if (session is null) return Result.NotFound("Session Not Found");

            if (session.StartDate <= DateTime.Now)
                return Result.Fail("Cannot Edit Session That Already Started");

            if (model.EndDate  <= model.StartDate)
                return Result.Validation("End Date Must Be After Start Date");

            var bookingCount = await _unitOfWork.SessionRepositorie.CountOfBookedSlotsAsync(id, ct);
            if (bookingCount > 0)
                return Result.Fail("Cannot Update Session Booked With Members");

            if (model.StartDate <= DateTime.Now)
                return Result.Fail("Start Date Must Be In The Future");

            var trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(model.TrainerId);
            if (trainer is null) return Result.NotFound("Trainer Not Found");

            var category = await _unitOfWork.GetRepository<Category>().GetByIdAsync(model.CategoryId);
            if (category is null) return Result.NotFound("Category Not Found");

            var isValid = Enum.TryParse<Specialty>(category?.CategoryName, true, out var CategorySpecialty);
            if (!isValid || trainer.Specialty != CategorySpecialty) return Result.Validation("Trainer And Category Not Matched !");

            // mapp  UpdateSessionViewModel to session
            _mapper.Map(model, session); // reverse mapping
            session.UpdatedAt = DateTime.Now;

            _unitOfWork.SessionRepositorie.Update(session);

            var result = await _unitOfWork.SaveChangesAsync(ct);

            return result > 0 ?  Result.OK() : Result.Fail("Failed To Update Session");


        }
    }
}
