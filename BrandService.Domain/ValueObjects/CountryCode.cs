using BrandService.Domain.Errors;
using migApp.Shared.Domain.Primitives;
using migApp.Shared.Results;
using static migApp.Shared.Results.ResultFactory;

namespace BrandService.Domain.ValueObjects;

public sealed class CountryCode : ValueObject
{
    // ISO 3166-1 alpha-2. Не храним расширяемый список стран в самом VO —
    // это данные, не бизнес-правило домена; полная валидация "код существует
    // в реестре ISO" уместнее на границе (Application/справочник), а не здесь.
    // VO гарантирует только формат.
    public string Value { get; }

    private CountryCode(string value) => Value = value;

    public static IResult<CountryCode> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return Fail<CountryCode>(CountryCodeErrors.NullOrEmpty());

        value = value.Trim().ToUpperInvariant();

        if (value.Length != 2 || !value.All(char.IsAsciiLetterUpper))
            return Fail<CountryCode>(CountryCodeErrors.InvalidFormat());

        return Ok(new CountryCode(value));
    }

    public override IEnumerable<object?> GetAtomicValues()
    {
        yield return Value;
    }

    public override string ToString() => Value;

    public static implicit operator string(CountryCode code) => code.ToString();
}
