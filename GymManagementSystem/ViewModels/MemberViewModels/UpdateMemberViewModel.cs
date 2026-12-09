using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.MemberViewModels
{
    public class UpdateMemberViewModel
    {


        public String Name { get; set; } = default!;


        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public String Email { get; set; } = default!;


        [Required(ErrorMessage = "Phone is required")]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"(010|011|012|015)\d{8}$", ErrorMessage = "Invalid phone number format")]
        public String Phone { get; set; } = default!;


        [Required(ErrorMessage = "Building number is required")]
        [Display(Name = "Building NO.")]
        public int BuildingNumber { get; set; }


        [Required(ErrorMessage = "City is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "City cannot exceed 50 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City can only contain letters and spaces")]

        public String City { get; set; } = default!;


        [Required(ErrorMessage = "Street is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Street cannot exceed 50 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Street can only contain letters and spaces")]

        public String Street { get; set; } = default!;

    }
}
