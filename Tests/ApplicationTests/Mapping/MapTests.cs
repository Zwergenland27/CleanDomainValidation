using CleanDomainValidation.Application.Extensions;
using static Tests.ApplicationTests.Mapping.MappingAssert;

namespace Tests.ApplicationTests.Mapping;

public class MapTests
{
    [Fact]
    public void Map_ShouldReturnFieldValue_WhenRequired()
    {
        Required("text", "\"a\"", "a", (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Required()
                .Map(p => p.Text, invalidType));
        
        Required("number", "5", 5, (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Required()
                .Map(p => p.Number, invalidType));
        
        Required("color", "\"Blue\"", Color.Blue, (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Required()
                .Map(p => p.Color, invalidType));
    }
    
    [Fact]
    public void Map_ShouldReturnFieldValue_WhenDefaultIsSet()
    {
        WithDefault("optionalText", "\"a\"", "a", "default", (builder, invalidType) =>
            builder.Property(r => r.Value)
                .WithDefault("default")
                .Map(p => p.OptionalText, invalidType));
        
        WithDefault("optionalNumber", "5", 5, -7, (builder, invalidType) =>
            builder.Property(r => r.Value)
                .WithDefault(-7)
                .Map(p => p.OptionalNumber, invalidType));
        
        WithDefault("optionalColor", "\"Blue\"", Color.Blue, Color.Red, (builder, invalidType) =>
            builder.Property(r => r.Value)
                .WithDefault(Color.Red)
                .Map(p => p.OptionalColor, invalidType));
    }
    
    [Fact]
    public void Map_ShouldReturnFieldValue_WhenOptional()
    {
        Optional<string?>("optionalText", "\"a\"", "a", (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Optional()
                .Map(p => p.OptionalText, invalidType));
        
        Optional<int?>("optionalNumber", "5", 5, (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Optional()
                .Map(p => p.OptionalNumber, invalidType));
        
        Optional<Color?>("optionalColor", "\"Blue\"", Color.Blue, (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Optional()
                .Map(p => p.OptionalColor, invalidType));
    }
    
    [Fact]
    public void Map_ShouldReadEveryPrimitiveType_WhenRequired()
    {
        Required("bool", "true", true, (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Required()
                .Map(p => p.Bool, invalidType), wrongType: "1");
        
        Required("byte", "255", (byte)255, (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Required()
                .Map(p => p.Byte, invalidType));
        
        Required("short", "-5", (short)-5, (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Required()
                .Map(p => p.Short, invalidType));
        
        Required("long", "5000000000", 5000000000L, (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Required()
                .Map(p => p.Long, invalidType));
        
        Required("float", "1.5", 1.5f, (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Required()
                .Map(p => p.Float, invalidType));
        
        Required("double", "1.5", 1.5, (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Required()
                .Map(p => p.Double, invalidType));
        
        Required("decimal", "1.10", 1.10m, (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Required()
                .Map(p => p.Decimal, invalidType));
    }
    
    [Fact]
    public void Map_ShouldUseConstructorOfClass_WhenRequired()
    {
        Required("text", "\"a\"", new ClassProperty("a"), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Required()
                .Map(p => p.Text, value => new ClassProperty(value), invalidType));
        
        Required("number", "5", new ClassProperty(5), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Required()
                .Map(p => p.Number, value => new ClassProperty(value), invalidType));
        
        Required("color", "\"Blue\"", new ClassProperty(Color.Blue), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Required()
                .Map(p => p.Color, value => new ClassProperty(value), invalidType));
    }
    
    [Fact]
    public void Map_ShouldUseConstructorOfStruct_WhenRequired()
    {
        Required("text", "\"a\"", new StructProperty("a"), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Required()
                .Map(p => p.Text, value => new StructProperty(value), invalidType));
        
        Required("number", "5", new StructProperty(5), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Required()
                .Map(p => p.Number, value => new StructProperty(value), invalidType));
        
        Required("color", "\"Blue\"", new StructProperty(Color.Blue), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Required()
                .Map(p => p.Color, value => new StructProperty(value), invalidType));
    }
    
    [Fact]
    public void Map_ShouldUseConstructorOfClass_WhenDefaultIsSet()
    {
        WithDefault("optionalText", "\"a\"", new ClassProperty("a"), new ClassProperty("default"), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .WithDefault(new ClassProperty("default"))
                .Map(p => p.OptionalText, value => new ClassProperty(value), invalidType));
        
        WithDefault("optionalNumber", "5", new ClassProperty(5), new ClassProperty("default"), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .WithDefault(new ClassProperty("default"))
                .Map(p => p.OptionalNumber, value => new ClassProperty(value), invalidType));
        
        WithDefault("optionalColor", "\"Blue\"", new ClassProperty(Color.Blue), new ClassProperty("default"), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .WithDefault(new ClassProperty("default"))
                .Map(p => p.OptionalColor, value => new ClassProperty(value), invalidType));
    }
    
    [Fact]
    public void Map_ShouldUseConstructorOfStruct_WhenDefaultIsSet()
    {
        WithDefault("optionalText", "\"a\"", new StructProperty("a"), new StructProperty("default"), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .WithDefault(new StructProperty("default"))
                .Map(p => p.OptionalText, value => new StructProperty(value), invalidType));
        
        WithDefault("optionalNumber", "5", new StructProperty(5), new StructProperty("default"), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .WithDefault(new StructProperty("default"))
                .Map(p => p.OptionalNumber, value => new StructProperty(value), invalidType));
        
        WithDefault("optionalColor", "\"Blue\"", new StructProperty(Color.Blue), new StructProperty("default"), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .WithDefault(new StructProperty("default"))
                .Map(p => p.OptionalColor, value => new StructProperty(value), invalidType));
    }
    
    [Fact]
    public void Map_ShouldUseConstructorOfClass_WhenOptional()
    {
        Optional<ClassProperty?>("optionalText", "\"a\"", new ClassProperty("a"), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Optional()
                .Map(p => p.OptionalText, value => new ClassProperty(value), invalidType));
        
        Optional<ClassProperty?>("optionalNumber", "5", new ClassProperty(5), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Optional()
                .Map(p => p.OptionalNumber, value => new ClassProperty(value), invalidType));
        
        Optional<ClassProperty?>("optionalColor", "\"Blue\"", new ClassProperty(Color.Blue), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Optional()
                .Map(p => p.OptionalColor, value => new ClassProperty(value), invalidType));
    }
    
    [Fact]
    public void Map_ShouldUseConstructorOfStruct_WhenOptional()
    {
        Optional<StructProperty?>("optionalText", "\"a\"", new StructProperty("a"), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Optional()
                .Map(p => p.OptionalText, value => new StructProperty(value), invalidType));
        
        Optional<StructProperty?>("optionalNumber", "5", new StructProperty(5), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Optional()
                .Map(p => p.OptionalNumber, value => new StructProperty(value), invalidType));
        
        Optional<StructProperty?>("optionalColor", "\"Blue\"", new StructProperty(Color.Blue), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Optional()
                .Map(p => p.OptionalColor, value => new StructProperty(value), invalidType));
    }
    
    [Fact]
    public void Map_ShouldUseFactoryOfClass_WhenRequired()
    {
        Required("text", "\"a\"", new ClassProperty("a"), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Required()
                .Map(p => p.Text, ClassProperty.Create, invalidType), rejected: "\"forbidden\"");
        
        Required("number", "5", new ClassProperty(5), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Required()
                .Map(p => p.Number, ClassProperty.Create, invalidType), rejected: "-1");
        
        Required("color", "\"Blue\"", new ClassProperty(Color.Blue), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Required()
                .Map(p => p.Color, ClassProperty.Create, invalidType), rejected: "\"Forbidden\"");
    }
    
    [Fact]
    public void Map_ShouldUseFactoryOfStruct_WhenRequired()
    {
        Required("text", "\"a\"", new StructProperty("a"), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Required()
                .Map(p => p.Text, StructProperty.Create, invalidType), rejected: "\"forbidden\"");
        
        Required("number", "5", new StructProperty(5), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Required()
                .Map(p => p.Number, StructProperty.Create, invalidType), rejected: "-1");
        
        Required("color", "\"Blue\"", new StructProperty(Color.Blue), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Required()
                .Map(p => p.Color, StructProperty.Create, invalidType), rejected: "\"Forbidden\"");
    }
    
    [Fact]
    public void Map_ShouldUseFactoryOfClass_WhenDefaultIsSet()
    {
        WithDefault("optionalText", "\"a\"", new ClassProperty("a"), new ClassProperty("default"), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .WithDefault(new ClassProperty("default"))
                .Map(p => p.OptionalText, ClassProperty.Create, invalidType), rejected: "\"forbidden\"");
        
        WithDefault("optionalNumber", "5", new ClassProperty(5), new ClassProperty("default"), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .WithDefault(new ClassProperty("default"))
                .Map(p => p.OptionalNumber, ClassProperty.Create, invalidType), rejected: "-1");
        
        WithDefault("optionalColor", "\"Blue\"", new ClassProperty(Color.Blue), new ClassProperty("default"), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .WithDefault(new ClassProperty("default"))
                .Map(p => p.OptionalColor, ClassProperty.Create, invalidType), rejected: "\"Forbidden\"");
    }
    
    [Fact]
    public void Map_ShouldUseFactoryOfStruct_WhenDefaultIsSet()
    {
        WithDefault("optionalText", "\"a\"", new StructProperty("a"), new StructProperty("default"), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .WithDefault(new StructProperty("default"))
                .Map(p => p.OptionalText, StructProperty.Create, invalidType), rejected: "\"forbidden\"");
        
        WithDefault("optionalNumber", "5", new StructProperty(5), new StructProperty("default"), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .WithDefault(new StructProperty("default"))
                .Map(p => p.OptionalNumber, StructProperty.Create, invalidType), rejected: "-1");
        
        WithDefault("optionalColor", "\"Blue\"", new StructProperty(Color.Blue), new StructProperty("default"), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .WithDefault(new StructProperty("default"))
                .Map(p => p.OptionalColor, StructProperty.Create, invalidType), rejected: "\"Forbidden\"");
    }
    
    [Fact]
    public void Map_ShouldUseFactoryOfClass_WhenOptional()
    {
        Optional<ClassProperty?>("optionalText", "\"a\"", new ClassProperty("a"), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Optional()
                .Map(p => p.OptionalText, ClassProperty.Create, invalidType), rejected: "\"forbidden\"");
        
        Optional<ClassProperty?>("optionalNumber", "5", new ClassProperty(5), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Optional()
                .Map(p => p.OptionalNumber, ClassProperty.Create, invalidType), rejected: "-1");
        
        Optional<ClassProperty?>("optionalColor", "\"Blue\"", new ClassProperty(Color.Blue), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Optional()
                .Map(p => p.OptionalColor, ClassProperty.Create, invalidType), rejected: "\"Forbidden\"");
    }
    
    [Fact]
    public void Map_ShouldUseFactoryOfStruct_WhenOptional()
    {
        Optional<StructProperty?>("optionalText", "\"a\"", new StructProperty("a"), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Optional()
                .Map(p => p.OptionalText, StructProperty.Create, invalidType), rejected: "\"forbidden\"");
        
        Optional<StructProperty?>("optionalNumber", "5", new StructProperty(5), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Optional()
                .Map(p => p.OptionalNumber, StructProperty.Create, invalidType), rejected: "-1");
        
        Optional<StructProperty?>("optionalColor", "\"Blue\"", new StructProperty(Color.Blue), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Optional()
                .Map(p => p.OptionalColor, StructProperty.Create, invalidType), rejected: "\"Forbidden\"");
    }
}