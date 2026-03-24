using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using ReferenceManager.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReferenceManager.Infrastructure.Data.Configurations
{
    /// <summary>
    /// Route entity konfigürasyonu
    /// </summary>
    public class RouteConfiguration : IEntityTypeConfiguration<Route>
    {
        public void Configure(EntityTypeBuilder<Route> builder)
        {
            builder.ToTable("Routes");

            // Primary Key
            builder.HasKey(x => x.Id);

            // Properties
            builder.Property(x => x.Id)
                .HasColumnType("char(36)");

            builder.Property(x => x.OriginStationId)
                .IsRequired()
                .HasColumnType("char(36)");

            builder.Property(x => x.DestinationStationId)
                .IsRequired()
                .HasColumnType("char(36)");

            builder.Property(x => x.RouteCode)
                .IsRequired()
                .HasMaxLength(10);

            builder.Property(x => x.Status)
                .HasConversion<int>()
                .HasDefaultValue(Domain.Enums.EntityStatus.Active);

            builder.Property(x => x.CreatedAt)
                .IsRequired();

            builder.Property(x => x.CreatedBy)
                .HasColumnType("char(36)");

            builder.Property(x => x.UpdatedBy)
                .HasColumnType("char(36)");

            // Relationships
            builder.HasOne(x => x.OriginStation)
                .WithMany(x => x.OriginRoutes)
                .HasForeignKey(x => x.OriginStationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.DestinationStation)
                .WithMany(x => x.DestinationRoutes)
                .HasForeignKey(x => x.DestinationStationId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            builder.HasIndex(x => x.RouteCode)
                .IsUnique()
                .HasDatabaseName("IX_Routes_RouteCode");

            builder.HasIndex(x => new { x.OriginStationId, x.DestinationStationId })
                .IsUnique()
                .HasDatabaseName("IX_Routes_Origin_Destination");

            builder.HasIndex(x => x.OriginStationId)
                .HasDatabaseName("IX_Routes_OriginStationId");

            builder.HasIndex(x => x.DestinationStationId)
                .HasDatabaseName("IX_Routes_DestinationStationId");

            builder.HasIndex(x => x.Status)
                .HasDatabaseName("IX_Routes_Status");
        }
    }
}
