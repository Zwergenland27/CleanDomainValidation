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
        AssertViolation("Test.Value.Missing", field, Map("{}", map));
        AssertViolation("Test.Value.Missing", field, Map(Body(field, "null"), map));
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
        AssertViolation("Test.Value.InvalidType", field, Map(Body(field, wrongType), map));
        AssertViolation(CustomInvalidType.Code, field, Map(Body(field, wrongType), map, CustomInvalidType));
        
        if (rejected is not null)
        {
            //The second element of a list is rejected
            var path = rejected.StartsWith('[') ? $"{field}[1]" : field;
            AssertViolation(PropertyViolations.Forbidden.Code, path, Map(Body(field, rejected), map));
        }
        if (wrongElement is null) return;
        
        AssertViolation("Test.Value.InvalidType", $"{field}[1]", Map(Body(field, wrongElement), map));
        AssertViolation(CustomInvalidType.Code, $"{field}[1]", Map(Body(field, wrongElement), map, CustomInvalidType));
    }
    
    private static string Body(string field, string json) => $"{{\"{field}\":{json}}}";
    
    private static ValidatedRequest<Result<T>> Map<T>(string body, MapField<T> map, Violation? invalidType = null) =>
        Builder<Result<T>>
            .WithName("Test")
            .BindParameters(JsonSerializer.Deserialize<Request<Parameters>>(body, JsonSerializerOptions.Web)!)
            .BuildUsing(new FieldValidator<T>(map, invalidType));
    
    public static void AssertViolation<T>(string code, string path, ValidatedRequest<Result<T>> actual)
    {
        var violation = Assert.Single(Assert.IsType<InvalidRequest>(actual.Value).Violations);
        Assert.Equal(code, violation.Code);
        Assert.Equal(path, violation.Path);
    }
    
    public static void AssertValue<T>(T expected, ValidatedRequest<Result<T>> actual)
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