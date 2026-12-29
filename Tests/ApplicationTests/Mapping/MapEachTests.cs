using CleanDomainValidation.Application.Extensions;
using static Tests.ApplicationTests.Mapping.MappingAssert;

namespace Tests.ApplicationTests.Mapping;

public class MapEachTests
{
    [Fact]
    public void MapEach_ShouldReturnFieldValue_WhenRequired()
    {
        Required<IEnumerable<string>>("texts", "[\"a\",\"b\"]", ["a", "b"], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .Required()
                .MapEach(p => p.Texts, invalidType), wrongElement: "[\"a\",true]");
        
        Required<IEnumerable<int>>("numbers", "[5,6]", [5, 6], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .Required()
                .MapEach(p => p.Numbers, invalidType), wrongElement: "[5,true]");
        
        Required<IEnumerable<Color>>("colors", "[\"Blue\",\"Red\"]", [Color.Blue, Color.Red], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .Required()
                .MapEach(p => p.Colors, invalidType), wrongElement: "[\"Blue\",true]");
    }
    
    [Fact]
    public void MapEach_ShouldReturnFieldValue_WhenDefaultIsSet()
    {
        WithDefault<IEnumerable<string>>("optionalTexts", "[\"a\",\"b\"]", ["a", "b"], ["default"], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .WithDefault(["default"])
                .MapEach(p => p.OptionalTexts, invalidType), wrongElement: "[\"a\",true]");
        
        WithDefault<IEnumerable<int>>("optionalNumbers", "[5,6]", [5, 6], [-7], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .WithDefault([-7])
                .MapEach(p => p.OptionalNumbers, invalidType), wrongElement: "[5,true]");
        
        WithDefault<IEnumerable<Color>>("optionalColors", "[\"Blue\",\"Red\"]", [Color.Blue, Color.Red], [Color.Red], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .WithDefault([Color.Red])
                .MapEach(p => p.OptionalColors, invalidType), wrongElement: "[\"Blue\",true]");
    }
    
    [Fact]
    public void MapEach_ShouldReturnFieldValue_WhenOptional()
    {
        Optional<IEnumerable<string>>("optionalTexts", "[\"a\",\"b\"]", ["a", "b"], (builder, invalidType) =>
                builder.ListProperty(r => r.Value)
                    .Optional()
                    .MapEach(p => p.OptionalTexts, invalidType), wrongElement: "[\"a\",true]");
        
        Optional<IEnumerable<int>>("optionalNumbers", "[5,6]", [5, 6], (builder, invalidType) => 
                builder.ListProperty(r => r.Value)
                    .Optional()
                    .MapEach(p => p.OptionalNumbers, invalidType), wrongElement: "[5,true]");
        
        Optional<IEnumerable<Color>>("optionalColors", "[\"Blue\",\"Red\"]", [Color.Blue, Color.Red], (builder, invalidType) =>
                builder.ListProperty(r => r.Value)
                    .Optional()
                    .MapEach(p => p.OptionalColors, invalidType), wrongElement: "[\"Blue\",true]");
    }
    
    [Fact]
    public void MapEach_ShouldReturnEmptyList_WhenListIsEmpty()
    {
        Required<IEnumerable<int>>("numbers", "[]", [], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .Required()
                .MapEach(p => p.Numbers, invalidType));
        
        WithDefault<IEnumerable<int>>("optionalNumbers", "[]", [], [1], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .WithDefault([1])
                .MapEach(p => p.OptionalNumbers, invalidType));
    }
    
    [Fact]
    public void MapEach_ShouldUseConstructorOfClass_WhenRequired()
    {
        Required<IEnumerable<ClassProperty>>("texts", "[\"a\"]", [new ClassProperty("a")], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .Required()
                .MapEach(p => p.Texts, value => new ClassProperty(value), invalidType), wrongElement: "[\"a\",true]");
        
        Required<IEnumerable<ClassProperty>>("numbers", "[5]", [new ClassProperty(5)], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .Required()
                .MapEach(p => p.Numbers, value => new ClassProperty(value), invalidType), wrongElement: "[5,true]");
        
        Required<IEnumerable<ClassProperty>>("colors", "[\"Blue\"]", [new ClassProperty(Color.Blue)], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .Required()
                .MapEach(p => p.Colors, value => new ClassProperty(value), invalidType), wrongElement: "[\"Blue\",true]");
    }
    
