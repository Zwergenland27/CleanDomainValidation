namespace CleanDomainValidation.Application;

/// <summary>
/// Part of the path to a property
/// </summary>
public interface INameStackEntry;

/// <summary>
/// Name of a property
/// </summary>
/// <param name="Name">Name of the property</param>
public record PropertyNameEntry(string Name) : INameStackEntry;

/// <summary>
/// Zero based index of a list element
/// </summary>
public record IndexEntry(int Index): INameStackEntry;