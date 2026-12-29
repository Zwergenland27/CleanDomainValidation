namespace CleanDomainValidation.Application;

/// <summary>
/// Describes a single reason why a request is invalid and where it was found
/// </summary>
/// <param name="Code">Unique code of the violation</param>
/// <param name="Message">Description of the violation</param>
/// <param name="Path">
/// Location of the value with the names of the json fields, for example phones[1].number.
/// Null means that the violation concerns the whole request.
/// </param>
public sealed record RequestViolation(string Code, string Message, string? Path);