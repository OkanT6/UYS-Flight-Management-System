using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using IdentityService.API.Data.Models.Entities;

namespace IdentityService.API.Data.Seeds;

public class RoleSeed : IEntityTypeConfiguration<AppRole>
{
    public static readonly Guid ViewerRoleId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid OperatorRoleId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    public static readonly Guid AdminRoleId = Guid.Parse("33333333-3333-3333-3333-333333333333");
    public static readonly Guid SuperAdminRoleId = Guid.Parse("44444444-4444-4444-4444-444444444444");

    public void Configure(EntityTypeBuilder<AppRole> builder)
    {
        builder.HasData(
            new AppRole
            {
                Id = ViewerRoleId,
                Name = "Viewer",
                Description = "Sadece görüntüleme yetkisine sahip kullanıcı",
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new AppRole
            {
                Id = OperatorRoleId,
                Name = "Operator",
                Description = "Uçuş operasyonlarını yönetebilen kullanıcı",
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new AppRole
            {
                Id = AdminRoleId,
                Name = "Admin",
                Description = "Tam yetkili sistem yöneticisi",
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new AppRole
            {
                Id = SuperAdminRoleId,
                Name = "SuperAdmin",
                Description = "Süper yönetici - Kullanıcı yönetimi ve rol atama yetkisi",
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}