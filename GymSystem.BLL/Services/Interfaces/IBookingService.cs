

using GymSystem.BLL.Common;
using GymSystem.BLL.ViewModels.BookingVMs;
using GymSystem.BLL.ViewModels.MembershipVMs;
using GymSystem.BLL.ViewModels.SessionsVMs;

namespace GymSystem.BLL.Services.Interfaces
{
    public interface IBookingService
    {
        Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(  CancellationToken ct = default);
        // get member for upcoming sessions
        Task<IEnumerable<MemberForSessionViewModel>> GetUpcomingBookingsAsync(int sessionId, CancellationToken ct = default);
        // get member for ongoing sessions
        Task<IEnumerable<MemberForSessionViewModel>> GetOngoingBookingsAsync(int sessionId, CancellationToken ct = default);
        // get members from dropdowen
        Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(int sessionId, CancellationToken ct = default);
        Task<Result> CreateBookingAsync(CreateBookingViewModel model, CancellationToken ct = default);
        Task<Result> CancelBookingAsync(int memberId, int sessionId, CancellationToken ct = default);
        Task<Result> MarkAttendedAsync(int memberId, int sessionId, CancellationToken ct = default);


    }
}
