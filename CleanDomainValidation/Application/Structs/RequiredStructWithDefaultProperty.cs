using CleanDomainValidation.Domain;

namespace CleanDomainValidation.Application.Structs;

/// <summary>
/// The property is a struct with a default value if not set in request
/// </summary>
public class RequiredStructWithDefaultProperty<TParameters, TProperty> : DefinitePropertyWithDefault<TParameters, TProperty>
    where TParameters : notnull
    where TProperty : struct
{
    internal RequiredStructWithDefaultProperty(TParameters parameters, TProperty defaultValue, NameStack nameStack)
        : base(parameters, defaultValue, nameStack) { }
}