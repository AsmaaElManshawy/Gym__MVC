

using AutoMapper;
using GymSystem.BLL.Common;
using GymSystem.BLL.Services.Interfaces;
using GymSystem.BLL.ViewModels.MembersVMs;
using GymSystem.DAL.Models;
using GymSystem.DAL.Repositories.Interfaces;

namespace GymSystem.BLL.Services.Classes
{
    public class MemberService : IMemberService
    {
        // DB connection
        // _unitOfWork.GetRepository<Member>()
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IAttachmentService _attachmentService;

        public MemberService(IUnitOfWork unitOfWork , IMapper mapper , IAttachmentService attachmentService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _attachmentService = attachmentService;
        }

        // Create a new member
        public async Task<Result> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var EmailExists = await _unitOfWork.GetRepository<Member>().AnyAsync(x => x.Email == model.Email);
            var PhoneExists = await _unitOfWork.GetRepository<Member>().AnyAsync(x => x.Phone == model.Phone);
            if (EmailExists) return Result.Validation("Email Already Exists");
            if (PhoneExists) return Result.Validation("Phone Already Exists");

            // upload photo
            var storedPhotoName = await _attachmentService.UploadAsync(model.PhotoFile.OpenReadStream(), model.PhotoFile.FileName, "MembersPictures", ct);
            if(string.IsNullOrWhiteSpace(storedPhotoName)) return Result.Validation("Profile photo upload failed. (check file type and size).");
            // Add Member to the database
            var member = _mapper.Map<Member>(model);
                member.Photo = storedPhotoName;
            _unitOfWork.GetRepository<Member>().Add(member);

            var result = await _unitOfWork.SaveChangesAsync(ct);
            if (result > 0)
                return Result.OK();
            else
            {
                // delete photo
                if (!string.IsNullOrEmpty(member.Photo))
                    _attachmentService.Delete(member.Photo, "Members");

                return Result.Fail("Failed to Create Member");
            }
            
        }
        
        // Delete a member
        public async Task<Result> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(id, ct);
            if (member == null) return Result.NotFound("Member Not Found");
            // If the member has active membership or upcoming sessions, we can't delete it
            var HasActiveBooking = await _unitOfWork.GetRepository<Booking>().AnyAsync(x => x.MemberId == id && x.Session.StartDate > DateTime.Now);
            if (HasActiveBooking) return Result.Fail("Can Not Delete Member With Active Memberships");

            _unitOfWork.GetRepository<Member>().Delete(member);
            
            var result = await _unitOfWork.SaveChangesAsync(ct);
            if (result > 0)
            {
                if (!string.IsNullOrEmpty(member.Photo))
                    _attachmentService.Delete(member.Photo, "members");

                return Result.OK();
            }
            return Result.Fail("Failed To Delete Member");
        }

        // Get all members
        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _unitOfWork.GetRepository<Member>().GetAllAsync(ct: ct);
            // Check if there are any members
            if (!members.Any()) return [];

            // Map members to view models

            List<MemberViewModel> memberVM = new List<MemberViewModel>();

            foreach (var member in members)
            {
                // Manually mapping properties from Member to MemberViewModel
                var memberVMItem = _mapper.Map<Member, MemberViewModel>(member);

                memberVM.Add(memberVMItem);
            }

            return memberVM;
        }
        
        // Get member details by id
        public async Task<Result<MemberViewModel?>> GetMemberDetailsByIdAsync(int memberId, CancellationToken ct = default)
        {
            // Get member by id
            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(memberId, ct);

            if (member is null) return Result<MemberViewModel>.NotFound("Member Not Found");

            // Map member to view model
            var model = _mapper.Map<Member, MemberViewModel>(member);

            //check if the member has active membership or not
            var ActiveMembership = await _unitOfWork.GetRepository<Membership>().FirstOrDefaultAsync(x => x.MemberId == memberId && x.EndDate > DateTime.Now, ct: ct);

            if (ActiveMembership is not null)
            {
                var ActivePlan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(ActiveMembership.PlanId, ct);

                model.PlanName = ActivePlan?.Name;
                model.MembershipStartDate = ActiveMembership.CreatedAt.ToString();
                model.MembershipEndDate = ActiveMembership.EndDate.ToString();
            }
            return Result<MemberViewModel>.OK(model);
        }
        
        // Get member health record by member id
        public async Task<Result<HealthRecordViewModel?>> GetMemberHealthRecordAsync(int memberId, CancellationToken ct = default)
        {
            var record = await _unitOfWork.GetRepository<HealthRecord>().FirstOrDefaultAsync(x => x.MemberId == memberId, ct: ct);

            // Map health record to view model
            if (record == null) return Result<HealthRecordViewModel>.NotFound("Health Record Not Found");
            else return Result<HealthRecordViewModel>.OK(_mapper.Map<HealthRecord, HealthRecordViewModel>(record));
                
        }

        // Get member to update by id
        public async Task<Result<MemberToUpdateViewModel>> GetMemberToUpdateAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(memberId, ct);

            if (member is null) return Result<MemberToUpdateViewModel>.NotFound("Member Not Found");
            else return Result<MemberToUpdateViewModel>.OK(_mapper.Map<Member, MemberToUpdateViewModel>(member));
        }

        // Update member details
        public async Task<Result> UpdateMemberAsync(int id, MemberToUpdateViewModel model, CancellationToken ct = default)
        {
            // Get member 
            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(id, ct);

            if (member == null) return Result.NotFound("Member Not Found");

            // check email and phone number if they exist for other members
            var EmailExists = await _unitOfWork.GetRepository<Member>().AnyAsync(x => x.Email == model.Email && x.Id != id);
            var PhoneExists = await _unitOfWork.GetRepository<Member>().AnyAsync(x => x.Phone == model.Phone && x.Id != id);

            if(EmailExists) return Result.Validation("Email Already Exist");
            if(PhoneExists) return Result.Validation("Phone Already Exist");

            // update member details
            //_mapper.Map<Member>(model);
            _mapper.Map(model, member);
            member.UpdatedAt = DateTime.Now;

            _unitOfWork.GetRepository<Member>().Update(member);

            var result = await _unitOfWork.SaveChangesAsync(ct); 
            return result > 0 ? Result.OK() : Result.Fail("Failed to Update Member");
        }

    }
}








