using BrandService.Application.Interfaces.Metrics;
using System.Diagnostics.Metrics;

namespace BrandService.Infrastructure.Observability;

public sealed class BrandServiceMetrics : IDisposable, IBrandMetrics
{
    public const string MeterName = "BrandService";
    private readonly Meter _meter;

    private readonly Counter<long> _brandsSubmitedForModeration;
    private readonly Counter<long> _brandsCreatedAproved;
    private readonly Counter<long> _brandsAproved;
    private readonly Counter<long> _brandsRejected;
    private readonly Counter<long> _brandsUpdated;
    private readonly Counter<long> _brandsActivated;
    private readonly Counter<long> _brandsDeactivated;
    private readonly Counter<long> _brandsDeleted;
    private int _activeBrandsCount_value;
    private readonly ObservableGauge<int> _activeBrandsCount;

    private readonly Counter<long> _snapshotNotFound;
    private readonly Counter<long> _snapshotOutdated;

    private readonly Counter<long> _cacheHits;
    private readonly Counter<long> _cacheMisses;
    private readonly Counter<long> _cacheInvalidations;

    private readonly Counter<long> _handlerErrors;
    private readonly Histogram<double> _handlerDuration;

    public BrandServiceMetrics()
    {
        _meter = new Meter(MeterName);

        _brandsSubmitedForModeration = _meter.CreateCounter<long>(
           "brand.submited_for_moderation");

        _brandsCreatedAproved = _meter.CreateCounter<long>(
            "brand.created_aproved");

        _brandsAproved = _meter.CreateCounter<long>(
           "brand.aproved");

        _brandsRejected = _meter.CreateCounter<long>(
           "brand.rejected");

        _brandsUpdated = _meter.CreateCounter<long>(
            "brand.updated");

        _brandsActivated = _meter.CreateCounter<long>(
           "brand.activated");

        _brandsDeactivated = _meter.CreateCounter<long>(
           "brand.deactivated");

        _brandsDeleted = _meter.CreateCounter<long>(
            "brand.deleted");

        _activeBrandsCount = _meter.CreateObservableGauge(
            "brand.active",
            () => _activeBrandsCount_value);

        _snapshotNotFound = _meter.CreateCounter<long>(
            "brand.snapshots.not_found",
            description: "Snapshot missing when projection event arrived — possible race condition");

        _snapshotOutdated = _meter.CreateCounter<long>(
            "brand.snapshots.outdated",
            description: "Projection update skipped because incoming version is stale");

        _cacheHits = _meter.CreateCounter<long>(
            "brand.cache.hits");

        _cacheMisses = _meter.CreateCounter<long>(
            "brand.cache.misses");

        _cacheInvalidations = _meter.CreateCounter<long>(
            "brand.cache.invalidations",
            description: "Number of RemoveByTag operations triggered");

        _handlerErrors = _meter.CreateCounter<long>(
            "brand.handlers.errors");

        _handlerDuration = _meter.CreateHistogram<double>(
            "brand.handlers.duration",
            unit: "ms");
    }

    public void RecordBrandSubmitedForModeration() => _brandsSubmitedForModeration.Add(1);

    public void RecordBrandCreatedAproved() => _brandsCreatedAproved.Add(1);

    public void RecordBrandApproved() => _brandsAproved.Add(1);

    public void RecordBrandRejected() => _brandsRejected.Add(1);

    public void RecordBrandUpdated() => _brandsUpdated.Add(1);

    public void RecordBrandActivated() => _brandsActivated.Add(1);

    public void RecordBrandDeactivated() => _brandsDeactivated.Add(1);

    public void RecordBrandDeleted() => _brandsDeleted.Add(1);


    public void SetActiveBrandsCount(int count) =>
        _activeBrandsCount_value = count;

    public void RecordSnapshotNotFound(string snapshotType) =>
       _snapshotNotFound.Add(1, new KeyValuePair<string, object?>("type", snapshotType));

    public void RecordSnapshotOutdated(string snapshotType) =>
        _snapshotOutdated.Add(1, new KeyValuePair<string, object?>("type", snapshotType));

    public void RecordCacheHitOrMiss(string cacheKeyPrefix, bool wasHit)
    {
        if (wasHit)
            _cacheHits.Add(1, new KeyValuePair<string, object?>("key_prefix", cacheKeyPrefix));
        else
            _cacheMisses.Add(1, new KeyValuePair<string, object?>("key_prefix", cacheKeyPrefix));
    }

    public void RecordCacheInvalidation(string tag) =>
        _cacheInvalidations.Add(1, new KeyValuePair<string, object?>("tag_type", tag));

    public void RecordHandlerError(string handlerName, string handlerType) =>
        _handlerErrors.Add(1,
            new KeyValuePair<string, object?>("handler", handlerName),
            new KeyValuePair<string, object?>("type", handlerType));

    public void RecordHandlerDuration(double ms, string handlerName, string handlerType) =>
        _handlerDuration.Record(ms,
            new KeyValuePair<string, object?>("handler", handlerName),
            new KeyValuePair<string, object?>("type", handlerType));

    public void Dispose() => _meter.Dispose();
}