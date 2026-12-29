using CleanDomainValidation.Domain;

namespace CleanDomainValidation.Application;

/// <summary>
/// Property of the request, before it is defined what happens if the value is missing
/// </summary>
public sealed class Property<TParameters, TProperty> : ValidatableProperty
    where TParameters : notnull
    where TProperty : notnull
{
    private readonly object _builder;
    private readonly TParameters _parameters;
    private readonly NameStack _nameStack;
    private ValidatableProperty? _property;
    
    internal override InvalidRequest Invalid => _property?.Invalid ?? throw new InvalidOperationException("The property is not set");
    internal Property(object builder, TParameters parameters, NameStack nameStack)
    {
        _builder = builder;
        _parameters = parameters;
        _nameStack = nameStack;
    }
    
    /// <summary>
    /// A missing value adds <paramref name="missing"/>
    /// </summary>
    public RequiredProperty<TParameters, TProperty> Required(Violation missing) =>
        Set(new RequiredProperty<TParameters, TProperty>(_builder, _parameters, missing, _nameStack));
    
    /// <summary>
    /// A missing value adds a violation with a generated code
    /// </summary>
    public RequiredProperty<TParameters, TProperty> Required(string? message = null) =>
        Required(new Violation(_nameStack.MissingErrorCode, message ?? _nameStack.MissingErrorMessage));
    
    /// <summary>
    /// A missing value is replaced by <paramref name="defaultValue"/>
    /// </summary>
    public PropertyWithDefault<TParameters, TProperty> WithDefault(TProperty defaultValue) =>
        Set(new PropertyWithDefault<TParameters, TProperty>(_builder, _parameters, defaultValue, _nameStack));
    
    /// <summary>
    /// A missing value results in null
    /// </summary>
    public OptionalProperty<TParameters, TProperty> Optional() =>
        Set(new OptionalProperty<TParameters, TProperty>(_builder, _parameters, _nameStack));
    
    private T Set<T>(T property) where T : ValidatableProperty
    {
        _property = property;
        return property;
    }
}