using System.ComponentModel.DataAnnotations;

namespace Customer.DTO
{
    public class CusomerDTO
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [EmailAddress]
        [Required]
        public string Email { get; set; }
        [Required]
        public string Phone { get; set; }
        public string Address { get; set; }
    }
}
