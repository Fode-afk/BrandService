using migApp.Shared.Results;

namespace BrandService.Domain.Specifications.Base;

public interface ISpecification<T>
{
    IResult IsSatisfiedBy(T candidate);
}