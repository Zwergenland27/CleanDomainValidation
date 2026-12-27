using CleanDomainValidation.Domain;

namespace CleanDomainValidation.Application;

/// <summary>
/// Property that must be set in the request
/// </summary>
public sealed class RequiredProperty<TParameters, TProperty> : MappableProperty<TParameters>
    where TParameters : notnull
    where TProperty : notnull
{
    private readonly Violation _missing;
    
    internal RequiredProperty(TParameters parameters, Violation missing, NameStack nameStack) : base(parameters, nameStack)
    {
        _missing = missing;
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
                Invalid.Add(_missing);
                return default!;
            default: 
                //The result won't be used, because the request object is not created if there are violations
                return default!;
        }
    }
}