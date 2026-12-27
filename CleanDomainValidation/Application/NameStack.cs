using CleanDomainValidation.Domain;

namespace CleanDomainValidation.Application;

/// <summary>
/// Stack that contains the name of all nested properties
/// </summary>
public class NameStack
{
    private readonly Stack<INameStackEntry> _propertyNamesStack;
    private readonly string _prefix;
    
    internal int Depth => _propertyNamesStack.Count;
    internal string CurrentName => GetCurrentName();
    
    internal NameStack(string prefix)
    {
        _prefix = prefix;
        _propertyNamesStack = [];
    }

    /// <summary>
    /// Missing error code based on the current name stack
    /// </summary>
    /// <example>Users.Get.Username.Missing</example>
    public string MissingErrorCode => GenerateErrorCode("Missing");

    /// <summary>
    /// Missing error message
    /// </summary>
    /// <example>Property Username is required but missing or null in the request.</example>
    public string MissingErrorMessage => GenerateErrorMessage();
    
    /// <summary>
    /// Violation for a property that can't be converted to the expected type
    /// </summary>
    internal Violation CreateInvalidTypeError(string reason) => new(
        GenerateErrorCode("InvalidType"),
        $"Property \"{GetCurrentName()}\" {reason}");

    /// <summary>
    /// Push property with name <paramref name="name"/> on the stack
    /// </summary>
    internal void PushProperty(string name)
    {
        _propertyNamesStack.Push(new PropertyNameEntry(name));
    }
    
    /// <summary>
    /// Push the zero based index of a list element on the stack
    /// </summary>
    internal void PushIndex(int index)
    {
        _propertyNamesStack.Push(new IndexEntry(index));
    }

    /// <summary>
    /// Get and remove stack's top element
    /// </summary>
    /// <returns>Top element</returns>
    internal INameStackEntry Pop()
    {
        return _propertyNamesStack.Pop();
    }

    private string GenerateErrorCode(string reason)
    {
        if (_propertyNamesStack.Count == 0) throw new InvalidOperationException("No property names available.");

        var path = "";
        foreach (var entry in _propertyNamesStack.Reverse())
        {
            path += entry switch
            {
                IndexEntry index => $"[{index.Index}]",
                PropertyNameEntry property => path.Length > 0 ? $".{property.Name}" : property.Name,
                _ => throw new InvalidOperationException("Unknown name stack entry")
            };
        }

        return _prefix.Length > 0 ? $"{_prefix}.{path}.{reason}" : $"{path}.{reason}";
    }

    private string GenerateErrorMessage()
    {
        return$"Property \"{GetCurrentName()}\" is required but missing or null in the request.";
    }

    private string GetCurrentName() => _propertyNamesStack.Peek() switch
    {
        PropertyNameEntry property => property.Name,
        IndexEntry index => $"{((PropertyNameEntry)_propertyNamesStack.ElementAt(1)).Name}[{index.Index}]",
        _ => throw new InvalidOperationException("Unknown name stack entry.")
    };
}