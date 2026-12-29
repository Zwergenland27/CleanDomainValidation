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
    
    internal RequiredProperty(object builder, TParameters parameters, Violation missing, NameStack nameStack) : base(builder, parameters, nameStack)
    {
        _missing = missing;
    }
    
    internal MappedValue<TProperty> Accept<TValue>(
        Field<TValue> field, Func<TValue, ValidatedRequest<TProperty>> convert, Violation? invalidType = null)
        where TValue : notnull
    {
        //The name is removed from the stack when the field is resolved
        var missing = NameStack.Locate(_missing);
        
        switch (Resolve(field, convert, invalidType))
        {
            case TProperty value:
                return CreateValue(value);
            case Missing:
                Invalid.Add(missing);
                return CreateValue<TProperty>(default!);
            default: 
                //The result won't be used, because the request object is not created if there are violations
                return CreateValue<TProperty>(default!);
        }
    }
}