    [Fact]
    public void MapEach_ShouldUseConstructorOfStruct_WhenRequired()
    {
        Required<IEnumerable<StructProperty>>("texts", "[\"a\"]", [new StructProperty("a")], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .Required()
                .MapEach(p => p.Texts, value => new StructProperty(value), invalidType), wrongElement: "[\"a\",true]");
        
        Required<IEnumerable<StructProperty>>("numbers", "[5]", [new StructProperty(5)], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .Required()
                .MapEach(p => p.Numbers, value => new StructProperty(value), invalidType), wrongElement: "[5,true]");
        
        Required<IEnumerable<StructProperty>>("colors", "[\"Blue\"]", [new StructProperty(Color.Blue)], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .Required()
                .MapEach(p => p.Colors, value => new StructProperty(value), invalidType), wrongElement: "[\"Blue\",true]");
    }
    
    [Fact]
    public void MapEach_ShouldUseConstructorOfClass_WhenDefaultIsSet()
    {
        WithDefault<IEnumerable<ClassProperty>>("optionalTexts", "[\"a\"]", [new ClassProperty("a")], [new ClassProperty("default")], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .WithDefault([new ClassProperty("default")])
                .MapEach(p => p.OptionalTexts, value => new ClassProperty(value), invalidType), wrongElement: "[\"a\",true]");
        
        WithDefault<IEnumerable<ClassProperty>>("optionalNumbers", "[5]", [new ClassProperty(5)], [new ClassProperty("default")], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .WithDefault([new ClassProperty("default")])
                .MapEach(p => p.OptionalNumbers, value => new ClassProperty(value), invalidType), wrongElement: "[5,true]");
        
        WithDefault<IEnumerable<ClassProperty>>("optionalColors", "[\"Blue\"]", [new ClassProperty(Color.Blue)], [new ClassProperty("default")], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .WithDefault([new ClassProperty("default")])
                .MapEach(p => p.OptionalColors, value => new ClassProperty(value), invalidType), wrongElement: "[\"Blue\",true]");
    }
    
    [Fact]
    public void MapEach_ShouldUseConstructorOfStruct_WhenDefaultIsSet()
    {
        WithDefault<IEnumerable<StructProperty>>("optionalTexts", "[\"a\"]", [new StructProperty("a")], [new StructProperty("default")], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .WithDefault([new StructProperty("default")])
                .MapEach(p => p.OptionalTexts, value => new StructProperty(value), invalidType), wrongElement: "[\"a\",true]");
        
        WithDefault<IEnumerable<StructProperty>>("optionalNumbers", "[5]", [new StructProperty(5)], [new StructProperty("default")], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .WithDefault([new StructProperty("default")])
                .MapEach(p => p.OptionalNumbers, value => new StructProperty(value), invalidType), wrongElement: "[5,true]");
        
        WithDefault<IEnumerable<StructProperty>>("optionalColors", "[\"Blue\"]", [new StructProperty(Color.Blue)], [new StructProperty("default")], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .WithDefault([new StructProperty("default")])
                .MapEach(p => p.OptionalColors, value => new StructProperty(value), invalidType), wrongElement: "[\"Blue\",true]");
    }
    
    [Fact]
    public void MapEach_ShouldUseConstructorOfClass_WhenOptional()
    {
        Optional<IEnumerable<ClassProperty>>("optionalTexts", "[\"a\"]", [new ClassProperty("a")], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .Optional()
                .MapEach(p => p.OptionalTexts, value => new ClassProperty(value), invalidType), wrongElement: "[\"a\",true]");
        
        Optional<IEnumerable<ClassProperty>>("optionalNumbers", "[5]", [new ClassProperty(5)], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .Optional()
                .MapEach(p => p.OptionalNumbers, value => new ClassProperty(value), invalidType), wrongElement: "[5,true]");
        
        Optional<IEnumerable<ClassProperty>>("optionalColors", "[\"Blue\"]", [new ClassProperty(Color.Blue)], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .Optional()
                .MapEach(p => p.OptionalColors, value => new ClassProperty(value), invalidType), wrongElement: "[\"Blue\",true]");
    }
    
