using System.Text.Json;

namespace CleanDomainValidation.Application;

/// <summary>
/// Converts single json values for <see cref="Request{TParameters}"/> and <see cref="RequestValue{TValue}"/>
/// </summary>
internal static class JsonFieldReader
{
    public static Field<TValue> Read<TValue>(JsonElement element, JsonSerializerOptions options) where TValue : notnull
    {
        if (typeof(TValue).IsEnum) return ReadEnum<TValue>(element, options);
        try
        {
            if (element.Deserialize<TValue>(options) is { } value && IsFinite(value)) return value;
        }
        catch (JsonException)
        {
            //Handled the same way as null
        }
        return new InvalidType(JsonDescription.WrongType(JsonDescription.GetExpectedType(typeof(TValue)), element));
    }
    
    /// <summary>
    /// The name of an enum value is always accepted. Numbers are only accepted if the json options allow them.
    /// </summary>
    private static Field<TValue> ReadEnum<TValue>(JsonElement element, JsonSerializerOptions options) where TValue : notnull
    {
        var values = JsonDescription.GetEnumValues<TValue>(options);
        var isFlags = typeof(TValue).IsDefined(typeof(FlagsAttribute), false);
        if (element.ValueKind is JsonValueKind.String && !isFlags)
        {
            foreach (var (name, value) in values)
            {
                if (name.Equals(element.GetString(), StringComparison.OrdinalIgnoreCase)) return value;
            }
            return new InvalidType(JsonDescription.WrongEnumValue(element, values.Keys));
        }
        try
        {
            //Numbers are converted even if there is no enum value for them
            if (element.Deserialize<TValue>(options) is { } value && (isFlags || Enum.IsDefined(typeof(TValue), value))) return value;
        }
        catch (JsonException)
        {
            //Handled the same way as undefined values
        }
        return new InvalidType(JsonDescription.WrongEnumValue(element, values.Keys));
    }
    
    //Also checked if the field is missing, so that a wrong type is noticed with the first request
    public static void EnsureSupported<TValue>()
    {
        if (!typeof(TValue).IsEnum) JsonDescription.GetExpectedType(typeof(TValue));
    }
    
    //Numbers that are too big are read as infinity instead of failing
    private static bool IsFinite<TValue>(TValue value) => value switch
    {
        double number => double.IsFinite(number),
        float number => float.IsFinite(number),
        _ => true
    };
}