using BrandService.Application.Interfaces.Metrics;
using BrandService.Domain.Exceptions;
using MediatR;
using System.Diagnostics;

namespace BrandService.Infrastructure.Behaviours;

public sealed class TracingBehaviour<TRequest, TResponse>(
    IBrandMetrics metrics)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public static readonly ActivitySource Source =
        new("BrandService");

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var handlerName = typeof(TRequest).Name;

        var spanName = handlerName.Contains("Query")
            ? $"query.{handlerName}"
            : handlerName.Contains("Projection") || handlerName.Contains("Snapshot")
                ? $"projection.{handlerName}"
                : $"command.{handlerName}";

        using var activity = Source.StartActivity(spanName)
            ?.SetTag("handler", handlerName);

        var sw = Stopwatch.StartNew();
        try
        {
            var response = await next(cancellationToken);
            activity?.SetStatus(ActivityStatusCode.Ok);
            return response;
        }
        catch (Exception ex)
        {
            activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
            activity?.AddException(ex);

            if (ex is not IExpectedException)
                metrics.RecordHandlerError(handlerName, spanName[..spanName.IndexOf('.')]);

            throw;
        }
        finally
        {
            metrics.RecordHandlerDuration(
                sw.Elapsed.TotalMilliseconds,
                handlerName,
                spanName[..spanName.IndexOf('.')]);
        }
    }
}