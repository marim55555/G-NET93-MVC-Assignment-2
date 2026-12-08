namespace GymManagementSystem.ViewModels.MemberViewModels
{
    public class MemberDetailsViewModel
    {
        public int Id { get; set; }
        public String Phone { get; set; } = default!;
        public String Name { get; set; } = default!;
        public String Gender { get; set; } = default!;
        public String Email { get; set; } = default!;
        public String DateofBirth { get; set; } = default!;
        public String Address { get; set; } = default!;
        public String? MembershipStartDate { get; set; }
        public String? MembershipEndDate { get; set; }
        public String? PlanName { get; set; }
        public String? MembershipStatus { get; set; }




    }
}
