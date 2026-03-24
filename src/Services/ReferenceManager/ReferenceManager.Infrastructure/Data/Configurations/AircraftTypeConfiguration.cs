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
    /// AircraftType entity konfigürasyonu
    /// </summary>
    public class AircraftTypeConfiguration : IEntityTypeConfiguration<AircraftType>
    {
        public void Configure(EntityTypeBuilder<AircraftType> builder)
        {
            builder.ToTable("AircraftTypes");

            // Primary Key
            builder.HasKey(x => x.Id);

            // Properties
            builder.Property(x => x.Id)
                .HasColumnType("char(36)");

            builder.Property(x => x.TypeCode)
                .IsRequired()
                .HasMaxLength(4);

            builder.Property(x => x.IcaoCode)
                .HasMaxLength(4);

            builder.Property(x => x.Manufacturer)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.Model)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.Category)
                .HasMaxLength(50);

            builder.Property(x => x.Status)
                .HasConversion<int>()
                .HasDefaultValue(Domain.Enums.EntityStatus.Active);

            builder.Property(x => x.CreatedAt)
                .IsRequired();

            builder.Property(x => x.CreatedBy)
                .HasColumnType("char(36)");

            builder.Property(x => x.UpdatedBy)
                .HasColumnType("char(36)");

            // Indexes
            builder.HasIndex(x => x.TypeCode)
                .IsUnique()
                .HasDatabaseName("IX_AircraftTypes_TypeCode");

            builder.HasIndex(x => x.Manufacturer)
                .HasDatabaseName("IX_AircraftTypes_Manufacturer");

            builder.HasIndex(x => x.Status)
                .HasDatabaseName("IX_AircraftTypes_Status");
        }
    }
}
