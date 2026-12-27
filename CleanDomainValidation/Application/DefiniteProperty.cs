using CleanDomainValidation.Domain;

namespace CleanDomainValidation.Application;

/// <summary>
/// Property that always has a value if the request is valid
/// </summary>
public abstract class DefiniteProperty<TParameters, TProperty> : MappableProperty<TParameters>
    where TParameters : notnull
    where TProperty : notnull
{
    private protected DefiniteProperty(TParameters parameters, NameStack nameStack) : base(parameters, nameStack) { }
    private protected abstract TProperty OnMissing();
    
    internal TProperty Accept<TValue>(
        Field<TValue> field, Func<TValue, Validated<TProperty>> convert, Violation? invalidType = null)
        where TValue : notnull =>
        Resolve(field, convert, invalidType) switch
        {
            TProperty value => value,
            Missing => OnMissing(), 
            //The result won't be used, because the request object is not created if there are violations
            Failed => default!
        };
}