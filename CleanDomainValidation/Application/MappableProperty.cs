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
    internal override Invalid Invalid { get; } = new();
    
    private protected MappableProperty(TParameters parameters, NameStack nameStack)
    {
        Parameters = parameters;
        NameStack = nameStack;
    }
    
    /// <summary>
    /// Convert the value of a field and remember everything that is wrong with it
    /// </summary>
    private protected Mapped<TResult> Resolve<TValue, TResult>(
        Field<TValue> field,
        Func<TValue, Validated<TResult>> convert,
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
                    Invalid.Add(invalidType ?? NameStack.CreateInvalidTypeError(reason));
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