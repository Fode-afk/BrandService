namespace BrandService.Application.Interfaces.Metrics;

public interface IBrandMetrics
{
    void RecordBrandSubmitedForModeration();
    void RecordBrandCreatedAproved();
    void RecordBrandApproved();
    void RecordBrandRejected();
    void RecordBrandUpdated();
    void RecordBrandActivated();
    void RecordBrandDeactivated();
    void RecordBrandDeleted();
    void SetActiveBrandsCount(int count);
    void RecordCacheHitOrMiss(string cacheKeyPrefix, bool wasHit);
    void RecordCacheInvalidation(string tag);
    void RecordSnapshotNotFound(string snapshotType);
    void RecordSnapshotOutdated(string handlerName);
    void RecordHandlerError(string handlerName, string handlerType);
    void RecordHandlerDuration(double ms, string handlerName, string handlerType);
}