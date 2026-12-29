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