using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CleanDomainValidation.Application;

/// <summary>
/// JSON object that is described by <typeparamref name="TParameters"/>, but has not been converted yet
/// </summary>
/// <remarks>
/// Every field is converted on its own when a request builder maps it. A missing or wrong field therefore
/// results in a violation instead of an exception, and all of them are reported at once.
/// <typeparamref name="TParameters"/> is never instantiated.
/// </remarks>
[JsonConverter(typeof(RequestJsonConverterFactory))]
public sealed class Request<TParameters> where TParameters : notnull
{
    private readonly JsonSerializerOptions _options;
    internal JsonElement Json { get; }
    internal Request(JsonElement json, JsonSerializerOptions options)
    {
        Json = json;
        _options = options;
    }

    /// <summary>
    /// Convert a field to <typeparamref name="TValue"/>
    /// </summary>
    internal Field<TValue> Read<TValue>(LambdaExpression field)
        where TValue : notnull
    {
        EnsureSupported<TValue>();
        
        return Find(field) switch
        {
            JsonElement element => Convert<TValue>(element),
            Missing missing => missing,
            InvalidType invalidType => invalidType
        };
    }

    /// <summary>
    /// Wrap a nested object, its fields will be converted by the nested builder
    /// </summary>
    internal Field<Request<TNested>> ReadNested<TNested>(LambdaExpression field) where TNested : notnull =>
        Find(field) switch
        {
            JsonElement element => Wrap<TNested>(element),
            Missing missing => missing,
            InvalidType invalidType => invalidType
        };

    /// <summary>
    /// Convert every element of a list on its own
    /// </summary>
    internal Field<IReadOnlyList<Field<TValue>>> ReadEach<TValue>(LambdaExpression field)
        where TValue : notnull
    {
        EnsureSupported<TValue>();
        return ReadList(field, Convert<TValue>);
    }
    
    /// <summary>
    /// Wrap every object of a list
    /// </summary>
    internal Field<IReadOnlyList<Field<Request<TNested>>>> ReadEachNested<TNested>(LambdaExpression field) where TNested : notnull =>
        ReadList(field, Wrap<TNested>);
    
    private Field<IReadOnlyList<Field<TItem>>> ReadList<TItem>(LambdaExpression field, Func<JsonElement, Field<TItem>> read)
        where TItem : notnull =>
        Find(field) switch
        {
            JsonElement { ValueKind: JsonValueKind.Array } list => list.EnumerateArray().Select(read).ToList(),
            JsonElement element => new InvalidType(JsonDescription.WrongType("array", element)),
            Missing missing => missing,
            InvalidType invalidType => invalidType
        };
    
    private Field<TValue> Convert<TValue>(JsonElement element) where TValue : notnull
    {
        if (typeof(TValue).IsEnum) return ConvertEnum<TValue>(element);
        
        try
        {
            if (element.Deserialize<TValue>(_options) is { } value && IsFinite(value)) return value;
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
    private Field<TValue> ConvertEnum<TValue>(JsonElement element) where TValue : notnull
    {
        var values = JsonDescription.GetEnumValues<TValue>(_options);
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
            if (element.Deserialize<TValue>(_options) is { } value && (isFlags || Enum.IsDefined(typeof(TValue), value))) return value;
        }
        catch (JsonException)
        {
            //Handled the same way as undefined values
        }
        return new InvalidType(JsonDescription.WrongEnumValue(element, values.Keys));
    }
    
    private Field<Request<TNested>> Wrap<TNested>(JsonElement element) where TNested : notnull =>
        element.ValueKind is JsonValueKind.Object
            ? new Request<TNested>(element, _options)
            : new InvalidType(JsonDescription.WrongType("object", element));
    
    private Field<JsonElement> Find(LambdaExpression field)
    {
        var name = GetJsonName(field); 
        //Every field is reported, so that a request without required fields can't be valid
        if (Json.ValueKind is not JsonValueKind.Object)
        {
            return new InvalidType($"can't be read, because the request must be of type object, but was {JsonDescription.GetActualType(Json)}.");
        }
        if (!TryGetProperty(name, out var element) || element.ValueKind is JsonValueKind.Null) return new Missing();
        return element;
    }
    
    private bool TryGetProperty(string name, out JsonElement element)
    {
        if (Json.TryGetProperty(name, out element)) return true;
        if (!_options.PropertyNameCaseInsensitive) return false;
        foreach (var property in Json.EnumerateObject())
        {
            if (!property.Name.Equals(name, StringComparison.OrdinalIgnoreCase)) continue;
            element = property.Value;
            return true;
        }
        return false;
    }
    
    private string GetJsonName(LambdaExpression field)
    {
        var body = field.Body;
        while (body is UnaryExpression unary) body = unary.Operand;
        if (body is not MemberExpression { Expression: ParameterExpression } member)
        {
            throw new ArgumentException(
                $"\"{field}\" must directly select a field. Use MapComplex for nested objects and MapValue for other values.");
        }
        var property = _options.GetTypeInfo(typeof(TParameters)).Properties
                           .SingleOrDefault(property => property.AttributeProvider is MemberInfo info && info.Name == member.Member.Name)
                       ?? throw new ArgumentException($"\"{field}\" is not part of the json contract.");
        if (property.CustomConverter is not null)
        {
            throw new NotSupportedException(
                $"\"{field}\" has its own json converter. Set the converter on the type or in the json options instead.");
        }
        return property.Name;
    }
    
    //Also checked if the field is missing, so that a wrong type is noticed with the first request
    private static void EnsureSupported<TValue>()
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