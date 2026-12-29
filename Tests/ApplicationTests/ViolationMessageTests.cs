using System.Text.Json;
using System.Text.Json.Serialization;
using CleanDomainValidation.Application;
using CleanDomainValidation.Application.Extensions;
using CleanDomainValidation.Domain;

namespace Tests.ApplicationTests;

public class ViolationMessageTests
{
    private enum Priority { Low, High }
    
    private enum Theme
    {
        [JsonStringEnumMemberName("dark-red")] DarkRed,
        Blue
    }
    
    [Flags]
    private enum Rights { None = 0, Read = 1, Write = 2 }
    
    private sealed record Nested(int Number);
    
    private sealed record Parameters(
        string Text, int Number, double Fraction, float Single, bool Flag, List<int> Numbers, Nested Nested,
        Priority Priority, List<Priority> Priorities, Theme Theme, Rights Rights);
    
    //The same options as in the ASP.NET Core package
    private static readonly JsonSerializerOptions Strict = new(JsonSerializerDefaults.Web)
    {
        NumberHandling = JsonNumberHandling.Strict,
        Converters = { new JsonStringEnumConverter(allowIntegerValues: false) }
    };
    
    private sealed class FieldValidator(string field) : IValidator<Request<Parameters>, string>
    {
        public ValidatedRequiredProperty<string> Configure(RequiredPropertyBuilder<Request<Parameters>, string> builder)
        {
            Func<ValidatedValues, object> getValue = field switch
            {
                "text" => Get(builder.Property<string>("Text").Required().Map(p => p.Text)),
                "number" => Get(builder.Property<int>("Number").Required().Map(p => p.Number)),
                "fraction" => Get(builder.Property<double>("Fraction").Required().Map(p => p.Fraction)),
                "single" => Get(builder.Property<float>("Single").Required().Map(p => p.Single)),
                "flag" => Get(builder.Property<bool>("Flag").Required().Map(p => p.Flag)),
                "numbers" => Get(builder.ListProperty<int>("Numbers").Required().MapEach(p => p.Numbers)),
                "nested" => Get(builder.Property<int>("Nested").Required().MapComplex(p => p.Nested, inner =>
                {
                    var number = inner.Property<int>("Number").Required().Map(p => p.Number);
                    return inner.Build(v => v.Get(number));
                })),
                "priority" => Get(builder.Property<Priority>("Priority").Required().Map(p => p.Priority)),
                "priorities" => Get(builder.ListProperty<Priority>("Priorities").Required().MapEach(p => p.Priorities)),
                "theme" => Get(builder.Property<Theme>("Theme").Required().Map(p => p.Theme)),
                "rights" => Get(builder.Property<Rights>("Rights").Required().Map(p => p.Rights)),
                _ => throw new ArgumentOutOfRangeException(nameof(field))
            };
            return builder.Build(v => getValue(v).ToString()!);
        }
    }
    
    private static Func<ValidatedValues, object> Get<T>(MappedValue<T> value) where T : notnull => v => v.Get(value);
    
    private static ValidatedRequest<string> Build(string field, string json, JsonSerializerOptions options) => Builder<string>
        .WithName("Test")
        .BindParameters(JsonSerializer.Deserialize<Request<Parameters>>($"{{\"{field}\":{json}}}", options)!)
        .BuildUsing(new FieldValidator(field));
    
    private static string Message(string field, string json, JsonSerializerOptions options) =>
        Assert.Single(Assert.IsType<InvalidRequest>(Build(field, json, options).Value).Violations).Message;

