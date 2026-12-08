using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PostSys.Domain.Abstractions;
using PostSys.Domain.Clients;
using PostSys.Domain.Contracts;
using PostSys.Domain.Packages;
using PostSys.Domain.Postmen;

namespace PostSys.Dal.Persistence.Packages;

/// <summary>Представляет конфигурацию для типа <see cref="Package"/>.</summary>
public class PackageConfiguration : IEntityTypeConfiguration<Package>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Package> builder)
    {
        builder.ToTable("packages").HasKey(p => p.Id);
        builder.Property(p => p.Id).HasColumnName("package_id");
        builder.Ignore(nameof(AggregateRoot.DomainEvents));

        builder.OwnsOne(p => p.Dimensions, dimensionBuilder =>
        {
            dimensionBuilder.Property(d => d.Length).HasColumnName("package_length");
            dimensionBuilder.Property(d => d.Width).HasColumnName("package_width");
            dimensionBuilder.Property(d => d.Height).HasColumnName("package_height");
            dimensionBuilder.Property(d => d.Weight).HasColumnName("package_weight").IsRequired();
        });

        builder.OwnsOne(p => p.Address, addressBuilder =>
        {
            addressBuilder.Property(a => a.City).HasColumnName("package_city").HasMaxLength(128).IsRequired();
            addressBuilder.Property(a => a.Street).HasColumnName("package_street").HasMaxLength(256).IsRequired();
            addressBuilder.Property(a => a.Building).HasColumnName("package_building").HasMaxLength(64).IsRequired();
            addressBuilder.Property(a => a.Apartment).HasColumnName("package_apartment").HasMaxLength(32);
            addressBuilder.Property(a => a.Longitude).HasColumnName("package_longitude").IsRequired();
            addressBuilder.Property(a => a.Latitude).HasColumnName("package_latitude").IsRequired();
        });

        builder.OwnsOne(p => p.Status, statusBuilder =>
        {
            statusBuilder
                .Property(a => a.Value)
                .HasColumnName("package_status")
                .HasConversion(
                    v => v.ToString(),
                    v => Enum.Parse<PackageStatus>(v, true))
                .IsRequired();
        });

        builder.Property(p => p.PackageClientId).HasColumnName("package_client_id").IsRequired();
        builder.Property(p => p.RecipientClientId).HasColumnName("package_recipient_client_id").IsRequired();
        builder.Property(p => p.PackagePostmanId).HasColumnName("package_postman_id");

        builder
            .HasOne<Client>()
            .WithMany()
            .HasForeignKey(p => p.PackageClientId)
            .OnDelete(DeleteBehavior.NoAction);

        builder
            .HasOne<Client>()
            .WithMany()
            .HasForeignKey(p => p.RecipientClientId)
            .OnDelete(DeleteBehavior.NoAction);

        builder
            .HasOne<Postman>()
            .WithMany()
            .HasForeignKey(p => p.PackagePostmanId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);
    }
}