    [Fact]
    public void MapEach_ShouldUseConstructorOfStruct_WhenOptional()
    {
        Optional<IEnumerable<StructProperty>>("optionalTexts", "[\"a\"]", [new StructProperty("a")], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .Optional()
                .MapEach(p => p.OptionalTexts, value => new StructProperty(value), invalidType), wrongElement: "[\"a\",true]");
        
        Optional<IEnumerable<StructProperty>>("optionalNumbers", "[5]", [new StructProperty(5)], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .Optional()
                .MapEach(p => p.OptionalNumbers, value => new StructProperty(value), invalidType), wrongElement: "[5,true]");
        
        Optional<IEnumerable<StructProperty>>("optionalColors", "[\"Blue\"]", [new StructProperty(Color.Blue)], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .Optional()
                .MapEach(p => p.OptionalColors, value => new StructProperty(value), invalidType), wrongElement: "[\"Blue\",true]");
    }
    
    [Fact]
    public void MapEach_ShouldUseFactoryOfClass_WhenRequired()
    {
        Required<IEnumerable<ClassProperty>>("texts", "[\"a\"]", [new ClassProperty("a")], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .Required()
                .MapEach(p => p.Texts, ClassProperty.Create, invalidType), rejected: "[\"a\",\"forbidden\"]", wrongElement: "[\"a\",true]");
        
        Required<IEnumerable<ClassProperty>>("numbers", "[5]", [new ClassProperty(5)], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .Required()
                .MapEach(p => p.Numbers, ClassProperty.Create, invalidType), rejected: "[5,-1]", wrongElement: "[5,true]");
        
        Required<IEnumerable<ClassProperty>>("colors", "[\"Blue\"]", [new ClassProperty(Color.Blue)], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .Required()
                .MapEach(p => p.Colors, ClassProperty.Create, invalidType), rejected: "[\"Blue\",\"Forbidden\"]", wrongElement: "[\"Blue\",true]");
    }
    
    [Fact]
    public void MapEach_ShouldUseFactoryOfStruct_WhenRequired()
    {
        Required<IEnumerable<StructProperty>>("texts", "[\"a\"]", [new StructProperty("a")], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .Required()
                .MapEach(p => p.Texts, StructProperty.Create, invalidType), rejected: "[\"a\",\"forbidden\"]", wrongElement: "[\"a\",true]");
        
        Required<IEnumerable<StructProperty>>("numbers", "[5]", [new StructProperty(5)], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .Required()
                .MapEach(p => p.Numbers, StructProperty.Create, invalidType), rejected: "[5,-1]", wrongElement: "[5,true]");
        
        Required<IEnumerable<StructProperty>>("colors", "[\"Blue\"]", [new StructProperty(Color.Blue)], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .Required()
                .MapEach(p => p.Colors, StructProperty.Create, invalidType), rejected: "[\"Blue\",\"Forbidden\"]", wrongElement: "[\"Blue\",true]");
    }
    
    [Fact]
    public void MapEach_ShouldUseFactoryOfClass_WhenDefaultIsSet()
    {
        WithDefault<IEnumerable<ClassProperty>>("optionalTexts", "[\"a\"]", [new ClassProperty("a")], [new ClassProperty("default")], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .WithDefault([new ClassProperty("default")])
                .MapEach(p => p.OptionalTexts, ClassProperty.Create, invalidType), rejected: "[\"a\",\"forbidden\"]", wrongElement: "[\"a\",true]");
        
        WithDefault<IEnumerable<ClassProperty>>("optionalNumbers", "[5]", [new ClassProperty(5)], [new ClassProperty("default")], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .WithDefault([new ClassProperty("default")])
                .MapEach(p => p.OptionalNumbers, ClassProperty.Create, invalidType), rejected: "[5,-1]", wrongElement: "[5,true]");
        
        WithDefault<IEnumerable<ClassProperty>>("optionalColors", "[\"Blue\"]", [new ClassProperty(Color.Blue)], [new ClassProperty("default")], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .WithDefault([new ClassProperty("default")])
                .MapEach(p => p.OptionalColors, ClassProperty.Create, invalidType), rejected: "[\"Blue\",\"Forbidden\"]", wrongElement: "[\"Blue\",true]");
    }
    
