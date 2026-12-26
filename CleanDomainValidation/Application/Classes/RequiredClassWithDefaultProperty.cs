namespace CleanDomainValidation.Application.Classes;

/// <summary>
/// The property is a class with a default value if not set in request
/// </summary>
public class RequiredClassWithDefaultProperty<TParameters, TProperty> : DefinitePropertyWithDefault<TParameters, TProperty>
    where TParameters : notnull
    where TProperty : class
{
    internal RequiredClassWithDefaultProperty(TParameters parameters, TProperty defaultValue, NameStack nameStack)
        : base(parameters, defaultValue, nameStack) { }
}