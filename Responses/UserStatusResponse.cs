namespace WireframeApi.Responses
{
    public class UserStatusResponse
    {
        public bool IsOtpVerified { get; set; }
        public bool IsEmailVerified { get; set; }
        public bool HasAgreedToPrivacyPolicy { get; set; }
        public string Role { get; set; } = string.Empty;
        public bool IsBiometricEnabled { get; set; } // optional
    }
}