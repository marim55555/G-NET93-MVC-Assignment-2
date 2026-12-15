using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.MemberShipViewModels
{
    public class CreateMembershipViewModel
    {

        [Display(Name = "Plan")]
        [Range(1 ,9999 , ErrorMessage ="Range must be between 1 , 9999") ]
        public int PlanId { get; set; }


        [Display(Name = "Member")]
        [Range(1, 9999, ErrorMessage = "Range must be between 1 , 9999")]
        public int MemberId { get; set; }


        [Required(ErrorMessage ="StarDate Requiered")]
        [Display(Name ="Start Date" )]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }


    }
}
