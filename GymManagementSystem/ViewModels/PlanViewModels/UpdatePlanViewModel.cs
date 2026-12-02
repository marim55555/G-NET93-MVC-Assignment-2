using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.PlanViewModels
{
    public class UpdatePlanViewModel
    {
        [Display(Name = "Plan ")]
        public String PlanName { get; set; }

        [Display(Name = "Duration [in Days]")]
        [Required(ErrorMessage = "Duration Days is required")]
        [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days")]
        public int DurationDays { get; set; }


        [StringLength(200, MinimumLength = 5, ErrorMessage = "Description must be between 5 and 200 characters long")]
        [Required(ErrorMessage = "Description is required")]
        public String Description { get; set; }

        [Display(Name = "Price[EGP]")]
        [Range(0.01, 10000, ErrorMessage = "Price must be between 0.01 and 10000")]
        public Decimal Price  { get; set; }
    }
}
