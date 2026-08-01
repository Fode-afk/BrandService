using BrandService.Domain.Errors;
using migApp.Shared.Domain.Primitives;
using migApp.Shared.Results;
using System.Text.RegularExpressions;
using static migApp.Shared.Results.ResultFactory;

namespace BrandService.Domain.ValueObjects;

public sealed partial class BrandName : ValueObject
{
    public static int MinLength => 2;
    public static int MaxLength => 150;

    public string Value { get; }

    private BrandName(string value)
    {
        Value = value;
    }

    public static IResult<BrandName> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return Fail<BrandName>(BrandNameErrors.NullOrEmpty());

        value = Normalize(value);

        if (value.Length < MinLength)
            return Fail<BrandName>(BrandNameErrors.TooShort(MinLength));

        if (value.Length > MaxLength)
            return Fail<BrandName>(BrandNameErrors.TooLong(MaxLength));

        return Ok(new BrandName(value));
    }

    private static string Normalize(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return string.Empty;

        value = value.Trim();

        value = NormalizeRegex().Replace(value, " ");

        return value;
    }

    [GeneratedRegex(@"\s+")]
    private static partial Regex NormalizeRegex();

    public override IEnumerable<object> GetAtomicValues()
    {
        yield return Value;
    }

    public override string ToString() => Value;

    public static implicit operator string(BrandName brandName) => brandName.ToString();
}