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
    /// Airline entity konfigürasyonu
    /// </summary>
    public class AirlineConfiguration : IEntityTypeConfiguration<Airline>
    {
        public void Configure(EntityTypeBuilder<Airline> builder)
        {
            builder.ToTable("Airlines");

            // Primary Key
            builder.HasKey(x => x.Id);

            // Properties
            builder.Property(x => x.Id)
                .HasColumnType("char(36)");

            builder.Property(x => x.IcaoCode)
                .IsRequired()
                .HasMaxLength(3);

            builder.Property(x => x.IataCode)
                .IsRequired()
                .HasMaxLength(2);

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.Country)
                .HasMaxLength(50);

            builder.Property(x => x.LogoUrl)
                .HasMaxLength(500);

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
                .HasDatabaseName("IX_Airlines_IcaoCode");

            builder.HasIndex(x => x.IataCode)
                .IsUnique()
                .HasDatabaseName("IX_Airlines_IataCode");

            builder.HasIndex(x => x.Status)
                .HasDatabaseName("IX_Airlines_Status");
        }
    }
}
