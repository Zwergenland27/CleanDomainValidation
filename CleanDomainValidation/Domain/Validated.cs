namespace CleanDomainValidation.Domain;

/// <summary>
/// Either a valid instance of <typeparamref name="T"/> or the violations that prevented its creation
/// </summary>
/// <remarks>
/// Instances of <typeparamref name="T"/> and <see cref="Invalid"/> are implicitly converted, because they are cases of the union
/// </remarks>
public union Validated<T>(T, Invalid) where T: notnull
{
    /// <summary>
    /// Allows to return a single violation without wrapping it in <see cref="Invalid"/>
    /// </summary>
    public static implicit operator Validated<T>(Violation violation) => new(new Invalid(violation));
    
    /// <summary>
    /// Ensures that a failed validation always contains a reason
    /// </summary>
    /// <exception cref="InvalidOperationException"><paramref name="invalid"/> does not contain any violations</exception>
    public static implicit operator Validated<T>(Invalid invalid) => invalid.HasViolations
        ? new(invalid)
        : throw new InvalidOperationException("A failed validation needs at least one violation.");
    
    /// <summary>
    /// Get the value if it is known to be valid, for example when it is loaded from the database
    /// </summary>
    /// <remarks>
    /// Use a switch expression for user input instead
    /// </remarks>
    /// <exception cref="InvalidOperationException">The validation failed</exception>
    public T GetValueOrThrow() => this switch
    {
        T value => value,
        Invalid invalid => throw new InvalidOperationException(
            $"The value is invalid: {string.Join(", ", invalid.Violations.Select(violation => violation.Code))}"),
        null => throw new InvalidOperationException("The result has not been initialized.")
    };
}