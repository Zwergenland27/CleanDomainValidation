using System.Text.Json;
using System.Text.Json.Serialization;

namespace CleanDomainValidation.Application;

/// <summary>
/// Creates a <see cref="Request{TParameters}"/> without converting its content
/// </summary>
internal sealed class RequestJsonConverterFactory : JsonConverterFactory
{
    public override bool CanConvert(Type typeToConvert) =>
        typeToConvert.IsGenericType && typeToConvert.GetGenericTypeDefinition() == typeof(Request<>);
    
    public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options) =>
        (JsonConverter)Activator.CreateInstance(
            typeof(RequestJsonConverter<>).MakeGenericType(typeToConvert.GetGenericArguments()))!;
    private sealed class RequestJsonConverter<TParameters> : JsonConverter<Request<TParameters>>
        where TParameters : notnull
    {
        public override Request<TParameters> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
            new(JsonElement.ParseValue(ref reader), options);
        
        public override void Write(Utf8JsonWriter writer, Request<TParameters> value, JsonSerializerOptions options) =>
            value.Json.WriteTo(writer);
    }
}