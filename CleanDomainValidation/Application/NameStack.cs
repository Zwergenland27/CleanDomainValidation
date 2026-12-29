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
    /// Location of the current property in the request
    /// </summary>
    /// <remarks>Null if there is no current property, because the whole request is meant</remarks>
    /// <example>phones[1].number</example>
    internal string? Path
    {
        get
        {
            var path = "";
            foreach (var entry in _propertyNamesStack.Reverse())
            {
                path += entry switch
                {
                    IndexEntry index => $"[{index.Index}]",
                    PropertyNameEntry property => path.Length > 0 ? $".{property.JsonName}" : property.JsonName,
                    _ => throw new InvalidOperationException("Unknown name stack entry")
                };
            }
            return path.Length > 0 ? path : null;
        }
    }
    
    /// <summary>
    /// Add the current location to a violation
    /// </summary>
    internal RequestViolation Locate(Violation violation) => new(violation.Code, violation.Message, Path);
    
    /// <summary>
    /// Add the current location to all violations of a factory method
    /// </summary>
    internal ValidatedRequest<T> Locate<T>(Validated<T> result) where T : notnull => result switch
    {
        T value => value,
        Invalid invalid => new InvalidRequest(invalid.Violations.Select(Locate)),
        null => throw new InvalidOperationException("The result has not been initialized.")
    };
    
    /// <summary>
    /// Set the name that the current property has in the request
    /// </summary>
    /// <remarks>
    /// The field is only known when the property is mapped. The entry is replaced, because it is immutable
    /// </remarks>
    internal void SetJsonName(string jsonName)
    {
        var property = (PropertyNameEntry)_propertyNamesStack.Pop();
        _propertyNamesStack.Push(property with { JsonName = jsonName });
    }

    /// <summary>
    /// Push property with name <paramref name="name"/> on the stack
    /// </summary>
    /// <param name="name">Name that is used in the code</param>
    /// <param name="jsonName">Name that is used in the path, is set later if it is not known yet</param>
    internal void PushProperty(string name, string? jsonName = null)
    {
        var entry = new PropertyNameEntry(name);
        _propertyNamesStack.Push(jsonName is null ? entry : entry with { JsonName = jsonName });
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
        
        //The code identifies the kind of the violation. The index is only part of the path, because it depends on the request
        var path = string.Join(".", _propertyNamesStack.Reverse().OfType<PropertyNameEntry>().Select(entry => entry.Name));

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