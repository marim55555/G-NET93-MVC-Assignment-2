namespace GymManagementSystem.Entities
{
    public class Member : GymUser
    {

        public  String ? Photo{ get; set; }
        public ICollection<Membership> MemberSubscriptions { get; set; } = default!; 


    }
}
