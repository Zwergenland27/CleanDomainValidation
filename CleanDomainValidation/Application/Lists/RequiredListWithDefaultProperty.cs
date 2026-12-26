using CleanDomainValidation.Domain;

namespace CleanDomainValidation.Application.Lists;

/// <summary>
/// The property is a list with a default list if not set in request
/// </summary>
public sealed class RequiredListWithDefaultProperty<TParameters, TProperty> : DefinitePropertyWithDefault<TParameters, IEnumerable<TProperty>>
    where TParameters : notnull
    where TProperty : notnull
{
    internal RequiredListWithDefaultProperty(TParameters parameters, IEnumerable<TProperty> defaultList, NameStack nameStack)
        : base(parameters, defaultList, nameStack) { }
}