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
    /// FlightType entity konfigürasyonu
    /// </summary>
    public class FlightTypeConfiguration : IEntityTypeConfiguration<FlightType>
    {
        public void Configure(EntityTypeBuilder<FlightType> builder)
        {
            builder.ToTable("FlightTypes");

            // Primary Key
            builder.HasKey(x => x.Id);

            // Properties
            builder.Property(x => x.Id)
                .HasColumnType("char(36)");

            builder.Property(x => x.Code)
                .IsRequired()
                .HasMaxLength(10);

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.Description)
                .HasMaxLength(200);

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
            builder.HasIndex(x => x.Code)
                .IsUnique()
                .HasDatabaseName("IX_FlightTypes_Code");

            builder.HasIndex(x => x.SortOrder)
                .HasDatabaseName("IX_FlightTypes_SortOrder");

            builder.HasIndex(x => x.Status)
                .HasDatabaseName("IX_FlightTypes_Status");
        }
    }

}
