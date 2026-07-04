

using AutoMapper;
using GymSystem.BLL.Common;
using GymSystem.BLL.Services.Interfaces;
using GymSystem.BLL.ViewModels.MembershipVMs;
using GymSystem.DAL.Models;
using GymSystem.DAL.Repositories.Interfaces;

namespace GymSystem.BLL.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public MembershipService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        // create membership
        public async Task<Result> CreateMembershipAsync(CreateMemberShipViewModel model, CancellationToken ct = default)
        {
            // validations

            //1.A membership can only be created if the member exists in the system.
            var memberExists = await _unitOfWork.GetRepository<Member>().AnyAsync(m => m.Id == model.MemberId, ct);
            if (!memberExists) return Result.NotFound("Member Not Found !");

            //2.A membership can only be created if the plan exists in the system.
            //var planExists = await _unitOfWork.GetRepository<Plan>().AnyAsync(p => p.Id == model.PlanId , ct);
            var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(model.PlanId,ct);
            if (plan is null) return Result.NotFound("Plan Not Found !");
            //4.Only active plans can be assigned
            if (!plan.IsActive) return Result.Fail("Plan Is Not Active");

            //3.A member cannot have more than one Active membership at the same time.
            var hasActiveMembership = await _unitOfWork.MembershipRepositorie.AnyAsync(x => x.MemberId == model.MemberId && x.EndDate > DateTime.Now, ct);
            if (hasActiveMembership) return Result.Fail("Member Has Active Membership");


            // create membershipVM
            //var membership = _mapper.Map<Membership>(model);

            //5.When a membership is created, its EndDate is automatically calculated based on the plan duration.
            //membership.EndDate = (model.StartDate ?? DateTime.Now).AddDays(plan.DurationDays);

            // Add membership to the database
            _unitOfWork.MembershipRepositorie.Add(new Membership
            {
                MemberId = model.MemberId,
                PlanId = plan.Id,
                CreatedAt = DateTime.Now,
                EndDate = (model.StartDate ?? DateTime.Now).AddDays(plan.DurationDays),
            });

            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.OK() : Result.Fail("Failed To Create Membership");

        }
        // delete active membership
        public async Task<Result> DeleteActiveMembershipAsync(int memberId, CancellationToken ct = default)
        {
            //1.Cancellation Delete Memberships For Member On This Plan
            //2.A membership can only be deleted if it is Active.

            var activeMembership = await _unitOfWork.MembershipRepositorie.FirstOrDefaultAsync(m => m.MemberId == memberId && m.EndDate > DateTime.Now, true, ct);
            if (activeMembership is null)
                return Result.Fail("Active Membership Not Found For This Member", ResultKind.NotFound);

            _unitOfWork.MembershipRepositorie.Delete(activeMembership);

            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.OK() : Result.Fail("Failed To Delete Active Membership");

        }
        // get all memberships
        public async Task<IEnumerable<MemberShipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            // get ative memberships
            var memberships = await _unitOfWork.MembershipRepositorie.GetALLMembershipWithMembersAndPlans(m => m.EndDate > DateTime.Now, ct);

            // Check if there are any memberships
            //if (memberships == null || !memberships.Any()) return null;

            return _mapper.Map<IEnumerable<MemberShipViewModel>>(memberships);
        }
        // get members from dropdowen
        public async Task<IEnumerable<MemberSelectListViewModel>> GetMemberFromDropDown(CancellationToken ct)
        {
            var result = await _unitOfWork.GetRepository<Member>().GetAllAsync(ct: ct);
            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(result);
        }
        // get plans from dropdowen
        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlanFromDropDown(CancellationToken ct)
        {
            var result = await _unitOfWork.GetRepository<Plan>().GetAllAsync(ct: ct);
            result = result.Where(p => p.IsActive).ToList();
            return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(result);
        }
    }
}
