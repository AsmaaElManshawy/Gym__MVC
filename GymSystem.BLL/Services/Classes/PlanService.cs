using AutoMapper;
using GymSystem.BLL.Common;
using GymSystem.BLL.Services.Interfaces;
using GymSystem.BLL.ViewModels.PlansVMs;
using GymSystem.DAL.Models;
using GymSystem.DAL.Repositories.Interfaces;
namespace GymSystem.BLL.Services.Classes
{
    public class PlanService : IPlanService
    {
        // DB connection
        // _unitOfWork.GetRepository<Plan>()
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public PlanService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        // Get all plans
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _unitOfWork.GetRepository<Plan>().GetAllAsync(ct: ct);
            // Check if there are any plans
            if (!plans.Any()) return [];

            // Map plans to view models

            List<PlanViewModel> planVM = new List<PlanViewModel>();

            foreach (var plan in plans)
            {
                // Manually mapping properties from Plan to PlanViewModel
                var planVMItem = _mapper.Map<Plan, PlanViewModel>(plan);
                planVM.Add(planVMItem);
            }

            return planVM;
        }

        // get plan details by id
        public async Task<Result<PlanViewModel?>> GetPlanDetailsByIdAsync(int planId, CancellationToken ct = default)
        {
            // Get plan by id
            var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(planId, ct);

            if (plan == null) return Result<PlanViewModel>.NotFound("Plan Not Found");

            // Map plan to view model
            return Result<PlanViewModel>.OK(_mapper.Map<Plan, PlanViewModel>(plan));
        }
        // get plan to update by id
        public async Task<Result<UpdatePlanViewModel>> GetPlanToUpdateAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(planId, ct);

            if (plan is null) return Result<UpdatePlanViewModel>.NotFound("Plan Not Found");
            else return Result<UpdatePlanViewModel>.OK(_mapper.Map<Plan, UpdatePlanViewModel>(plan));
        }

        // update plane details
        public async Task<Result> UpdatePlanAsync(int id, UpdatePlanViewModel model, CancellationToken ct = default)
        {
            // Get plan 
            var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(id, ct);
            if (plan is null) return Result.NotFound("Plan Not Found");

            // update plan details
            //_mapper.Map<Plan>(model);
            _mapper.Map(model, plan);

            plan.UpdatedAt = DateTime.Now;

            _unitOfWork.GetRepository<Plan>().Update(plan);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.OK() : Result.Fail("Failed to Update Plan");
        }

        // Soft Delete for a plan
        public async Task<Result<string>> SoftDeletePlanAsync(int id, CancellationToken ct = default)
        {
            var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(id, ct);
            string OutputMS;
            if (plan == null) return Result<string>.NotFound("Plan Not Found");
            if (plan.IsActive)
            {
                // If the member has active membership or upcoming sessions, we can't delete it
                var HasMembership = await _unitOfWork.GetRepository<Membership>().AnyAsync(x => x.PlanId == id && x.EndDate > DateTime.Now);
                if (HasMembership) return Result<string>.Fail("Can Not DActivate Plan That Have Active Membership");
            }
            // soft delete
            if (plan.IsActive)
            {
                plan.IsActive = false;
                OutputMS = "DActivated";
                plan.UpdatedAt = DateTime.Now;
            }
            else
            {
                plan.IsActive = true;
                OutputMS = "Activated";
                plan.UpdatedAt = DateTime.Now;
            }

            // update database
            _unitOfWork.GetRepository<Plan>().Update(plan);

            var result = await _unitOfWork.SaveChangesAsync(ct);

            return result > 0 ? Result<string>.OK(OutputMS) : Result<string>.Fail("Failed to DActivate");
        }
    }
}
