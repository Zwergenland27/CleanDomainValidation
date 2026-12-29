namespace CleanDomainValidation.Application;

/// <summary>
/// Placeholder for the value of a mapped property
/// </summary>
/// <remarks>
/// The value might be missing or invalid while the properties are configured.
/// It can therefore only be read with <see cref="ValidatedValues"/>, after all properties have been validated.
/// </remarks>
/// <typeparam name="T">Type of the value, is only nullable if the property is optional</typeparam>
public sealed class MappedValue<T>
{
    internal T Value { get; }
    internal object Builder { get; }
    internal MappedValue(T value, object builder)
    {
        Value = value;
        Builder = builder;
    }
}