using CleanDomainValidation.Domain;

namespace CleanDomainValidation.Application;

/// <summary>
/// Property that is null if it is not set in the request
/// </summary>
public sealed class OptionalProperty<TParameters, TProperty> : MappableProperty<TParameters>
    where TParameters : notnull
    where TProperty : notnull
{
    internal OptionalProperty(object builder, TParameters parameters, NameStack nameStack) : base(builder, parameters, nameStack) { }
    
    internal Mapped<TProperty> Accept<TValue>(
        Field<TValue> field, Func<TValue, ValidatedRequest<TProperty>> convert, Violation? invalidType = null)
        where TValue : notnull =>
        Resolve(field, convert, invalidType);
}