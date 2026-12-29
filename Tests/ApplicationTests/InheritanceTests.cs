using System.Text.Json;
using System.Text.Json.Serialization;
using CleanDomainValidation.Application;
using CleanDomainValidation.Application.Extensions;
using CleanDomainValidation.Domain;
using Tests.ApplicationTests.Mapping;

namespace Tests.ApplicationTests;

/// <summary>
/// Checks the discriminator and where the derived types can come from
/// </summary>
public class InheritanceTests
{
    //The discriminators are the names of the classes
    [JsonPolymorphic(InferClosedTypePolymorphism = true)]
    public closed record AnimalParameters;
    public sealed record CatParameters(int Lives) : AnimalParameters;
    public closed record BirdParameters : AnimalParameters;
    public sealed record OwlParameters(int Wings) : BirdParameters;
    
    //Not configured with an attribute
    public closed record PlantParameters;
    public sealed record TreeParameters(int Height) : PlantParameters;
    
    [JsonDerivedType(typeof(EmailParameters), 1)]
    [JsonDerivedType(typeof(LetterParameters), 2)]
    public interface IMessageParameters { string Text { get; } }
    public sealed record EmailParameters(string Text) : IMessageParameters;
    public sealed record LetterParameters(string Text) : IMessageParameters;
    
