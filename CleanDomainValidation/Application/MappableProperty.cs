using CleanDomainValidation.Domain;

namespace CleanDomainValidation.Application;

/// <summary>
/// Property whose value is taken from parameters of type <typeparamref name="TParameters"/>
/// </summary>
public abstract class MappableProperty<TParameters> : ValidatableProperty
    where TParameters : notnull
{
    internal TParameters Parameters { get; }
    internal NameStack NameStack { get; }
    internal override InvalidRequest Invalid { get; } = new();
    
    private readonly object _builder;
    
    private protected MappableProperty(object builder, TParameters parameters, NameStack nameStack)
    {
        _builder = builder;
        Parameters = parameters;
        NameStack = nameStack;
    }
    
    /// <summary>
    /// Create a value that can only be read when <see cref="_builder"/> is built
    /// </summary>
    internal MappedValue<T> CreateValue<T>(T value) => new(value, _builder);
    
    /// <summary>
    /// Add the location of this property to the violations of a factory method
    /// </summary>
    internal Func<TValue, ValidatedRequest<TResult>> Locate<TValue, TResult>(Func<TValue, Validated<TResult>> factoryMethod)
        where TResult : notnull =>
        value => NameStack.Locate(factoryMethod(value));
    
    /// <summary>
    /// Continue with a nested builder, whose properties are located inside of this property
    /// </summary>
    internal Func<Request<TNested>, ValidatedRequest<TResult>> Nested<TNested, TResult>(
        Func<RequiredPropertyBuilder<Request<TNested>, TResult>, ValidatedRequiredProperty<TResult>> propertyBuilder)
        where TNested : notnull
        where TResult : notnull =>
        nested => propertyBuilder(new RequiredPropertyBuilder<Request<TNested>, TResult>(nested, NameStack)).Build();
    
    /// <summary>
    /// Convert every element of a list and collect the violations of all of them
    /// </summary>
    internal ValidatedRequest<IEnumerable<TProperty>> ConvertEach<TValue, TProperty>(
        IReadOnlyList<Field<TValue>> items, Func<TValue, ValidatedRequest<TProperty>> convert, Violation? invalidType)
        where TValue : notnull
        where TProperty : notnull
    {
        var invalid = new InvalidRequest();
        List<TProperty> result = [];
        foreach (var (index, item) in items.Index())
        {
            NameStack.PushIndex(index);
            
            var converted = item switch
            {
                TValue value => convert(value),
                InvalidType { Reason: var reason } =>
                    new InvalidRequest(NameStack.Locate(invalidType ?? NameStack.CreateInvalidTypeError(reason))),
                _ => throw new InvalidOperationException("The element has not been initialized")
            };
            switch (converted)
            {
                case TProperty property:
                    result.Add(property);
                    break;
                case InvalidRequest other:
                    invalid.Add(other);
                    break;
                default:
                    throw new InvalidOperationException("The result has not been initialized.");
            }
            NameStack.Pop();
        }
        if (invalid.HasViolations) return invalid;
        return result;
    }
    
    /// <summary>
    /// Convert the value of a field and remember everything that is wrong with it
    /// </summary>
    private protected Mapped<TResult> Resolve<TValue, TResult>(
        Field<TValue> field,
        Func<TValue, ValidatedRequest<TResult>> convert,
        Violation? invalidType)
        where TValue : notnull
        where TResult : notnull
    {
        try
        {
            switch (field)
            {
                case TValue value:
                    return TryAccept(convert(value), out var result) ? result : new Failed();
                case Missing missing:
                    return missing;
                case InvalidType {Reason: var reason}:
                    Invalid.Add(NameStack.Locate(invalidType ?? NameStack.CreateInvalidTypeError(reason)));
                    return new Failed();
                default:
                    throw new InvalidOperationException("The field has not been initialized.");
            }
        }
        finally
        { 
            //The name is needed by nested builders, so it can't be removed earlier
            NameStack.Pop();
        }
    }
}