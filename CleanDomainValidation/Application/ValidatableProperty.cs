using System.Diagnostics.CodeAnalysis;
using CleanDomainValidation.Domain;

namespace CleanDomainValidation.Application;

/// <summary>
/// Property that can be validated
/// </summary>
public abstract class ValidatableProperty
{
    internal abstract Invalid Invalid { get; }
    
    /// <summary>
    /// Get the value of <paramref name="result"/> or remember its violations if the validation failed
    /// </summary>
    internal bool TryAccept<T>(Validated<T> result, [MaybeNullWhen(false)] out T value)
        where T : notnull
    {
        switch (result)
        {
            case T valid:
                value = valid;
                return true;
            case Invalid invalid:
                Invalid.Add(invalid);
                value = default;
                return false;
            default:
                throw new InvalidOperationException("The result has not been initialized.");
        }
    }
}
