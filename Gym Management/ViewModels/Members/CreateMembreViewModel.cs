using Gym_Management.Entites.Enums;
using System.ComponentModel.DataAnnotations;

namespace Gym_Management.ViewModels.Members
{
    public class CreateMembreViewModel
    {
        [Required(ErrorMessage = "Profile Photo Is Required")]
        [Display(Name = "Profile Photo")]
        public IFormFile PhotoFile { get; set; }
        [Required(ErrorMessage = "Name is Required")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Name Must Be Between 3 and 50 chars")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name can only contain letters amd spaces")]
        public string Name { get; set; } = default!;
        [Required(ErrorMessage = "Email is required")]
        [StringLength(100, ErrorMessage = "Email can't be longer than 100 chars")]
        [EmailAddress(ErrorMessage = "Invalid Email format")]
        public string Email { get; set; } = default!;
        [Required(ErrorMessage = "Phone is required")]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone Number must be valid as egyptian numbers")]
        public string Phone { get; set; } = default!;
        [Required(ErrorMessage = "Date Of Birth is Required !")]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }
        [Required(ErrorMessage = "Gender Is Required")]
        [EnumDataType(typeof(Gender),ErrorMessage = "Gender Is Required")]
        public Gender Gender { get; set; }
        [Required(ErrorMessage = "Building Number Is Required")]
        [Range(1,900,ErrorMessage ="Building Number Must Be Between 1 And 9000")]
        public int BuildingNumber { get; set; }
        [Required(ErrorMessage = "City Is Required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "City Must Be Between 2 And 100 Characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City Can Only Contain Letters And Spaces")]
        public string Street { get; set; } = default!;
        [Required(ErrorMessage = "Street Is Required")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "Street Must Be Between 2 And 150 Characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Street Can Only Contain Letters And Spaces")]
        public string City { get; set; } = default!;
    }
}
