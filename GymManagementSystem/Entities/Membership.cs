using System.ComponentModel.DataAnnotations.Schema;

namespace GymManagementSystem.Entities
{
    public class Membership : BaseEntity
    {
        public Member member { get; set; }
        public int MemberId { get; set; }

        public Plan plan { get; set; }  
        public int PlanId { get; set; }

        public DateTime StartDate  { get; set; }
        public DateTime EndDate  { get; set; }

       // [NotMapped]
        public String Status => StartDate > DateTime.Now ? "Upcomming" : EndDate > DateTime.Now ? "Active" : "Expired";
    }
}
