using System.Text.Json;
using System.Text.Json.Serialization;
using CleanDomainValidation.Application;

namespace CleanDomainValidation;

/// <summary>
/// Single value that is not part of the request body, for example from the url or the token
/// </summary>
/// <remarks>
/// Existing values are converted implicitly
/// </remarks>
/// <typeparam name="TValue">Expected type of the value</typeparam>
public readonly struct RequestValue<TValue> where TValue : notnull
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };
    private readonly bool _isSet;
    private readonly TValue? _value;
    private readonly string? _text;
    
    private RequestValue(TValue value)
    {
        _isSet = value is not null;
        _value = value;
    }
    
    private RequestValue(string text)
    {
        _text = text;
    }
    
    /// <summary>
    /// Use a value that already has the correct type
    /// </summary>
    public static implicit operator RequestValue<TValue>(TValue value) => new(value: value);
    
    /// <summary>
    /// Use an optional value that already has the correct type
    /// </summary>
    public static implicit operator RequestValue<TValue>?(TValue? value) =>
        value is null ? null : new RequestValue<TValue>(value: value);
    
    /// <summary>
    /// Use a text that is converted by the validator, for example from the url
    /// </summary>
    /// <param name="text">Text to convert or null if the value is missing</param>
    public static RequestValue<TValue> FromText(string? text) =>
        text is null ? default : new RequestValue<TValue>(text: text);
    
    internal Field<TValue> Read()
    {
        if (_isSet) return _value!; 
        //Values that are already converted can have any type, texts only the same types as json fields
        if (_text is null) return new Missing();
        JsonFieldReader.EnsureSupported<TValue>();
        return JsonFieldReader.Read<TValue>(ToJson(_text), Options);
    }
    //Numbers and booleans have their own type in json
    private static JsonElement ToJson(string text)
    {
        if (typeof(TValue) == typeof(bool) && bool.TryParse(text, out var boolean))
        {
            return JsonSerializer.SerializeToElement(boolean);
        }
        if (typeof(TValue) != typeof(string) && !typeof(TValue).IsEnum)
        {
            try
            {
                var json = JsonElement.Parse(text);
                if (json.ValueKind is JsonValueKind.Number) return json;
            }
            catch (JsonException)
            {
                //Not a number
            }
        }
        return JsonSerializer.SerializeToElement(text);
    }
}