

using GymSystem.DAL.Models.Enums;

namespace GymSystem.DAL.Models
{
    public class Trainer : GymUser
    {
        public Specialty Specialty { get; set; }

        // CreatedAt of BaseEntity => HireDate 

        #region Relationships

        public ICollection<Session> Sessions { get; set; } 

        #endregion
    }
}