    [Theory]
    [InlineData("text", "5", "Property \"Text\" must be of type string, but was integer.")]
    [InlineData("number", "\"abc\"", "Property \"Number\" must be of type integer, but was string.")]
    [InlineData("number", "1.5", "Property \"Number\" must be of type integer, but was number.")]
    [InlineData("number", "true", "Property \"Number\" must be of type integer, but was boolean.")]
    [InlineData("number", "99999999999", "Property \"Number\" is not a valid integer.")]
    [InlineData("fraction", "true", "Property \"Fraction\" must be of type number, but was boolean.")]
    [InlineData("fraction", "1e999", "Property \"Fraction\" is not a valid number.")]
    [InlineData("single", "1e99", "Property \"Single\" is not a valid number.")]
    [InlineData("flag", "{}", "Property \"Flag\" must be of type boolean, but was object.")]
    [InlineData("numbers", "\"1\"", "Property \"Numbers\" must be of type array, but was string.")]
    [InlineData("numbers", "[1,\"a\"]", "Property \"Numbers[1]\" must be of type integer, but was string.")]
    [InlineData("numbers", "[null]", "Property \"Numbers[0]\" must be of type integer, but was null.")]
    [InlineData("nested", "[]", "Property \"Nested\" must be of type object, but was array.")]
    public void Message_ShouldContainExpectedAndActualType_WhenTypeIsWrong(string field, string json, string message)
    {
        Assert.Equal(message, Message(field, json, Strict));
        Assert.Equal(message, Message(field, json, JsonSerializerOptions.Web));
    }
    
    [Theory]
    [InlineData("priority", "\"Medium\"", "Property \"Priority\" must be one of Low, High, but was \"Medium\".")]
    [InlineData("priority", "\"Low, High\"", "Property \"Priority\" must be one of Low, High, but was \"Low, High\".")]
    [InlineData("priority", "99", "Property \"Priority\" must be one of Low, High, but was 99.")]
    [InlineData("priority", "true", "Property \"Priority\" must be one of Low, High, but was boolean.")]
    [InlineData("priorities", "[\"Low\",\"Medium\"]", "Property \"Priorities[1]\" must be one of Low, High, but was \"Medium\".")]
    public void Message_ShouldContainValidValues_WhenEnumValueIsUnknown(string field, string json, string message)
    {
        Assert.Equal(message, Message(field, json, Strict));
        Assert.Equal(message, Message(field, json, JsonSerializerOptions.Web));
    }
    
    [Fact]
    public void Message_ShouldUseJsonNames_WhenEnumValueHasCustomName()
    {
        Assert.Equal("Property \"Theme\" must be one of dark-red, Blue, but was \"green\".", Message("theme", "\"green\"", Strict));
        Assert.Equal("DarkRed", Build("theme", "\"dark-red\"", Strict).GetValueOrThrow());
    }
    
    [Fact]
    public void Message_ShouldBeShortened_WhenEnumValueIsLong()
    {
        Assert.True(Message("priority", $"\"{new string('x', 5000)}\"", Strict).Length < 150);
    }
    
    [Fact]
    public void Message_ShouldExplainBody_WhenBodyIsNotAnObject()
    {
        var result = Builder<string>
            .WithName("Test")
            .BindParameters(JsonSerializer.Deserialize<Request<Parameters>>("[]", Strict)!)
            .BuildUsing(new FieldValidator("text"));
        Assert.Equal(
            "Property \"Text\" can't be read, because the request must be of type object, but was array.",
            Assert.Single(Assert.IsType<InvalidRequest>(result.Value).Violations).Message);
    }
    
    [Theory]
    [InlineData("\"High\"")]
    [InlineData("\"high\"")]
    public void Map_ShouldAcceptEnumName_WhenNoEnumConverterIsConfigured(string json)
    {
        Assert.Equal("High", Build("priority", json, JsonSerializerOptions.Web).GetValueOrThrow());
        Assert.Equal("High", Build("priority", json, Strict).GetValueOrThrow());
    }
    
    [Fact]
    public void Map_ShouldOnlyAcceptEnumNumber_WhenJsonOptionsAllowIt()
    {
        Assert.Equal("High", Build("priority", "1", JsonSerializerOptions.Web).GetValueOrThrow());
        Assert.Equal("Property \"Priority\" must be one of Low, High, but was 1.", Message("priority", "1", Strict));
    }
    
    [Fact]
    public void Map_ShouldOnlyAcceptNumberInQuotationMarks_WhenJsonOptionsAllowIt()
    {
        Assert.Equal("42", Build("number", "\"42\"", JsonSerializerOptions.Web).GetValueOrThrow());
        Assert.Equal("Property \"Number\" must be of type integer, but was string.", Message("number", "\"42\"", Strict));
    }
    
    [Fact]
    public void Map_ShouldAcceptCombinedValues_WhenEnumHasFlags()
    {
        Assert.Equal("Read, Write", Build("rights", "\"Read, Write\"", Strict).GetValueOrThrow());
    }
}