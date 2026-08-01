using BrandService.Domain.Models;
using BrandService.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BrandService.Infrastructure.Data.Configurations;

internal sealed class BrandConfiguration : IEntityTypeConfiguration<Brand>
{
    public void Configure(EntityTypeBuilder<Brand> builder)
    {
        builder.ToTable("Brands", Schemas.BrandWrite);

        builder.HasKey(x => x.Id);

        builder.HasIndex(x => x.ApprovedByModeratorId);
        builder.HasIndex(x => x.Slug).IsUnique();
        builder.HasIndex(x => x.IsActive);

        builder.Property(x => x.Name)
            .HasConversion(
                name => name.Value,
                value => BrandName.Create(value).Value)
            .HasMaxLength(BrandName.MaxLength);

        builder.Property(x => x.Slug)
            .HasConversion(
                slug => slug.Value,
                value => Slug.Create(value).Value)
            .HasMaxLength(Slug.MaxLength);

        builder.Property(x => x.Logo)
            .HasConversion(
                imageUrl => imageUrl == null ? null : imageUrl.Value,
                value => value == null ? null : ImageUrl.Create(value).Value);

        builder.Property(x => x.Country)
            .HasConversion(
                code => code == null ? null : code.Value,
                value => value == null ? null : CountryCode.Create(value).Value);

        builder.Property(x => x.TrademarkNumber)
            .HasConversion(
                trademark => trademark == null ? null : trademark.Value,
                value => value == null ? null : TrademarkNumber.Create(value).Value)
            .HasMaxLength(TrademarkNumber.MaxLength);

        builder.Property(p => p.Status)
            .HasConversion<string>()
            .HasMaxLength(100);

        builder.Property(x => x.RejectionReason)
            .HasConversion(
                reason => reason == null ? null : reason.Value,
                value => value == null ? null : RejectionReason.Create(value).Value)
            .HasMaxLength(RejectionReason.MaxLength);

        builder.Property(x => x.RowVersion)
            .IsRowVersion()
            .IsConcurrencyToken();

        builder.Property(x => x.Version)
            .IsRequired();

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