    [JsonDerivedType(typeof(IncompleteChildParameters))]
    public abstract record IncompleteParameters;
    public sealed record IncompleteChildParameters : IncompleteParameters;
    
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "Kind")]
    [JsonDerivedType(typeof(TrainParameters), "train")]
    public abstract record VehicleParameters;
    public sealed record TrainParameters : VehicleParameters;
    
    public sealed record Owner<T>(T Value);
    
    private static ValidatedRequest<Owner<TProperty>> Build<TNested, TProperty>(
        string json, Action<TypeMappings<TNested, TProperty>> types, JsonSerializerOptions? options = null, Violation? invalidType = null)
        where TNested : class
        where TProperty : class =>
        Builder<Owner<TProperty>>
            .WithName("Test")
            .BindParameters(JsonSerializer.Deserialize<Request<Owner<TNested>>>(json, options ?? JsonSerializerOptions.Web)!)
            .BuildUsing(new OwnerValidator<TNested, TProperty>(types, invalidType));
    
    private sealed class OwnerValidator<TNested, TProperty>(Action<TypeMappings<TNested, TProperty>> types, Violation? invalidType)
        : IValidator<Request<Owner<TNested>>, Owner<TProperty>>
        where TNested : class
        where TProperty : class
    {
        public ValidatedRequiredProperty<Owner<TProperty>> Configure(
            RequiredPropertyBuilder<Request<Owner<TNested>>, Owner<TProperty>> builder)
        {
            var value = builder.Property(o => o.Value)
                .Required()
                .MapInherited(p => p.Value, types, invalidType);
            return builder.Build(v => new Owner<TProperty>(v.Get(value)));
        }
    }
    
    private static ValidatedRequest<Owner<Shape>> BuildShape(string json, Violation? invalidType = null) =>
        Build<ShapeParameters, Shape>(json, MapInheritedTests.MapTypes, invalidType: invalidType);
    
    private static void AssertViolations<T>(ValidatedRequest<T> actual, params RequestViolation[] expected) where T : notnull =>
        Assert.Equal(expected, Assert.IsType<InvalidRequest>(actual.Value).Violations.ToArray());
    
    private static ValidatedRequiredProperty<string> BuildText<TParameters>(
        RequiredPropertyBuilder<Request<TParameters>, string> builder, string text) where TParameters : notnull =>
        builder.Build(_ => text);
    
    private static void MapAnimals(TypeMappings<AnimalParameters, string> types) => types
        .Add<CatParameters, string>(inner =>
        {
            var lives = inner.Property<int>("Lives").Required().Map(p => p.Lives);
            return inner.Build(v => $"cat {v.Get(lives)}");
        })
        .Add<OwlParameters, string>(inner =>
        {
            var wings = inner.Property<int>("Wings").Required().Map(p => p.Wings);
            return inner.Build(v => $"owl {v.Get(wings)}");
        });
    
    private static void MapPlants(TypeMappings<PlantParameters, string> types) => types
        .Add<TreeParameters, string>(inner =>
        {
            var height = inner.Property<int>("Height").Required().Map(p => p.Height);
            return inner.Build(v => $"tree {v.Get(height)}");
        });
    
    private static void MapMessages(TypeMappings<IMessageParameters, string> types) => types
        .Add<EmailParameters, string>(inner =>
        {
            var text = MapText(inner);
            return inner.Build(v => $"email {v.Get(text)}");
        })
        .Add<LetterParameters, string>(inner =>
        {
            var text = MapText(inner);
            return inner.Build(v => $"letter {v.Get(text)}");
        });
    
    private static MappedValue<string> MapText<TParameters>(RequiredPropertyBuilder<Request<TParameters>, string> builder)
        where TParameters : IMessageParameters =>
        builder.Property<string>("Text").Required().Map(p => p.Text);
    
    [Theory]
    [InlineData("""{"value":{"name":"a","radius":5}}""")]
    [InlineData("""{"value":{"type":null,"name":"a","radius":5}}""")]
    public void Discriminator_ShouldBeMissing_WhenItIsNotSet(string json)
    {
        AssertViolations(BuildShape(json), new RequestViolation(
            "Test.Value.type.Missing", "Property \"type\" is required but missing or null in the request.", "value.type"));
    }
    
    [Theory]
    [InlineData("\"oval\"", "\"oval\"")]
    [InlineData("\"Circle\"", "\"Circle\"")]
    [InlineData("7", "7")]
    [InlineData("1.5", "1.5")]
    [InlineData("true", "boolean")]
    [InlineData("{}", "object")]
    public void Discriminator_ShouldListValidValues_WhenItIsUnknown(string json, string actual)
    {
        AssertViolations(BuildShape($$"""{"value":{"name":"a","type":{{json}} } }"""), new RequestViolation(
            "Test.Value.type.InvalidType", $"Property \"type\" must be one of circle, square, but was {actual}.", "value.type"));
    }
    
    [Fact]
    public void Discriminator_ShouldUseCustomViolation_WhenItIsUnknown()
    {
        var violation = new Violation("Custom", "Unknown shape");
        AssertViolations(BuildShape("""{"value":{"type":"oval"}}""", violation), new RequestViolation(violation.Code, violation.Message, "value.type"));
    }
    
    [Fact]
    public void Discriminator_ShouldBeAccepted_WhenItIsNotTheFirstField()
    {
        var shape = BuildShape("""{"value":{"name":"a","radius":5,"Type":"circle"}}""").GetValueOrThrow();
        Assert.Equal(new Owner<Shape>(new Circle("a", 5)), shape);
    }
    
    [Fact]
    public void Discriminator_ShouldKeepCasingInPath_WhenNameIsCapitalized()
    {
        var result = Build<VehicleParameters, string>("""{"value":{}}""", types => types
            .Add<TrainParameters, string>(inner => BuildText(inner, "train")));
        Assert.Equal("value.Kind", Assert.Single(Assert.IsType<InvalidRequest>(result.Value).Violations).Path);
    }
    
    [Fact]
    public void DerivedType_ShouldReportAllFieldsWithoutDiscriminator_WhenTheyAreInvalid()
    {
        AssertViolations(BuildShape("""{"value":{"type":"circle","radius":"a"}}"""),
            new RequestViolation("Test.Value.Name.Missing", "Property \"Name\" is required but missing or null in the request.", "value.name"),
            new RequestViolation("Test.Value.Radius.InvalidType", "Property \"Radius\" must be of type integer, but was string.", "value.radius"));
    }
    
    [Fact]
    public void ClosedType_ShouldUseClassNames_WhenDiscriminatorsAreInferred()
    {
        Assert.Equal("cat 9", Build<AnimalParameters, string>("""{"value":{"$type":"CatParameters","lives":9}}""", MapAnimals).GetValueOrThrow().Value);
        //BirdParameters is closed as well, so only its derived types can be created
        Assert.Equal("owl 2", Build<AnimalParameters, string>("""{"value":{"$type":"OwlParameters","wings":2}}""", MapAnimals).GetValueOrThrow().Value);
        Assert.Equal(
            ["Test.Value.$type.Missing"],
            Assert.IsType<InvalidRequest>(Build<AnimalParameters, string>("""{"value":{}}""", MapAnimals).Value)
                .Violations.Select(violation => violation.Code).ToArray());
    }
    
    [Fact]
    public void ClosedType_ShouldUseClassNames_WhenInferenceIsEnabledInOptions()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web) { InferClosedTypePolymorphism = true };
        var result = Build<PlantParameters, string>("""{"value":{"$type":"TreeParameters","height":3}}""", MapPlants, options);
        Assert.Equal("tree 3", result.GetValueOrThrow().Value);
    }
    
    [Fact]
    public void Interface_ShouldMapSharedFields_WhenDiscriminatorsAreNumbers()
    {
        Assert.Equal("email a", Build<IMessageParameters, string>("""{"value":{"$type":1,"text":"a"}}""", MapMessages).GetValueOrThrow().Value);
        Assert.Equal("letter b", Build<IMessageParameters, string>("""{"value":{"$type":2,"text":"b"}}""", MapMessages).GetValueOrThrow().Value);
        AssertViolations(Build<IMessageParameters, string>("""{"value":{"$type":"1"}}""", MapMessages), new RequestViolation(
            "Test.Value.$type.InvalidType", "Property \"$type\" must be one of 1, 2, but was \"1\".", "value.$type"));
    }
    
    [Theory]
    [InlineData("{}")]
    [InlineData("""{"value":{"type":"circle","name":"a","radius":5}}""")]
    public void TypeMappings_ShouldThrow_WhenDerivedTypeIsNotMapped(string json)
    {
        var exception = Assert.Throws<InvalidOperationException>(() =>
            Build<ShapeParameters, string>(json, types => types.Add<CircleParameters, string>(inner => BuildText(inner, "circle"))));
        Assert.Contains("SquareParameters must be mapped", exception.Message);
    }
    
    [Fact]
    public void TypeMappings_ShouldThrow_WhenTypeIsNotPartOfContract()
    {
        var exception = Assert.Throws<InvalidOperationException>(() => Build<ShapeParameters, string>("{}", types => types
            .Add<ShapeParameters, string>(inner => BuildText(inner, "shape"))
            .Add<CircleParameters, string>(inner => BuildText(inner, "circle"))
            .Add<SquareParameters, string>(inner => BuildText(inner, "square"))));
        Assert.Contains("ShapeParameters can't be mapped", exception.Message);
    }
    
    [Fact]
    public void TypeMappings_ShouldThrow_WhenTypeIsMappedTwice()
    {
        var exception = Assert.Throws<InvalidOperationException>(() => Build<ShapeParameters, string>("{}", types => types
            .Add<CircleParameters, string>(inner => BuildText(inner, "first"))
            .Add<CircleParameters, string>(inner => BuildText(inner, "second"))));
        Assert.Contains("CircleParameters is already mapped", exception.Message);
    }
    
    [Fact]
    public void MapInherited_ShouldThrow_WhenContractHasNoDerivedTypes()
    {
        var exception = Assert.Throws<InvalidOperationException>(() => Build<PlantParameters, string>("{}", MapPlants));
        Assert.Contains("PlantParameters has no derived types", exception.Message);
    }
    
    [Fact]
    public void MapInherited_ShouldThrow_WhenDiscriminatorIsNotDeclared()
    {
        var exception = Assert.Throws<InvalidOperationException>(() => Build<IncompleteParameters, string>(
            "{}", types => types.Add<IncompleteChildParameters, string>(inner => BuildText(inner, "child"))));
        Assert.Contains("IncompleteChildParameters has no type discriminator", exception.Message);
    }
}