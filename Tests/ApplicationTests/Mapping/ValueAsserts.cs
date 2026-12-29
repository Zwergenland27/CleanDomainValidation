using CleanDomainValidation;
using CleanDomainValidation.Application;
using CleanDomainValidation.Domain;
using static Tests.ApplicationTests.Mapping.MappingAssert;

namespace Tests.ApplicationTests.Mapping;

public delegate MappedValue<T> MapRequired<TValue, T>(
    RequiredPropertyBuilder<NoParameters, Result<T>> builder, RequestValue<TValue> value) where TValue : notnull;

public delegate MappedValue<T> MapNullable<TValue, T>(
    RequiredPropertyBuilder<NoParameters, Result<T>> builder, RequestValue<TValue>? value) where TValue : notnull;

/// <summary>
/// Checks everything that can happen to a request value: text, existing value, missing, wrong type and rejected by the factory
/// </summary>
internal static class ValueAssert
{
    public static void Required<TValue, T>(
        string text, TValue value, T expected, MapRequired<TValue, T> map, string? rejected = null)
        where TValue : notnull
    {
        AssertViolation("Test.Value.Missing", "value", Map<T>(builder => map(builder, default)));
        AssertViolation("Test.Value.Missing", "value", Map<T>(builder => map(builder, RequestValue<TValue>.FromText(null))));
        AssertExisting(text, value, expected, (builder, input) => map(builder, input), rejected);
    }
    
    public static void WithDefault<TValue, T>(
        string text, TValue value, T expected, T defaultValue, MapNullable<TValue, T> map, string? rejected = null)
        where TValue : notnull
    {
        AssertValue(defaultValue, Map<T>(builder => map(builder, null)));
        AssertValue(defaultValue, Map<T>(builder => map(builder, RequestValue<TValue>.FromText(null))));
        AssertExisting(text, value, expected, (builder, input) => map(builder, input), rejected);
    }
    
    public static void Optional<TValue, T>(
        string text, TValue value, T expected, MapNullable<TValue, T?> map, string? rejected = null)
        where TValue : notnull
    {
        Assert.Null(Map<T?>(builder => map(builder, null)).GetValueOrThrow().Value);
        Assert.Null(Map<T?>(builder => map(builder, RequestValue<TValue>.FromText(null))).GetValueOrThrow().Value);
        AssertExisting<TValue, T?>(text, value, expected, (builder, input) => map(builder, input), rejected);
    }
    
    private static void AssertExisting<TValue, T>(
        string text, TValue value, T expected, MapRequired<TValue, T> map, string? rejected)
        where TValue : notnull
    {
        AssertValue(expected, Map<T>(builder => map(builder, RequestValue<TValue>.FromText(text))));
        AssertValue(expected, Map<T>(builder => map(builder, value)));
        if (rejected is not null)
        {
            AssertViolation(
                PropertyViolations.Forbidden.Code, "value",
                Map<T>(builder => map(builder, RequestValue<TValue>.FromText(rejected))));
        }
        //Every text is a valid string
        if (typeof(TValue) == typeof(string)) return;
        AssertViolation("Test.Value.InvalidType", "value", Map<T>(builder => map(builder, RequestValue<TValue>.FromText("wrong"))));
    }
    
    private static ValidatedRequest<Result<T>> Map<T>(Func<RequiredPropertyBuilder<NoParameters, Result<T>>, MappedValue<T>> map) =>
        Builder<Result<T>>.WithName("Test").BindParameters(new NoParameters()).BuildUsing(new ValueValidator<T>(map));
    
    private sealed class ValueValidator<T>(Func<RequiredPropertyBuilder<NoParameters, Result<T>>, MappedValue<T>> map)
        : IValidator<NoParameters, Result<T>>
    {
        public ValidatedRequiredProperty<Result<T>> Configure(RequiredPropertyBuilder<NoParameters, Result<T>> builder)
        {
            var value = map(builder);
            return builder.Build(v => new Result<T>(v.Get(value)));
        }
    }
}