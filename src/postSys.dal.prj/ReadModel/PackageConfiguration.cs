using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PostSys.ReadModels;
using PostSys.ReadModels.Contracts;

namespace PostSys.Dal.ReadModel;

/// <summary>EF-конфигурация read-model <see cref="Package"/>.</summary>
public class PackageConfiguration : IEntityTypeConfiguration<Package>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Package> builder)
    {
        builder.ToTable("packages").HasKey(p => p.Id);
        builder.Property(c => c.Id).HasColumnName("package_id");

        builder.OwnsOne(p => p.Dimensions, dimensionBuilder =>
        {
            dimensionBuilder.Property(d => d.Length).HasColumnName("package_length");
            dimensionBuilder.Property(d => d.Width).HasColumnName("package_width");
            dimensionBuilder.Property(d => d.Height).HasColumnName("package_height");
            dimensionBuilder.Property(d => d.Weight).HasColumnName("package_weight");
        });

        builder.OwnsOne(p => p.Address, addressBuilder =>
        {
            addressBuilder.Property(a => a.City).HasColumnName("package_city");
            addressBuilder.Property(a => a.Street).HasColumnName("package_street");
            addressBuilder.Property(a => a.Building).HasColumnName("package_building");
            addressBuilder.Property(a => a.Apartment).HasColumnName("package_apartment");
            addressBuilder.Property(a => a.Longitude).HasColumnName("package_longitude");
            addressBuilder.Property(a => a.Latitude).HasColumnName("package_latitude");
        });

        builder.Property(p => p.Status).HasConversion(
            v => v.ToString(),
            v => Enum.Parse<PackageStatus>(NormalizeLegacyStatus(v), true)
        ).HasColumnName("package_status").IsRequired();

        builder.Property(p => p.PackageClientId).HasColumnName("package_client_id").IsRequired();
        builder.Property(p => p.RecipientClientId).HasColumnName("package_recipient_client_id").IsRequired();
        builder.Property(p => p.PackagePostmanId).HasColumnName("package_postman_id");
    }

    private static string NormalizeLegacyStatus(string value)
        => string.Equals(value, "End", StringComparison.OrdinalIgnoreCase) ? nameof(PackageStatus.Delivered) : value;
}
