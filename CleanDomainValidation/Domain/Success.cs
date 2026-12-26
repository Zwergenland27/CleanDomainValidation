namespace CleanDomainValidation.Domain;

/// <summary>
/// Case for unions of methods that do not return a value when they succeed
/// </summary>
/// <example>
/// <code>
/// public union RenameResult(Success, NameUnchanged);
/// </code>
/// </example>
public readonly record struct Success;