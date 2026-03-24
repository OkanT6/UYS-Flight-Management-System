namespace IdentityService.API.Data.Models.Entities
{
    public class AppUser
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        //public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty; // 🆕 Telefon numarası

        public string PasswordHash { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        //public bool IsEmailVerified { get; set; } = false; // 🆕

        public bool IsPhoneVerified { get; set; } = false; // 🆕

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? LastLoginAt { get; set; }

        public int FailedLoginAttempts { get; set; } = 0;

        public DateTime? LockoutEnd { get; set; }

        // Navigation property
        public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    }
}
