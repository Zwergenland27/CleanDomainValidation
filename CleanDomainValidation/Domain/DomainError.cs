namespace CleanDomainValidation.Domain;

/// <summary>
/// Base class for all errors that can occur when a domain rule is violated
/// </summary>
/// <remarks>
/// Every error is its own type, so that it can be listed as a case of a union.
/// The presentation layer decides how an error is presented, for example which status code it results in and thus replaces the formerly known error types.
/// </remarks>
/// <example>
/// <code>
/// public sealed record StationNotFound(int Id) : DomainError("Station.NotFound", $"Station {Id} does not exist");
/// </code>
/// </example>
/// <param name="Code">Unique code of the error</param>
/// <param name="Message">Description of the error</param>
public abstract record DomainError(string Code, string Message);