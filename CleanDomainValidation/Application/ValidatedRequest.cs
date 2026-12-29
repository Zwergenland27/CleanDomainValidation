namespace CleanDomainValidation.Application;

/// <summary>
/// Either a valid request of type <typeparamref name="T"/> or everything that is wrong with it
/// </summary>
public union ValidatedRequest<T>(T, InvalidRequest) where T : notnull
{
    /// <summary>
    /// Get the request if it is known to be valid, for example in tests
    /// </summary>
    /// <remarks>
    /// Use a switch expression for user input instead
    /// </remarks>
    /// <exception cref="InvalidOperationException">The request is invalid</exception>
    public T GetValueOrThrow() => this switch
    {
        T value => value,
        InvalidRequest invalid => throw new InvalidOperationException(
            $"The request is invalid: {string.Join(", ", invalid.Violations.Select(violation => violation.Code))}"),
        null => throw new InvalidOperationException("The result has not been initialized.")
    };
}