using CleanDomainValidation.Application.Extensions;
using static Tests.ApplicationTests.Mapping.ValueAssert;

namespace Tests.ApplicationTests.Mapping;

public class MapValueTests
{
    [Fact]
    public void MapValue_ShouldReturnValue_WhenRequired()
    {
        Required("a", "a", "a", (builder, value) =>
            builder.Property(r => r.Value)
                .Required()
                .MapValue(value));
        
        Required("5", 5, 5, (builder, value) =>
            builder.Property(r => r.Value)
                .Required()
                .MapValue(value));
        
        Required("Blue", Color.Blue, Color.Blue, (builder, value) =>
            builder.Property(r => r.Value)
                .Required()
                .MapValue(value));
    }
    
    [Fact]
    public void MapValue_ShouldReturnValue_WhenDefaultIsSet()
    {
        WithDefault("a", "a", "a", "default", (builder, value) =>
            builder.Property(r => r.Value)
                .WithDefault("default")
                .MapValue(value));
        
        WithDefault("5", 5, 5, -7, (builder, value) =>
            builder.Property(r => r.Value)
                .WithDefault(-7)
                .MapValue(value));
        
        WithDefault("Blue", Color.Blue, Color.Blue, Color.Red, (builder, value) =>
            builder.Property(r => r.Value)
                .WithDefault(Color.Red)
                .MapValue(value));
    }
    
    [Fact]
    public void MapValue_ShouldReturnValue_WhenOptional()
    {
        Optional<string, string?>("a", "a", "a", (builder, value) =>
            builder.Property(r => r.Value)
                .Optional()
                .MapValue(value));
        
        Optional<int, int?>("5", 5, 5, (builder, value) =>
            builder.Property(r => r.Value)
                .Optional()
                .MapValue(value));
        
        Optional<Color, Color?>("Blue", Color.Blue, Color.Blue, (builder, value) =>
            builder.Property(r => r.Value)
                .Optional()
                .MapValue(value));
    }
    
    [Fact]
    public void MapValue_ShouldUseConstructorOfClass_WhenRequired()
    {
        Required("a", "a", new ClassProperty("a"), (builder, value) =>
            builder.Property(r => r.Value)
                .Required()
                .MapValue(value, input => new ClassProperty(input)));
        
        Required("5", 5, new ClassProperty(5), (builder, value) =>
            builder.Property(r => r.Value)
                .Required()
                .MapValue(value, input => new ClassProperty(input)));
        
        Required("Blue", Color.Blue, new ClassProperty(Color.Blue), (builder, value) =>
            builder.Property(r => r.Value)
                .Required()
                .MapValue(value, input => new ClassProperty(input)));
    }
    
    [Fact]
    public void MapValue_ShouldUseConstructorOfStruct_WhenRequired()
    {
        Required("a", "a", new StructProperty("a"), (builder, value) =>
            builder.Property(r => r.Value)
                .Required()
                .MapValue(value, input => new StructProperty(input)));
        
        Required("5", 5, new StructProperty(5), (builder, value) =>
            builder.Property(r => r.Value)
                .Required()
                .MapValue(value, input => new StructProperty(input)));
        
        Required("Blue", Color.Blue, new StructProperty(Color.Blue), (builder, value) =>
            builder.Property(r => r.Value)
                .Required()
                .MapValue(value, input => new StructProperty(input)));
    }
    
    [Fact]
    public void MapValue_ShouldUseConstructorOfClass_WhenDefaultIsSet()
    {
        WithDefault("a", "a", new ClassProperty("a"), new ClassProperty("default"), (builder, value) =>
            builder.Property(r => r.Value)
                .WithDefault(new ClassProperty("default"))
                .MapValue(value, input => new ClassProperty(input)));
        
        WithDefault("5", 5, new ClassProperty(5), new ClassProperty("default"), (builder, value) =>
            builder.Property(r => r.Value)
                .WithDefault(new ClassProperty("default"))
                .MapValue(value, input => new ClassProperty(input)));
        
        WithDefault("Blue", Color.Blue, new ClassProperty(Color.Blue), new ClassProperty("default"), (builder, value) =>
            builder.Property(r => r.Value)
                .WithDefault(new ClassProperty("default"))
                .MapValue(value, input => new ClassProperty(input)));
    }
    