    [Fact]
    public void MapEach_ShouldUseFactoryOfStruct_WhenDefaultIsSet()
    {
        WithDefault<IEnumerable<StructProperty>>("optionalTexts", "[\"a\"]", [new StructProperty("a")], [new StructProperty("default")], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .WithDefault([new StructProperty("default")])
                .MapEach(p => p.OptionalTexts, StructProperty.Create, invalidType), rejected: "[\"a\",\"forbidden\"]", wrongElement: "[\"a\",true]");
        
        WithDefault<IEnumerable<StructProperty>>("optionalNumbers", "[5]", [new StructProperty(5)], [new StructProperty("default")], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .WithDefault([new StructProperty("default")])
                .MapEach(p => p.OptionalNumbers, StructProperty.Create, invalidType), rejected: "[5,-1]", wrongElement: "[5,true]");
        
        WithDefault<IEnumerable<StructProperty>>("optionalColors", "[\"Blue\"]", [new StructProperty(Color.Blue)], [new StructProperty("default")], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .WithDefault([new StructProperty("default")])
                .MapEach(p => p.OptionalColors, StructProperty.Create, invalidType), rejected: "[\"Blue\",\"Forbidden\"]", wrongElement: "[\"Blue\",true]");
    }
    
    [Fact]
    public void MapEach_ShouldUseFactoryOfClass_WhenOptional()
    {
        Optional<IEnumerable<ClassProperty>>("optionalTexts", "[\"a\"]", [new ClassProperty("a")], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .Optional()
                .MapEach(p => p.OptionalTexts, ClassProperty.Create, invalidType), rejected: "[\"a\",\"forbidden\"]", wrongElement: "[\"a\",true]");
        
        Optional<IEnumerable<ClassProperty>>("optionalNumbers", "[5]", [new ClassProperty(5)], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .Optional()
                .MapEach(p => p.OptionalNumbers, ClassProperty.Create, invalidType), rejected: "[5,-1]", wrongElement: "[5,true]");
        
        Optional<IEnumerable<ClassProperty>>("optionalColors", "[\"Blue\"]", [new ClassProperty(Color.Blue)], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .Optional()
                .MapEach(p => p.OptionalColors, ClassProperty.Create, invalidType), rejected: "[\"Blue\",\"Forbidden\"]", wrongElement: "[\"Blue\",true]");
    }
    
    [Fact]
    public void MapEach_ShouldUseFactoryOfStruct_WhenOptional()
    {
        Optional<IEnumerable<StructProperty>>("optionalTexts", "[\"a\"]", [new StructProperty("a")], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .Optional()
                .MapEach(p => p.OptionalTexts, StructProperty.Create, invalidType), rejected: "[\"a\",\"forbidden\"]", wrongElement: "[\"a\",true]");
        
        Optional<IEnumerable<StructProperty>>("optionalNumbers", "[5]", [new StructProperty(5)], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .Optional()
                .MapEach(p => p.OptionalNumbers, StructProperty.Create, invalidType), rejected: "[5,-1]", wrongElement: "[5,true]");
        
        Optional<IEnumerable<StructProperty>>("optionalColors", "[\"Blue\"]", [new StructProperty(Color.Blue)], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .Optional()
                .MapEach(p => p.OptionalColors, StructProperty.Create, invalidType), rejected: "[\"Blue\",\"Forbidden\"]", wrongElement: "[\"Blue\",true]");
    }
}