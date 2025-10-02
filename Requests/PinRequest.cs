using System.ComponentModel.DataAnnotations;

namespace WireframeApi.Requests
{
    /// <summary>
    /// Represents the payload for confirming a user's login PIN.
    /// </summary>
    public class PinRequest
    {
        [Required]
        [Phone]
        public string PhoneNumber { get; set; }

        [Required]
        [StringLength(6, MinimumLength = 6)]
        public string Pin { get; set; }
    }
}