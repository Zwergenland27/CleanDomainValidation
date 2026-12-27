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
    
    public static string WrongType<TValue>(JsonElement element, JsonSerializerOptions options) =>
        WrongType(GetTypeName<TValue>(options), element);
    
    public static string WrongType(string expected, JsonElement element)
    {
        var actual = GetTypeName(element);
        //For example text that is not a date or a number that is too big
        return expected.Split(' ')[0] == actual
            ? $"is not a valid {expected}."
            : $"must be of type {expected}, but was {actual}.";
    }
    
    public static string WrongEnumValue(JsonElement element, IEnumerable<string> validValues)
    {
        var actual = element.ValueKind is JsonValueKind.String or JsonValueKind.Number
            ? Shorten(element.GetRawText())
            : GetTypeName(element);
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
    
    public static string GetTypeName(JsonElement element) => element.ValueKind switch
    {
        JsonValueKind.Number => element.GetRawText().AsSpan().ContainsAny('.', 'e', 'E') ? "number" : "integer",
        JsonValueKind.True or JsonValueKind.False => "boolean",
        _ => element.ValueKind.ToString().ToLowerInvariant()
    };
    
    private static string GetTypeName<TValue>(JsonSerializerOptions options)
    {
        var schema = options.GetJsonSchemaAsNode(typeof(TValue), SchemaOptions) as JsonObject;
        var type = schema?["type"] switch
        {
            JsonArray types => string.Join(" or ", types.Select(name => name!.GetValue<string>())),
            JsonValue name => name.GetValue<string>(),
            //Types with their own converter have no schema
            _ => typeof(TValue).Name
        };
        return schema?["format"] is { } format ? $"{type} ({format})" : type;
    }
    
    private static string Shorten(string value) =>
        value.Length <= MaxValueLength ? value : $"{value[..MaxValueLength]}...";
}