    [Fact]
    public void MapValue_ShouldUseConstructorOfStruct_WhenDefaultIsSet()
    {
        WithDefault("a", "a", new StructProperty("a"), new StructProperty("default"), (builder, value) =>
            builder.Property(r => r.Value)
                .WithDefault(new StructProperty("default"))
                .MapValue(value, input => new StructProperty(input)));
        
        WithDefault("5", 5, new StructProperty(5), new StructProperty("default"), (builder, value) =>
            builder.Property(r => r.Value)
                .WithDefault(new StructProperty("default"))
                .MapValue(value, input => new StructProperty(input)));
        
        WithDefault("Blue", Color.Blue, new StructProperty(Color.Blue), new StructProperty("default"), (builder, value) =>
            builder.Property(r => r.Value)
                .WithDefault(new StructProperty("default"))
                .MapValue(value, input => new StructProperty(input)));
    }
    
    [Fact]
    public void MapValue_ShouldUseConstructorOfClass_WhenOptional()
    {
        Optional<string, ClassProperty?>("a", "a", new ClassProperty("a"), (builder, value) =>
            builder.Property(r => r.Value)
                .Optional()
                .MapValue(value, input => new ClassProperty(input)));
        
        Optional<int, ClassProperty?>("5", 5, new ClassProperty(5), (builder, value) =>
            builder.Property(r => r.Value)
                .Optional()
                .MapValue(value, input => new ClassProperty(input)));
        
        Optional<Color, ClassProperty?>("Blue", Color.Blue, new ClassProperty(Color.Blue), (builder, value) =>
            builder.Property(r => r.Value)
                .Optional()
                .MapValue(value, input => new ClassProperty(input)));
    }
    
    [Fact]
    public void MapValue_ShouldUseConstructorOfStruct_WhenOptional()
    {
        Optional<string, StructProperty?>("a", "a", new StructProperty("a"), (builder, value) =>
            builder.Property(r => r.Value)
                .Optional()
                .MapValue(value, input => new StructProperty(input)));
        
        Optional<int, StructProperty?>("5", 5, new StructProperty(5), (builder, value) =>
            builder.Property(r => r.Value)
                .Optional()
                .MapValue(value, input => new StructProperty(input)));
        
        Optional<Color, StructProperty?>("Blue", Color.Blue, new StructProperty(Color.Blue), (builder, value) =>
            builder.Property(r => r.Value)
                .Optional()
                .MapValue(value, input => new StructProperty(input)));
    }
    
    [Fact]
    public void MapValue_ShouldUseFactoryOfClass_WhenRequired()
    {
        Required("a", "a", new ClassProperty("a"), (builder, value) =>
            builder.Property(r => r.Value)
                .Required()
                .MapValue(value, ClassProperty.Create), rejected: "forbidden");
        
        Required("5", 5, new ClassProperty(5), (builder, value) =>
            builder.Property(r => r.Value)
                .Required()
                .MapValue(value, ClassProperty.Create), rejected: "-1");
        
        Required("Blue", Color.Blue, new ClassProperty(Color.Blue), (builder, value) =>
            builder.Property(r => r.Value)
                .Required()
                .MapValue(value, ClassProperty.Create), rejected: "Forbidden");
    }
    
    [Fact]
    public void MapValue_ShouldUseFactoryOfStruct_WhenRequired()
    {
        Required("a", "a", new StructProperty("a"), (builder, value) =>
            builder.Property(r => r.Value)
                .Required()
                .MapValue(value, StructProperty.Create), rejected: "forbidden");
        
        Required("5", 5, new StructProperty(5), (builder, value) =>
            builder.Property(r => r.Value)
                .Required()
                .MapValue(value, StructProperty.Create), rejected: "-1");
        
        Required("Blue", Color.Blue, new StructProperty(Color.Blue), (builder, value) =>
            builder.Property(r => r.Value)
                .Required()
                .MapValue(value, StructProperty.Create), rejected: "Forbidden");
    }
    
