

namespace GymSystem.DAL.Models
{
    public class HealthRecord : BaseEntity
    {
        public decimal Weight { get; set; }
        public decimal Height { get; set; }
        public string BloodType { get; set; }
        public string? Note { get; set; }

        // updatedAt of BaseEntity => LastUpdated

        #region Relationships

            public Member Member { get; set; } = default!;
            public int MemberId { get; set; }

        #endregion

    }
}
