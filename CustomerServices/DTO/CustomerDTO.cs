using System.ComponentModel.DataAnnotations;

namespace CustomerServices.DTO
{
    public class CustomerDTO
    {
        [Required(ErrorMessage = "Name is required")]

        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required")]

        [EmailAddress(ErrorMessage = "Please enter e valid email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone number is required")]

        public string Phone { get; set; }
        public string Address { get; set; }

    }
}
