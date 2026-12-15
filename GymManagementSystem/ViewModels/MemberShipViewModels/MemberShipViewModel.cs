namespace GymManagementSystem.ViewModels.MemberShipViewModels
{
    public class MemberShipViewModel
    {
        public int Id { get; set; }
        public int MemberId { get; set; }
  

        public String memberName { get; set; } = default!;
        public String planName { get; set; } = default!;

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public String Status { get; set; } = default!; 

        public int RemainingDays => Math.Max(0, (int) Math.Ceiling((EndDate - DateTime.Now).TotalDays));





    }
}
