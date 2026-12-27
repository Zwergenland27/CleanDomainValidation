using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Schema;

namespace CleanDomainValidation.Application;

/// <summary>
/// Explains why a json value could not be converted, in the terms of the OpenAPI specification
/// </summary>
internal static class JsonDescription
{
    private const int MaxValueLength = 50;
    
    private static readonly JsonSchemaExporterOptions SchemaOptions = new() { TreatNullObliviousAsNonNullable = true };

    public static string WrongType<TValue>(JsonElement element, JsonSerializerOptions options)
    {
        var schema = options.GetJsonSchemaAsNode(typeof(TValue), SchemaOptions) as JsonObject;
        
        string[] types = schema?["type"] switch
        {
            //Multiple allowed types for example ["string", "integer"]
            JsonArray names => names
                .Select(name => name!.GetValue<string>()).ToArray(),
            JsonValue name => [name.GetValue<string>()],
            //Types with their own converter have no schema
            _ => [typeof(TValue).Name]
        };
        
        return WrongType(types, schema?["format"]?.GetValue<string>(), element);
    }
    
    public static string WrongType(string expected, JsonElement element) =>
        WrongType([expected], null, element);
    
    private static string WrongType(
        string[] expected, string? format, JsonElement element)
    {
        var actual = GetActualType(element);
        var description = string.Join(" or ", expected)
                          + (format is null ? "" : $" ({format})");

        return expected.Contains(actual)
            ? $"is not a valid {description}."
            : $"must be of type {description}, but was {actual}.";
    }
    
    public static string WrongEnumValue(JsonElement element, IEnumerable<string> validValues)
    {
        var actual = element.ValueKind is JsonValueKind.String or JsonValueKind.Number
            ? Shorten(element.GetRawText())
            : GetActualType(element);
        return $"must be one of {string.Join(", ", validValues)}, but was {actual}.";
    }
    
    /// <summary>
    /// Get all values of an enum with the name that is used in json
    /// </summary>
    public static Dictionary<string, TEnum> GetEnumValues<TEnum>(JsonSerializerOptions options) where TEnum : notnull
    {
        Dictionary<string, TEnum> values = [];
        foreach (var name in Enum.GetNames(typeof(TEnum)))
        {
            var value = (TEnum)Enum.Parse(typeof(TEnum), name);
            var json = JsonSerializer.SerializeToElement(value, options);
            values.TryAdd(json.ValueKind is JsonValueKind.String ? json.GetString()! : name, value);
        }
        return values;
    }
    
    public static string GetActualType(JsonElement element) => element.ValueKind switch
    {
        JsonValueKind.Number => element.GetRawText().AsSpan().ContainsAny('.', 'e', 'E') ? "number" : "integer",
        JsonValueKind.True or JsonValueKind.False => "boolean",
        _ => element.ValueKind.ToString().ToLowerInvariant()
    };
    
    private static string Shorten(string value) =>
        value.Length <= MaxValueLength ? value : $"{value[..MaxValueLength]}...";
}