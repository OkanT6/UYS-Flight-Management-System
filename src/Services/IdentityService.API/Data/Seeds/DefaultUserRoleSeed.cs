using IdentityService.API.Data.Models.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace IdentityService.API.Data.Seeds
{
    public class DefaultUserRoleSeed : IEntityTypeConfiguration<UserRole>
    {
        public void Configure(EntityTypeBuilder<UserRole> builder)
        {
            var seedDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            builder.HasData(
                // Viewer rolü
                new UserRole
                {
                    UserId = DefaultUserSeed.OkanTopdemirUserId,
                    RoleId = RoleSeed.ViewerRoleId,
                    AssignedAt = seedDate
                },
                // Operator rolü
                new UserRole
                {
                    UserId = DefaultUserSeed.OkanTopdemirUserId,
                    RoleId = RoleSeed.OperatorRoleId,
                    AssignedAt = seedDate
                },
                // Admin rolü
                new UserRole
                {
                    UserId = DefaultUserSeed.OkanTopdemirUserId,
                    RoleId = RoleSeed.AdminRoleId,
                    AssignedAt = seedDate
                },
                // SuperAdmin rolü
                new UserRole
                {
                    UserId = DefaultUserSeed.OkanTopdemirUserId,
                    RoleId = RoleSeed.SuperAdminRoleId,
                    AssignedAt = seedDate
                }
            );
        }
    }
}
