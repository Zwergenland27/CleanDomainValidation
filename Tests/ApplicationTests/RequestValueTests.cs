using System.Text.Json.Serialization;
using CleanDomainValidation;
using CleanDomainValidation.Application;
using CleanDomainValidation.Application.Extensions;
using CleanDomainValidation.Domain;

namespace Tests.ApplicationTests;

public class RequestValueTests
{
    private enum Order
    {
        Name,
        [JsonStringEnumMemberName("departure-date")] DepartureDate
    }
    
    private sealed class ValueValidator<T>(RequestValue<T> value) : IValidator<NoParameters, T> where T : notnull
    {
        public ValidatedRequiredProperty<T> Configure(RequiredPropertyBuilder<NoParameters, T> builder)
        {
            var mapped = builder.Property<T>("Value")
                .Required()
                .MapValue(value);
            return builder.Build(v => v.Get(mapped));
        }
    }
    
    private static ValidatedRequest<T> Map<T>(RequestValue<T> value) where T : notnull => Builder<T>
        .WithName("Test")
        .BindParameters(new NoParameters())
        .BuildUsing(new ValueValidator<T>(value));
    
    private static T Text<T>(string text) where T : notnull => Map(RequestValue<T>.FromText(text)).GetValueOrThrow();
    
    private static RequestViolation GetViolation<T>(string text) where T : notnull =>
        Assert.Single(Assert.IsType<InvalidRequest>(Map(RequestValue<T>.FromText(text)).Value).Violations);
    
    [Fact]
    public void FromText_ShouldConvertEveryPrimitiveType_WhenTextIsValid()
    {
        Assert.Equal("42", Text<string>("42"));
        Assert.True(Text<bool>("true"));
        Assert.False(Text<bool>("False"));
        Assert.Equal((byte)255, Text<byte>("255"));
        Assert.Equal((short)-5, Text<short>("-5"));
        Assert.Equal(5, Text<int>("5"));
        Assert.Equal(5000000000L, Text<long>("5000000000"));
        Assert.Equal(1.5f, Text<float>("1.5"));
        Assert.Equal(1.5, Text<double>("1.5"));
        Assert.Equal(1.10m, Text<decimal>("1.10"));
    }
    
    [Fact]
    public void FromText_ShouldKeepText_WhenTextIsEmptyOrLooksLikeJson()
    {
        Assert.Equal("", Text<string>(""));
        Assert.Equal("null", Text<string>("null"));
        Assert.Equal("{\"a\":1}", Text<string>("{\"a\":1}"));
    }
    
    [Theory]
    [InlineData("Name")]
    [InlineData("name")]
    public void FromText_ShouldFindEnumValue_WhenOnlyTheCasingDiffers(string text)
    {
        Assert.Equal(Order.Name, Text<Order>(text));
    }
    
    [Fact]
    public void FromText_ShouldUseJsonName_WhenEnumValueHasCustomName()
    {
        Assert.Equal(Order.DepartureDate, Text<Order>("departure-date"));
        Assert.Equal("Property \"Value\" must be one of Name, departure-date, but was \"1\".", GetViolation<Order>("1").Message);
    }
    
    [Theory]
    [InlineData("abc", "Property \"Value\" must be of type integer, but was string.")]
    [InlineData("", "Property \"Value\" must be of type integer, but was string.")]
    [InlineData("null", "Property \"Value\" must be of type integer, but was string.")]
    [InlineData("1,2", "Property \"Value\" must be of type integer, but was string.")]
    [InlineData("1.5", "Property \"Value\" must be of type integer, but was number.")]
    [InlineData("99999999999", "Property \"Value\" is not a valid integer.")]
    public void FromText_ShouldAddInvalidTypeViolation_WhenTextIsNotAnInteger(string text, string message)
    {
        Assert.Equal(new RequestViolation("Test.Value.InvalidType", message, "value"), GetViolation<int>(text));
    }
    
    [Fact]
    public void FromText_ShouldAddInvalidTypeViolation_WhenTextIsNotABooleanOrTooBig()
    {
        Assert.Equal("Test.Value.InvalidType", GetViolation<bool>("1").Code);
        Assert.Equal("Test.Value.InvalidType", GetViolation<double>("1e999").Code);
        Assert.Equal("Test.Value.InvalidType", GetViolation<float>("1e99").Code);
    }
    
    [Fact]
    public void FromText_ShouldThrowNotSupportedException_WhenTypeIsNotPrimitive()
    {
        Assert.Throws<NotSupportedException>(() => Text<Guid>("9d5a7c5e-6d0f-4d0a-8f0e-0d8f5d1c9b11"));
        Assert.Throws<NotSupportedException>(() => Text<DateTime>("2026-12-27"));
    }
    
    [Fact]
    public void Conversion_ShouldKeepValue_WhenTypeIsNotPrimitive()
    {
        var id = Guid.NewGuid();
        Assert.Equal(id, Map<Guid>(id).GetValueOrThrow());
    }
    
    [Fact]
    public void Conversion_ShouldKeepDefaultValues_WhenValueIsSet()
    {
        Assert.Equal(0, Map<int>(0).GetValueOrThrow());
        Assert.False(Map<bool>(false).GetValueOrThrow());
        Assert.Equal("", Map<string>("").GetValueOrThrow());
    }
    
    [Fact]
    public void Conversion_ShouldReturnNull_WhenOptionalValueIsNull()
    {
        int? number = null;
        string? text = null;
        
        RequestValue<int>? numberValue = number;
        RequestValue<string>? textValue = text;
        
        Assert.Null(numberValue);
        Assert.Null(textValue);
    }
    
    [Fact]
    public void Conversion_ShouldKeepValue_WhenOptionalValueIsSet()
    {
        int? number = 5;
        string? text = "a";
        
        RequestValue<int>? numberValue = number;
        RequestValue<string>? textValue = text;
        
        Assert.Equal(5, Map(numberValue!.Value).GetValueOrThrow());
        Assert.Equal("a", Map(textValue!.Value).GetValueOrThrow());
    }
    
    [Fact]
    public void Default_ShouldBeMissing_WhenNoValueIsSet()
    {
        Assert.Equal(
            "Test.Value.Missing",
            Assert.Single(Assert.IsType<InvalidRequest>(Map<int>(default).Value).Violations).Code);
    }
}