using UYS.Shared.DTOs.Auth; // OtpPurpose artık buradan gelecek


namespace IdentityService.API.Data.Models.Entities


{
    public class OtpCode
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string PhoneNumber { get; set; } = string.Empty;

        public string Code { get; set; } = string.Empty;

        public OtpPurpose Purpose { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime ExpiresAt { get; set; }

        public bool IsUsed { get; set; } = false;

        public DateTime? UsedAt { get; set; }

        public int AttemptCount { get; set; } = 0; // Yanlış deneme sayısı

        // İlişkili kullanıcı (opsiyonel - kayıt için null olabilir)
        public Guid? UserId { get; set; }
        public virtual AppUser? User { get; set; }
    }

}
