using System.ComponentModel.DataAnnotations;

namespace WireframeApi.Models
{
    /// <summary>
    /// Represents a user entity in the system.
    /// Contains identity, contact, and role information.
    /// </summary>
    public class User
    {
        public int Id { get; set; }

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

        [Required]
        public UserRole Role { get; set; }

        [StringLength(6, MinimumLength = 6)]
        public string? Pin { get; set; } // or use int with [Range(1000, 9999)]

        /// <summary>
        /// One-time password used for account verification.
        /// </summary>
        [MaxLength(4)]
        public string? Otp { get; set; }

        /// <summary>
        /// Timestamp indicating when the OTP was generated.
        /// Used to determine expiration.
        /// </summary>
        public DateTime? OtpGeneratedAt { get; set; }

        public bool HasAgreedToPrivacyPolicy { get; set; }
        public DateTime? PrivacyPolicyAgreedAt { get; set; }

        /// <summary>
        /// Timestamp indicating when the user was migrated from legacy system.
        /// Null if user was registered directly.
        /// </summary>
        public DateTime? MigratedAt { get; set; }

        [MaxLength(4)]
        public string? EmailOtp { get; set; }

        public DateTime? EmailOtpGeneratedAt { get; set; }

        public bool IsOtpVerified { get; set; } = false;
        public bool IsEmailVerified { get; set; } = false;

        public bool IsBiometricEnabled { get; set; } = false;
    }
}