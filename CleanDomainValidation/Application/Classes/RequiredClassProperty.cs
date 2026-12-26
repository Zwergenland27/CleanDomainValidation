using CleanDomainValidation.Domain;

namespace CleanDomainValidation.Application.Classes;

/// <summary>
/// The property is a class that cannot be null
/// </summary>
public sealed class RequiredClassProperty<TParameters, TProperty> : DefiniteProperty<TParameters, TProperty>
    where TParameters : notnull
    where TProperty : class
{
    internal Violation MissingError { get; }
    
    internal RequiredClassProperty(TParameters parameters, Violation missingError, NameStack nameStack)
        : base(parameters, nameStack)
    {
        MissingError = missingError;
    }
    
    private protected override TProperty OnMissing()
    {
        Invalid.Add(MissingError);
        return null!;
    }
}
