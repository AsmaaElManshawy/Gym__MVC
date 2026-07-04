namespace GymSystem.BLL.ViewModels.BookingVMs
{
	public class MemberForSessionViewModel
	{
		public int MemberId { get; set; }
		public int SessionId { get; set; }
		public string MemberName { get; set; } = default!;
		public string BookingDate { get; set; } = default!; // show for Upcoming session
        public bool IsAttended { get; set; } = false; // show for Ongoing session
    }
}
