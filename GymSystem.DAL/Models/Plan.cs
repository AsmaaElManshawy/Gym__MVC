
namespace GymSystem.DAL.Models
{
    public class Plan : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int DurationDays { get; set; }
        public bool IsActive { get; set; } = true;

        #region Relationships
        // Navigation: M-M with Member via Membership junction
        public ICollection<Membership> Members { get; set; }

        #endregion
    }
}
