using System.ComponentModel.DataAnnotations;

namespace WireframeApi.Requests
{
    /// <summary>
    /// Represents the payload for updating a user's phone number.
    /// </summary>
    public class PhoneUpdateRequest
    {
        [Required]
        [Phone]
        public string OldPhoneNumber { get; set; }

        [Required]
        [Phone]
        public string NewPhoneNumber { get; set; }
    }
}