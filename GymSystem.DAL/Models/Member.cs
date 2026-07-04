

namespace GymSystem.DAL.Models
{
    public class Member : GymUser
    {
        public string? Photo { get; set; }

        // CreatedAt of BaseEntity => JoinDate

        #region Relationships

        public HealthRecord HealthRecord { get; set; } = default!;

        public ICollection<Membership> Plans { get; set; }

        public ICollection<Booking> MemberSessions { get; set; }

        #endregion

    }
}
