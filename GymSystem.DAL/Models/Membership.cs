

namespace GymSystem.DAL.Models
{
    public class Membership : BaseEntity
    {

        // FKs to both sides of the relationship
        public Member Member { get; set; } 
        public int MemberId { get; set; }

        public Plan Plan { get; set; } 
        public int PlanId { get; set; }

        // StartDate => CreatedAt
        public DateTime EndDate { get; set; }

        // ReadOnly property 
        // EF Core By default ignores properties without setters, so this won't be mapped to the database
        public string Status => EndDate > DateTime.Now ? "Active" : "Expired";
        public bool IsActive => EndDate > DateTime.Now;
    }
}
