    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata.Builders;
    using IdentityService.API.Data.Models.Entities;
    using global::IdentityService.API.Data.Models.Entities;

    namespace IdentityService.API.Data.Seeds;

    /// <summary>
    /// Varsayılan kullanıcı seed data - Okan Topdemir (Admin)
    /// Login: 5343579224 / okan1234
    /// </summary>
    public class DefaultUserSeed : IEntityTypeConfiguration<AppUser>
    {
        public static readonly Guid OkanTopdemirUserId = Guid.Parse("a1b2c3d4-e5f6-7890-abcd-ef1234567890");

        // okan1234 şifresinin PBKDF2 hash'i
        private const string HashedPassword = "100000.ghTbF4nix4uzwoUDQRONug==.hDK3u3gXE5vSD0t99z92vl9niHLKH6K0/e6Wh6v1giI=";

        public void Configure(EntityTypeBuilder<AppUser> builder)
        {
            builder.HasData(
                new AppUser
                {
                    Id = OkanTopdemirUserId,
                    PhoneNumber = "905343579224",
                    PasswordHash = HashedPassword,
                    FullName = "Okan Topdemir",
                    IsActive = true,
                    IsPhoneVerified = true,
                    CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    LastLoginAt = null,
                    FailedLoginAttempts = 0,
                    LockoutEnd = null
                }
            );
        }
    }


