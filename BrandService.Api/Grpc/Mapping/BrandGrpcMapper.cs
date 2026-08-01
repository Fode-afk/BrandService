using BrandService.Api.Grpc.V1.Protos;
using BrandService.Application.Features.Commands.CreateApprovedBrand;
using BrandService.Application.Features.Commands.SubmitBrandForModeration;
using BrandService.Application.Features.Commands.UpdateBrandInfo;

namespace BrandService.Api.Grpc.Mapping;

public static class BrandGrpcMapper
{
    public static SubmitBrandForModerationCommand ToSubmitCommand(this SubmitBrandForModerationRequest request) =>
        new(
            Guid.Parse(request.SubmittedByVendorId), 
            Name: request.Name,
            Slug: request.Slug,
            request.HasLogo ? request.Logo : null,
            request.HasCountry ? request.Country : null,
            request.HasTrademarkNumber ? request.TrademarkNumber : null);

    public static CreateApprovedBrandCommand ToCreateCommand(this CreateApprovedBrandRequest request) =>
        new(
            Guid.Parse(request.ApprovedByModeratorId),
            Name: request.Name,
            Slug: request.Slug,
            request.HasLogo ? request.Logo : null,
            request.HasCountry ? request.Country : null,
            request.HasTrademarkNumber ? request.TrademarkNumber : null);

    public static UpdateBrandInfoCommand ToUpdateInfoCommand(this UpdateBrandInfoRequest request) =>
        new(
            Guid.Parse(request.BrandId),
            request.HasVendorId ? Guid.Parse(request.VendorId) : null,
            request.HasModeratorId ? Guid.Parse(request.ModeratorId) : null,
            request.Name,
            Slug: request.Slug,
            request.HasLogo ? request.Logo : null,
            request.HasCountry ? request.Country : null,
            request.HasTrademarkNumber ? request.TrademarkNumber : null);
}