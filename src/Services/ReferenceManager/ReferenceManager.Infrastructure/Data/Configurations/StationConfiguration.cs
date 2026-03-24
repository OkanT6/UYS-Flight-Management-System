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
    /// Station entity konfigürasyonu
    /// </summary>
    public class StationConfiguration : IEntityTypeConfiguration<Station>
    {
        public void Configure(EntityTypeBuilder<Station> builder)
        {
            builder.ToTable("Stations");

            // Primary Key
            builder.HasKey(x => x.Id);

            // Properties
            builder.Property(x => x.Id)
                .HasColumnType("char(36)");

            builder.Property(x => x.IcaoCode)
                .IsRequired()
                .HasMaxLength(4);

            builder.Property(x => x.IataCode)
                .IsRequired()
                .HasMaxLength(3);

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.City)
                .HasMaxLength(50);

            builder.Property(x => x.Country)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.CountryCode)
                .HasMaxLength(2);

            builder.Property(x => x.Timezone)
                .HasMaxLength(50);

            builder.Property(x => x.Latitude)
                .HasPrecision(9, 6);

            builder.Property(x => x.Longitude)
                .HasPrecision(9, 6);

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
            builder.HasIndex(x => x.IcaoCode)
                .IsUnique()
                .HasDatabaseName("IX_Stations_IcaoCode");

            builder.HasIndex(x => x.IataCode)
                .IsUnique()
                .HasDatabaseName("IX_Stations_IataCode");

            builder.HasIndex(x => x.Country)
                .HasDatabaseName("IX_Stations_Country");

            builder.HasIndex(x => x.Status)
                .HasDatabaseName("IX_Stations_Status");
        }
    }
}
