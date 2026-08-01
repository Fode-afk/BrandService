using BrandService.Domain.Errors;
using migApp.Shared.Domain.Primitives;
using migApp.Shared.Results;
using static migApp.Shared.Results.ResultFactory;

namespace BrandService.Domain.ValueObjects;

public sealed class TrademarkNumber : ValueObject
{
    public static int MaxLength => 64;

    public string Value { get; }

    private TrademarkNumber(string value) => Value = value;

    public static IResult<TrademarkNumber> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return Fail<TrademarkNumber>(TrademarkNumberErrors.NullOrEmpty());

        value = value.Trim();

        if (value.Length > MaxLength)
            return Fail<TrademarkNumber>(TrademarkNumberErrors.TooLong(MaxLength));

        return Ok(new TrademarkNumber(value));
    }

    public override IEnumerable<object?> GetAtomicValues()
    {
        yield return Value;
    }

    public override string ToString() => Value;

    public static implicit operator string(TrademarkNumber number) => number.ToString();
}
