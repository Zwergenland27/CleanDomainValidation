using System.Text.Json;

namespace CleanDomainValidation.Application;

/// <summary>
/// Part of the path to a property
/// </summary>
public interface INameStackEntry;

/// <summary>
/// Name of a property
/// </summary>
/// <param name="Name">Name of the property</param>
public record PropertyNameEntry(string Name) : INameStackEntry
{
    /// <summary>
    /// Name of the field in the request. Values that are not part of the body are named like the property
    /// </summary>
    internal string JsonName { get; init; } = JsonNamingPolicy.CamelCase.ConvertName(Name);
}

/// <summary>
/// Zero based index of a list element
/// </summary>
public record IndexEntry(int Index): INameStackEntry;