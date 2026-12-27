using CleanDomainValidation.Domain;

namespace CleanDomainValidation.Application;

/// <summary>
/// Property that must be set in the request
/// </summary>
public sealed class RequiredProperty<TParameters, TProperty> : DefiniteProperty<TParameters, TProperty>
    where TParameters : notnull
    where TProperty : notnull
{
    private readonly Violation _missing;
    
    internal RequiredProperty(TParameters parameters, Violation missing, NameStack nameStack) : base(parameters, nameStack)
    {
        _missing = missing;
    }
    
    private protected override TProperty OnMissing()
    {
        Invalid.Add(_missing);
        return default!;
    }
}