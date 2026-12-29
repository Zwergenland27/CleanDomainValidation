using System.Collections;
using System.Text.Json;
using CleanDomainValidation.Application;
using CleanDomainValidation.Domain;

namespace Tests.ApplicationTests.Mapping;

public delegate MappedValue<T> MapField<T>(RequiredPropertyBuilder<Request<Parameters>, Result<T>> builder, Violation? invalidType);

/// <summary>
/// Checks everything that can happen to a field of the body: valid, missing, null, wrong type and rejected by the factory
/// </summary>
/// <remarks>
/// The type parameter is the type that the map method has to return. Nullable warnings are errors in this project,
/// so a test only compiles if required properties are not nullable
/// </remarks>
internal static class MappingAssert
{
    private static readonly Violation CustomInvalidType = new("Custom.InvalidType", "The type is wrong");
    
    public static void Required<T>(
        string field, string json, T expected, MapField<T> map,
        string? rejected = null, string? wrongElement = null, string wrongType = "true")
    {
        AssertCodes(["Test.Value.Missing"], Map("{}", map));
        AssertCodes(["Test.Value.Missing"], Map(Body(field, "null"), map));
        AssertField(field, json, expected, map, rejected, wrongElement, wrongType);
    }
    
    public static void WithDefault<T>(
        string field, string json, T expected, T defaultValue, MapField<T> map,
        string? rejected = null, string? wrongElement = null, string wrongType = "true")
    {
        AssertValue(defaultValue, Map("{}", map));
        AssertValue(defaultValue, Map(Body(field, "null"), map));
        AssertField(field, json, expected, map, rejected, wrongElement, wrongType);
    }
    
    public static void Optional<T>(
        string field, string json, T expected, MapField<T?> map,
        string? rejected = null, string? wrongElement = null, string wrongType = "true")
    {
        Assert.Null(Map("{}", map).GetValueOrThrow().Value);
        Assert.Null(Map(Body(field, "null"), map).GetValueOrThrow().Value);
        AssertField(field, json, expected, map, rejected, wrongElement, wrongType);
    }
    
    private static void AssertField<T>(
        string field, string json, T expected, MapField<T> map, string? rejected, string? wrongElement, string wrongType)
    {
        AssertValue(expected, Map(Body(field, json), map));
        AssertCodes(["Test.Value.InvalidType"], Map(Body(field, wrongType), map));
        AssertCodes([CustomInvalidType.Code], Map(Body(field, wrongType), map, CustomInvalidType));
        
        if (rejected is not null) AssertCodes([PropertyViolations.Forbidden.Code], Map(Body(field, rejected), map));
        if (wrongElement is null) return;
        
        AssertCodes(["Test.Value[1].InvalidType"], Map(Body(field, wrongElement), map));
        AssertCodes([CustomInvalidType.Code], Map(Body(field, wrongElement), map, CustomInvalidType));
    }
    
    private static string Body(string field, string json) => $"{{\"{field}\":{json}}}";
    
    private static Validated<Result<T>> Map<T>(string body, MapField<T> map, Violation? invalidType = null) =>
        Builder<Result<T>>
            .WithName("Test")
            .BindParameters(JsonSerializer.Deserialize<Request<Parameters>>(body, JsonSerializerOptions.Web)!)
            .BuildUsing(new FieldValidator<T>(map, invalidType));
    
    public static void AssertCodes<T>(string[] expected, Validated<Result<T>> actual) =>
        Assert.Equal(expected, Assert.IsType<Invalid>(actual.Value).Violations.Select(violation => violation.Code).ToArray());
    
    public static void AssertValue<T>(T expected, Validated<Result<T>> actual)
    {
        var value = actual.GetValueOrThrow().Value;
        if (expected is IEnumerable list and not string)
        {
            Assert.Equal(list.Cast<object>().ToArray(), Assert.IsAssignableFrom<IEnumerable>(value).Cast<object>().ToArray());
            return;
        }
        Assert.Equal(expected, value);
    }
    
    private sealed class FieldValidator<T>(MapField<T> map, Violation? invalidType)
        : IValidator<Request<Parameters>, Result<T>>
    {
        public ValidatedRequiredProperty<Result<T>> Configure(
            RequiredPropertyBuilder<Request<Parameters>, Result<T>> builder)
        {
            var value = map(builder, invalidType);
            return builder.Build(v => new Result<T>(v.Get(value)));
        }
    }
}