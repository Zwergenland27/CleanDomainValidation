namespace CleanDomainValidation.Application;

/// <summary>
/// The field does not exist or is null
/// </summary>
internal readonly record struct Missing;

/// <summary>
/// The field exists, but can't be converted to the expected type
/// </summary>
/// <param name="Reason">Explains what was expected, is appended to the name of the property</param>
internal readonly record struct InvalidType(string Reason);

/// <summary>
/// At least one violation was added to the property
/// </summary>
internal readonly record struct Failed;

/// <summary>
/// Raw value of a single field
/// </summary>
internal union Field<T>(T, Missing, InvalidType) where T : notnull;
/// <summary>
/// Result of mapping a single field
/// </summary>
internal union Mapped<T>(T, Missing, Failed) where T : notnull;
