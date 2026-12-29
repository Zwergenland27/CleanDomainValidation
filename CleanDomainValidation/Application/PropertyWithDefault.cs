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
    internal PropertyWithDefault(object builder, TParameters parameters, TProperty defaultValue, NameStack nameStack)
        : base(builder, parameters, nameStack)
    {
        DefaultValue = defaultValue;
    }
    internal MappedValue<TProperty> Accept<TValue>(
        Field<TValue> field, Func<TValue, ValidatedRequest<TProperty>> convert, Violation? invalidType = null)
        where TValue : notnull
    {
        switch (Resolve(field, convert, invalidType))
        {
            case TProperty value:
                return CreateValue(value);
            case Missing:
                return CreateValue(DefaultValue);
            default: 
                //The result won't be used, because the request object is not created if there are violations
                return CreateValue<TProperty>(default!);
        }
    }
}