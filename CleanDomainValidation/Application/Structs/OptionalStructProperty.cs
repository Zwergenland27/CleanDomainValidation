using CleanDomainValidation.Domain;

namespace CleanDomainValidation.Application.Structs;

/// <summary>
/// The property is a struct that can be null
/// </summary>
public sealed class OptionalStructProperty<TParameters, TProperty> : MappableProperty<TParameters>
    where TParameters : notnull
    where TProperty : struct
{
    internal OptionalStructProperty(TParameters parameters, NameStack nameStack) : base(parameters, nameStack) { }
    
    internal TProperty? Accept<TValue>(
        Field<TValue> field, Func<TValue, Validated<TProperty>> convert, Violation? invalidType = null)
        where TValue : notnull =>
        Resolve(field, convert, invalidType) switch
        {
            TProperty value => value,
            Missing or Failed => null
        };
}
