namespace CleanDomainValidation.Application;

/// <summary>
/// Element on the name trace
/// </summary>
public interface INameStackEntry;

/// <summary>
/// Name of a property
/// </summary>
/// <param name="Name"></param>
public record PropertyNameEntry(string Name) : INameStackEntry;

/// <summary>
/// Zero based index of a list element
/// </summary>
public record IndexEntry(int Index): INameStackEntry;