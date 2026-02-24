using System.ComponentModel.DataAnnotations;

namespace Chucks_Kitchen.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty; // Never store plain passwords!

        public string? ReferralCode { get; set; }

        public bool IsVerified { get; set; } = false;

        public string? OtpCode { get; set; } // For the Email OTP logic

        public string Role { get; set; } = "Customer"; // "Customer" or "Admin"
    }
}
