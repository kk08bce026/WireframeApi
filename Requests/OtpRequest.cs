using System.ComponentModel.DataAnnotations;

namespace WireframeApi.Requests
{
    /// <summary>
    /// Represents the payload for OTP verification.
    /// </summary>
    public class OtpRequest
    {
        [Required]
        [Phone]
        public string PhoneNumber { get; set; }

        [Required]
        [StringLength(4, MinimumLength = 4)]
        public string Otp { get; set; }
    }
}