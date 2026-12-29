using System.Linq.Expressions;
using System.Reflection;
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
    internal Field<TValue> Read<TValue>(LambdaExpression field, NameStack nameStack)
        where TValue : notnull
    {
        JsonFieldReader.EnsureSupported<TValue>();
        
        return Find(field, nameStack) switch
        {
            JsonElement element => JsonFieldReader.Read<TValue>(element, _options),
            Missing missing => missing,
            InvalidType invalidType => invalidType
        };
    }

    /// <summary>
    /// Wrap a nested object, its fields will be converted by the nested builder
    /// </summary>
    internal Field<Request<TNested>> ReadNested<TNested>(LambdaExpression field, NameStack nameStack) where TNested : notnull =>
        Find(field, nameStack) switch
        {
            JsonElement element => Wrap<TNested>(element),
            Missing missing => missing,
            InvalidType invalidType => invalidType
        };

    /// <summary>
    /// Convert every element of a list on its own
    /// </summary>
    internal Field<IReadOnlyList<Field<TValue>>> ReadEach<TValue>(LambdaExpression field, NameStack nameStack)
        where TValue : notnull
    {
        JsonFieldReader.EnsureSupported<TValue>();
        return ReadList(field, nameStack, element => JsonFieldReader.Read<TValue>(element, _options));
    }
    
    /// <summary>
    /// Wrap every object of a list
    /// </summary>
    internal Field<IReadOnlyList<Field<Request<TNested>>>> ReadEachNested<TNested>(LambdaExpression field, NameStack nameStack) where TNested : notnull =>
        ReadList(field, nameStack, Wrap<TNested>);
    
    /// <summary>
    /// Get the field that contains the derived type of <typeparamref name="TBase"/>
    /// </summary>
    internal Discriminator GetDiscriminator<TBase>() => Discriminator.Create(typeof(TBase), _options);
    
    /// <summary>
    /// Find out which derived type the json object has
    /// </summary>
    internal Field<Type> ReadType(Discriminator discriminator)
    {
        if (!TryGetProperty(discriminator.Name, out var element) || element.ValueKind is JsonValueKind.Null) return new Missing();
        return discriminator.Read(element);
    }
    
    /// <summary>
    /// Read the same json object as a derived type
    /// </summary>
    internal Request<TDerived> As<TDerived>() where TDerived : TParameters => new(Json, _options);
    
    private Field<IReadOnlyList<Field<TItem>>> ReadList<TItem>(LambdaExpression field, NameStack nameStack, Func<JsonElement, Field<TItem>> read)
        where TItem : notnull =>
        Find(field, nameStack) switch
        {
            JsonElement { ValueKind: JsonValueKind.Array } list => list.EnumerateArray().Select(read).ToList(),
            JsonElement element => new InvalidType(JsonDescription.WrongType("array", element)),
            Missing missing => missing,
            InvalidType invalidType => invalidType
        };
    
    private Field<Request<TNested>> Wrap<TNested>(JsonElement element) where TNested : notnull =>
        element.ValueKind is JsonValueKind.Object
            ? new Request<TNested>(element, _options)
            : new InvalidType(JsonDescription.WrongType("object", element));
    
    private Field<JsonElement> Find(LambdaExpression field, NameStack nameStack)
    {
        var name = GetJsonName(field);
        nameStack.SetJsonName(name);
        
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
        if (RemoveConversion(field.Body) is not MemberExpression member || RemoveConversion(member.Expression) is not ParameterExpression)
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
    
    private static Expression? RemoveConversion(Expression? expression)
    {
        while (expression is UnaryExpression unary) expression = unary.Operand;
        return expression;
    }
}