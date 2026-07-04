using AutoMapper;
using GymSystem.BLL.Common;
using GymSystem.BLL.Services.Interfaces;
using GymSystem.BLL.ViewModels.BookingVMs;
using GymSystem.BLL.ViewModels.MembershipVMs;
using GymSystem.BLL.ViewModels.SessionsVMs;
using GymSystem.DAL.Models;
using GymSystem.DAL.Repositories.Interfaces;

namespace GymSystem.BLL.Services.Classes
{
    public class BookingService : IBookingService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public BookingService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        // create booking
        public async Task<Result> CreateBookingAsync( CreateBookingViewModel model, CancellationToken ct = default)
        {
            // Check Session
            var session = await _unitOfWork.SessionRepositorie.GetByIdAsync(model.SessionId, ct);
            if (session is null) return Result.NotFound("Session Not Found");
            // Session must be future
            if (session.StartDate <= DateTime.Now)
                return Result.Fail("Booking allowed only for future sessions");
            // Check Member
            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(model.MemberId, ct);
            if (member is null)
                return Result.NotFound("Member Not Found");
            // Check active membership
            bool hasActiveMembership = await _unitOfWork.MembershipRepositorie.AnyAsync(x => x.MemberId == model.MemberId &&x.EndDate > DateTime.Now, ct);
            if (!hasActiveMembership)
                return Result.Fail("Member does not have an active membership.");
            // Prevent duplicate booking
            bool exists = await _unitOfWork.BookingRepositorie.AnyAsync(b => b.SessionId == model.SessionId && b.MemberId == model.MemberId, ct);
            if (exists)
                return Result.Fail( "Member already booked this session");
            // Capacity check
            int count = await _unitOfWork.SessionRepositorie.CountOfBookedSlotsAsync(model.SessionId, ct);
            if (count >= session.Capacity)
                return Result.Fail("Session is Full");

             _unitOfWork.BookingRepositorie.Add(new Booking
             {
                 MemberId = model.MemberId,
                 SessionId = model.SessionId,
                 IsAttended = false,
                 CreatedAt = DateTime.Now,
             });
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.OK() : Result.Fail("Failed To Book Session");
        }
        // cancle booking
        public async Task<Result> CancelBookingAsync( int memberId, int sessionId, CancellationToken ct = default)
        {
            var session = await _unitOfWork.SessionRepositorie.GetByIdAsync(sessionId , ct);
            if (session is null)
                return Result.NotFound("Session Not Found");

            if (session.StartDate <= DateTime.Now)
                return Result.Validation("Cannot cancel a booking for a session that has already started.");

            var booking = await _unitOfWork.BookingRepositorie.FirstOrDefaultAsync(b => b.SessionId == sessionId 
            && b.MemberId == memberId, tracking: true, ct: ct);

            if (booking is null)
                return Result.NotFound("Booking Not Found");

            _unitOfWork.BookingRepositorie.Delete(booking);

            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.OK() : Result.Fail("Booking Cancel Failed");
        }
        // marke attended 
        public async Task<Result> MarkAttendedAsync(int memberId, int sessionId, CancellationToken ct = default)
        {
            var booking = await _unitOfWork.BookingRepositorie.FirstOrDefaultAsync(b => b.MemberId == memberId && b.SessionId == sessionId, tracking: true, ct: ct);
            if (booking is null) return Result.NotFound("Booking not found.");

            booking.IsAttended = true;
            booking.UpdatedAt = DateTime.Now;
            _unitOfWork.BookingRepositorie.Update(booking);

            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.OK() : Result.Fail("Failed to Mark As Attended");
        }
        // get members upcoming booking
        public async Task<IEnumerable<MemberForSessionViewModel>> GetUpcomingBookingsAsync(int sessionId, CancellationToken ct = default)
        { 
            var bookings = await _unitOfWork.BookingRepositorie.GetBySessionIdAsync(sessionId,ct); 

            if (bookings is null) return null;
            else
                return bookings.Select(b => new MemberForSessionViewModel
                {
                    MemberId = b.MemberId,
                    SessionId = sessionId,
                    MemberName = b.Member.Name,
                    BookingDate = b.CreatedAt.ToString("yyyy-MM-dd HH:mm"),
                }).ToList();
        }
        // get members ongoing booking
        public async Task<IEnumerable<MemberForSessionViewModel>> GetOngoingBookingsAsync(int sessionId,CancellationToken ct = default)
        {
            var bookings = await _unitOfWork.BookingRepositorie.GetBySessionIdAsync(sessionId, ct);

            if (bookings is null) return null;
            else
                return bookings.Select(b => new MemberForSessionViewModel
                {
                    MemberId = b.MemberId,
                    SessionId = sessionId,
                    MemberName = b.Member.Name,
                    BookingDate = b.CreatedAt.ToString("yyyy-MM-dd HH:mm"),
                    IsAttended = b.IsAttended,
                }).ToList();
        }
        // get availble members for sessions
        public async Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(int sessionId, CancellationToken ct = default)
        {
            var bookings = await _unitOfWork.BookingRepositorie.GetAllAsync(false, ct);
            if (bookings is null) return null;
            bookings = bookings.Where(b => b.SessionId == sessionId).ToList();
           
            var bookedMemberIds = bookings.Select(x => x.MemberId);
            
            var availableMembers = await _unitOfWork.GetRepository<Member>().GetAllAsync(false,ct);
            availableMembers = availableMembers.Where(m => !bookedMemberIds.Contains(m.Id)).ToList();
       
            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(availableMembers);
        }
        // get all sessions
        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var sessions = await _unitOfWork.SessionRepositorie.GetAllSessionWithTrainerAndCategory(x => x.EndDate >= DateTime.Now);

            if (!sessions.Any()) return null!;
            else
            {
                var MappedSession = _mapper.Map<IEnumerable<SessionViewModel>>(sessions);
                foreach (var session in MappedSession)
                {
                    session.AvailableSlots = session.Capacity - await _unitOfWork.SessionRepositorie.CountOfBookedSlotsAsync(session.Id,ct);
                }
                return MappedSession;
            }
        }
    }
}
