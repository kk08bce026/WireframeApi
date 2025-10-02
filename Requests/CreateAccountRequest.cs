using System.ComponentModel.DataAnnotations;

namespace WireframeApi.Requests
{
    public class CreateAccountRequest
    {
        [Required]
        public string FullName { get; set; }

        [Required]
        [MaxLength(12)]
        public string ICNumber { get; set; }

        [Required]
        [Phone]
        public string PhoneNumber { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}