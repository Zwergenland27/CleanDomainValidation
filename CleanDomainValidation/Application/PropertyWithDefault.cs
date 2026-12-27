namespace CleanDomainValidation.Application;

/// <summary>
/// Property that uses a default value if it is not set in the request
/// </summary>
public sealed class PropertyWithDefault<TParameters, TProperty> : DefiniteProperty<TParameters, TProperty>
    where TParameters : notnull
    where TProperty : notnull
{
    internal TProperty DefaultValue { get; }
    internal PropertyWithDefault(TParameters parameters, TProperty defaultValue, NameStack nameStack)
        : base(parameters, nameStack)
    {
        DefaultValue = defaultValue;
    }
    private protected override TProperty OnMissing() => DefaultValue;
}