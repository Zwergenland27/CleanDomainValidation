namespace CleanDomainValidation.Application;

/// <summary>
/// Gives access to the values of all mapped properties
/// </summary>
/// <remarks>
/// An instance only exists if none of the properties has a violation
/// </remarks>
public sealed class ValidatedValues
{
    private readonly object _builder;
    
    internal ValidatedValues(object builder)
    {
        _builder = builder;
    }
    
    /// <summary>
    /// Get the value of a mapped property
    /// </summary>
    /// <param name="value">Result of the map method, must belong to the builder that is currently built</param>
    public T Get<T>(MappedValue<T> value) => ReferenceEquals(value.Builder, _builder)
        ? value.Value
        : throw new InvalidOperationException(
            $"The value of type {typeof(T).Name} was mapped with another builder, which might not be valid yet. " +
            "Combine both values in the Build method of the outer builder instead.");
}