    [Fact]
    public void MapValue_ShouldUseFactoryOfClass_WhenDefaultIsSet()
    {
        WithDefault("a", "a", new ClassProperty("a"), new ClassProperty("default"), (builder, value) =>
            builder.Property(r => r.Value)
                .WithDefault(new ClassProperty("default"))
                .MapValue(value, ClassProperty.Create), rejected: "forbidden");
        
        WithDefault("5", 5, new ClassProperty(5), new ClassProperty("default"), (builder, value) =>
            builder.Property(r => r.Value)
                .WithDefault(new ClassProperty("default"))
                .MapValue(value, ClassProperty.Create), rejected: "-1");
        
        WithDefault("Blue", Color.Blue, new ClassProperty(Color.Blue), new ClassProperty("default"), (builder, value) =>
            builder.Property(r => r.Value)
                .WithDefault(new ClassProperty("default"))
                .MapValue(value, ClassProperty.Create), rejected: "Forbidden");
    }
    
    [Fact]
    public void MapValue_ShouldUseFactoryOfStruct_WhenDefaultIsSet()
    {
        WithDefault("a", "a", new StructProperty("a"), new StructProperty("default"), (builder, value) =>
            builder.Property(r => r.Value)
                .WithDefault(new StructProperty("default"))
                .MapValue(value, StructProperty.Create), rejected: "forbidden");
        
        WithDefault("5", 5, new StructProperty(5), new StructProperty("default"), (builder, value) =>
            builder.Property(r => r.Value)
                .WithDefault(new StructProperty("default"))
                .MapValue(value, StructProperty.Create), rejected: "-1");
        
        WithDefault("Blue", Color.Blue, new StructProperty(Color.Blue), new StructProperty("default"), (builder, value) =>
            builder.Property(r => r.Value)
                .WithDefault(new StructProperty("default"))
                .MapValue(value, StructProperty.Create), rejected: "Forbidden");
    }
    
    [Fact]
    public void MapValue_ShouldUseFactoryOfClass_WhenOptional()
    {
        Optional<string, ClassProperty?>("a", "a", new ClassProperty("a"), (builder, value) =>
            builder.Property(r => r.Value)
                .Optional()
                .MapValue(value, ClassProperty.Create), rejected: "forbidden");
        
        Optional<int, ClassProperty?>("5", 5, new ClassProperty(5), (builder, value) =>
            builder.Property(r => r.Value)
                .Optional()
                .MapValue(value, ClassProperty.Create), rejected: "-1");
        
        Optional<Color, ClassProperty?>("Blue", Color.Blue, new ClassProperty(Color.Blue), (builder, value) =>
            builder.Property(r => r.Value)
                .Optional()
                .MapValue(value, ClassProperty.Create), rejected: "Forbidden");
    }
    
    [Fact]
    public void MapValue_ShouldUseFactoryOfStruct_WhenOptional()
    {
        Optional<string, StructProperty?>("a", "a", new StructProperty("a"), (builder, value) =>
            builder.Property(r => r.Value)
                .Optional()
                .MapValue(value, StructProperty.Create), rejected: "forbidden");
        
        Optional<int, StructProperty?>("5", 5, new StructProperty(5), (builder, value) =>
            builder.Property(r => r.Value)
                .Optional()
                .MapValue(value, StructProperty.Create), rejected: "-1");
        
        Optional<Color, StructProperty?>("Blue", Color.Blue, new StructProperty(Color.Blue), (builder, value) =>
            builder.Property(r => r.Value)
                .Optional()
                .MapValue(value, StructProperty.Create), rejected: "Forbidden");
    }
}