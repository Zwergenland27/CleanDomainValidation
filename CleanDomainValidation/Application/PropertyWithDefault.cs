using CleanDomainValidation.Domain;

namespace CleanDomainValidation.Application;

/// <summary>
/// Property that uses a default value if it is not set in the request
/// </summary>
public sealed class PropertyWithDefault<TParameters, TProperty> : MappableProperty<TParameters>
    where TParameters : notnull
    where TProperty : notnull
{
    internal TProperty DefaultValue { get; }
    internal PropertyWithDefault(TParameters parameters, TProperty defaultValue, NameStack nameStack)
        : base(parameters, nameStack)
    {
        DefaultValue = defaultValue;
    }
    internal TProperty Accept<TValue>(
        Field<TValue> field, Func<TValue, Validated<TProperty>> convert, Violation? invalidType = null)
        where TValue : notnull
    {
        switch (Resolve(field, convert, invalidType))
        {
            case TProperty value:
                return value;
            case Missing:
                return DefaultValue;
            default: 
                //The result won't be used, because the request object is not created if there are violations
                return default!;
        }
    }
}