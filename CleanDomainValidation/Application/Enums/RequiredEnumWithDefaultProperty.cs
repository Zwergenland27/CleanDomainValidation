using CleanDomainValidation.Domain;

namespace CleanDomainValidation.Application.Enums;

/// <summary>
/// The property is an enum with a default value if not set in request
/// </summary>
public sealed class RequiredEnumWithDefaultProperty<TParameters, TProperty> : DefinitePropertyWithDefault<TParameters, TProperty>
    where TParameters : notnull
    where TProperty : struct
{
    internal RequiredEnumWithDefaultProperty(TParameters parameters, TProperty defaultValue, NameStack nameStack)
        : base(parameters, defaultValue, nameStack) { }
}