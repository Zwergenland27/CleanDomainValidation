namespace CleanDomainValidation.Domain;

/// <summary>
/// Describes a single reason why an input is invalid
/// </summary>
/// <param name="Code">Unique code of the violation</param>
/// <param name="Message">Description of the violation</param>
public sealed record Violation(string Code, string Message);