using BrandService.Domain.Contexts;
using BrandService.Domain.DomainEvents;
using BrandService.Domain.Enums;
using BrandService.Domain.Primitives;
using BrandService.Domain.RequestData;
using BrandService.Domain.Specifications.Brand;
using BrandService.Domain.ValueObjects;
using migApp.Shared.Results;
using static migApp.Shared.Results.ResultFactory;

namespace BrandService.Domain.Models;

public sealed class Brand : AggregateRoot
{
    private Brand(
        Guid id,
        BrandName name,
        Slug slug,
        ImageUrl? logo,
        CountryCode? country,
        TrademarkNumber? trademarkNumber,
        Guid? submittedByVendorId,
        BrandStatus status,
        bool isActive,
        DateTimeOffset createdAt) : base(id)
    {
        Name = name;
        Slug = slug;
        Logo = logo;
        Country = country;
        TrademarkNumber = trademarkNumber;
        SubmittedByVendorId = submittedByVendorId;
        Status = status;
        IsActive = isActive;
        CreatedAt = createdAt;
    }

    public BrandName Name { get; private set; }
    public Slug Slug { get; private set; }
    public ImageUrl? Logo { get; private set; }
    public CountryCode? Country { get; private set; }
    public TrademarkNumber? TrademarkNumber { get; private set; }

    public Guid? SubmittedByVendorId { get; private set; }

    public BrandStatus Status { get; private set; }

    public bool IsActive { get; private set; }

    public bool IsDeleted => DeletedAt.HasValue;
    public DateTimeOffset? DeletedAt { get; private set; }

    public Guid? ApprovedByModeratorId { get; private set; }
    public DateTimeOffset? ApprovedAt { get; private set; }

    public RejectionReason? RejectionReason { get; private set; }
    public DateTimeOffset? RejectedAt { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }

    public bool IsAssignable => Status == BrandStatus.Approved && IsActive && !IsDeleted;

    public static IResult<Brand> SubmitForModeration(
        BrandSubmitForModerationContext ctx,
        SubmitBrandForModerationData data,
        Guid submittedByVendorId,
        DateTimeOffset now)
    {
        var result = BrandSubmitForModerationSpecification.Spec.IsSatisfiedBy(ctx);
        if (result.IsFailure)
            return Fail<Brand>(result.Error);

        var brand = new Brand(
            Guid.NewGuid(),
            data.Name,
            data.Slug, 
            data.Logo, 
            data.Country, 
            data.TrademarkNumber,
            submittedByVendorId,
            BrandStatus.PendingModeration,
            isActive: false, 
            now);

        brand.RaiseDomainEvent(new BrandCreatedDomainEvent(
            brand.Id,
            brand.Name,
            brand.Slug, 
            brand.IsAssignable,
            brand.Version));

        return Ok(brand);
    }
    public static IResult<Brand> CreateApproved(
        CreateApprovedBrandData data,
        Guid approvedByModeratorId,
        DateTimeOffset now)
    {
        var brand = new Brand(
            Guid.NewGuid(),
            data.Name,
            data.Slug,
            data.Logo,
            data.Country,
            data.TrademarkNumber,
            submittedByVendorId: null,
            BrandStatus.Approved, 
            isActive: true,
            now)
        {
            ApprovedByModeratorId = approvedByModeratorId,
            ApprovedAt = now
        };

        brand.RaiseDomainEvent(new BrandCreatedDomainEvent(
            brand.Id,
            brand.Name,
            brand.Slug,
            brand.IsAssignable,
            brand.Version));

        return Ok(brand);
    }

    internal static IResult<Brand> CreateWithId(
        Guid id,
        BrandName name,
        Slug slug,
        ImageUrl? logo,
        CountryCode? country,
        TrademarkNumber? trademarkNumber,
        BrandStatus status,
        bool isActive,
        DateTimeOffset now)
    {
        var brand = new Brand(
            id,
            name, 
            slug,
            logo,
            country,
            trademarkNumber,
            submittedByVendorId: null, 
            status,
            isActive,
            now);

        brand.RaiseDomainEvent(new BrandCreatedDomainEvent(
            brand.Id,
            brand.Name,
            brand.Slug,
            brand.IsAssignable,
            brand.Version));

        return Ok(brand);
    }

    public IResult Approve(BrandApproveContext ctx, Guid moderatorId, DateTimeOffset now)
    {
        var result = BrandApproveSpecification.Spec.IsSatisfiedBy(ctx);
        if (result.IsFailure)
            return Fail<Brand>(result.Error);

        Status = BrandStatus.Approved;
        IsActive = true;
        ApprovedByModeratorId = moderatorId;
        ApprovedAt = now;
        UpdatedAt = now;

        IncreaseVersion();

        RaiseDomainEvent(new BrandApprovedDomainEvent(
            Id,
            IsActive,
            Version));

        return Ok();
    }

    public IResult Reject(BrandRejectContext ctx, RejectionReason rejectionReason, DateTimeOffset now)
    {
        var result = BrandRejectSpecification.Spec.IsSatisfiedBy(ctx);
        if (result.IsFailure)
            return Fail<Brand>(result.Error);

        Status = BrandStatus.Rejected;
        IsActive = false;
        RejectionReason = rejectionReason;
        RejectedAt = now;
        UpdatedAt = now;

        IncreaseVersion();

        RaiseDomainEvent(new BrandRejectedDomainEvent(
            Id,
            IsAssignable,
            Version));

        return Ok();
    }

    public IResult UpdateInfo(
        UpdateBrandInfoData data,
        DateTimeOffset now)
    {
        if (data.Name == Name &&
            data.Slug == Slug &&
            data.Logo == Logo &&
            data.Country == Country &&
            data.TrademarkNumber == TrademarkNumber)
            return Ok();

        Name = data.Name;
        Slug = data.Slug;
        Logo = data.Logo;
        Country = data.Country;
        TrademarkNumber = data.TrademarkNumber;
        UpdatedAt = now;

        IncreaseVersion();

        RaiseDomainEvent(new BrandInfoUpdatedDomainEvent(
            Id,
            Name,
            Slug, 
            Version));

        return Ok();
    }

    public IResult Activate(BrandActivateContext ctx, DateTimeOffset now)
    {
        var result = BrandActivateSpecification.Spec.IsSatisfiedBy(ctx);
        if (result.IsFailure)
            return Fail<Brand>(result.Error);

        if (IsActive)
            return Ok();

        IsActive = true;
        UpdatedAt = now;

        IncreaseVersion();

        RaiseDomainEvent(new BrandActivatedDomainEvent(
            Id, 
            IsAssignable,
            Version));

        return Ok();
    }

    public IResult Deactivate(BrandDeactivateContext ctx, DateTimeOffset now)
    {
        var result = BrandDeactivateSpecification.Spec.IsSatisfiedBy(ctx);
        if (result.IsFailure)
            return Fail<Brand>(result.Error);

        if (!IsActive)
            return Ok();

        IsActive = false;
        UpdatedAt = now;

        IncreaseVersion();

        RaiseDomainEvent(new BrandDeactivatedDomainEvent(
            Id, 
            IsAssignable,
            Version));

        return Ok();
    }

    public IResult Delete(DateTimeOffset now)
    {
        if (IsDeleted)
            return Ok();

        DeletedAt = now;
        IsActive = false;
        UpdatedAt = now;

        IncreaseVersion();

        RaiseDomainEvent(new BrandDeletedDomainEvent(Id));

        return Ok();
    }
}