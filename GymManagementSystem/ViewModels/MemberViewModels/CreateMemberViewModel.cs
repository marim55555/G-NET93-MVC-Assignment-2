using GymManagementSystem.Entities;
using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.MemberViewModels
{
    public class CreateMemberViewModel
    {


        [Required(ErrorMessage = "Uploading photo is Requirde")]
        [Display(Name = "Photo")]
        public IFormFile Photofile { get; set; } = default!;


        [Required(ErrorMessage ="Name is required")]
        [StringLength(50,MinimumLength =2, ErrorMessage = "Name cannot exceed 50 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name can only contain letters and spaces")]
        public String Name { get; set; } = default!;


        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public String Email { get; set; } = default!;


        [Required(ErrorMessage = "Phone is required")]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"(010|011|012|015)\d{8}$", ErrorMessage = "Invalid phone number format")]
        public String Phone { get; set; } = default!;


        [Required(ErrorMessage ="Date of birth is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateOnly DateOfBirth { get; set; } 


        [Required(ErrorMessage = "Gender is required")]
        [EnumDataType(typeof(Gender))]
        public Gender Gender { get; set; } 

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
