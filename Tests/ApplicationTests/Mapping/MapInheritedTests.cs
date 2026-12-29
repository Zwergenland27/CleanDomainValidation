using CleanDomainValidation.Application;
using CleanDomainValidation.Application.Extensions;
using static Tests.ApplicationTests.Mapping.MappingAssert;

namespace Tests.ApplicationTests.Mapping;

public class MapInheritedTests
{
    private const string Circle = """{"type":"circle","name":"a","radius":5}""";
    private const string Square = """{"type":"square","name":"b","length":7}""";
    
    private static readonly Shape Default = new Circle("default", 1);
    
    internal static void MapTypes(TypeMappings<ShapeParameters, Shape> types) => types
        .Add<CircleParameters, Circle>(inner =>
        {
            var name = MapName(inner);
            var radius = inner.Property(c => c.Radius).Required().Map(p => p.Radius);
            return inner.Build(v => new Circle(v.Get(name), v.Get(radius)));
        })
        .Add<SquareParameters, Square>(inner =>
        {
            var name = MapName(inner);
            var length = inner.Property(s => s.Length).Required().Map(p => p.Length);
            return inner.Build(v => new Square(v.Get(name), v.Get(length)));
        });
    
    //Shared by all derived types
    private static MappedValue<string> MapName<TParameters, TShape>(RequiredPropertyBuilder<Request<TParameters>, TShape> builder)
        where TParameters : ShapeParameters
        where TShape : Shape =>
        builder.Property(s => s.Name).Required().Map(p => p.Name);
    
    [Theory]
    [InlineData(Circle)]
    [InlineData(Square)]
    public void MapInherited_ShouldMapDerivedType_WhenRequired(string json)
    {
        Required("shape", json, GetExpected(json), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Required()
                .MapInherited(p => p.Shape, MapTypes, invalidType));
    }
    
    [Theory]
    [InlineData(Circle)]
    [InlineData(Square)]
    public void MapInherited_ShouldMapDerivedType_WhenDefaultIsSet(string json)
    {
        WithDefault("optionalShape", json, GetExpected(json), Default, (builder, invalidType) =>
            builder.Property(r => r.Value)
                .WithDefault(Default)
                .MapInherited(p => p.OptionalShape, MapTypes, invalidType));
    }
    
    [Theory]
    [InlineData(Circle)]
    [InlineData(Square)]
    public void MapInherited_ShouldMapDerivedType_WhenOptional(string json)
    {
        Optional("optionalShape", json, GetExpected(json), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Optional()
                .MapInherited(p => p.OptionalShape, MapTypes, invalidType));
    }
    
    [Fact]
    public void MapEachInherited_ShouldMapDerivedTypes_WhenRequired()
    {
        Required<IEnumerable<Shape>>("shapes", $"[{Circle},{Square}]", [new Circle("a", 5), new Square("b", 7)], (builder, invalidType) =>
                builder.ListProperty(r => r.Value)
                    .Required()
                    .MapEachInherited(p => p.Shapes, MapTypes, invalidType), wrongElement: $"[{Circle},true]");
    }
    
    [Fact]
    public void MapEachInherited_ShouldMapDerivedTypes_WhenDefaultIsSet()
    {
        WithDefault<IEnumerable<Shape>>("optionalShapes", $"[{Circle},{Square}]", [new Circle("a", 5), new Square("b", 7)], [Default], (builder, invalidType) =>
                builder.ListProperty(r => r.Value)
                    .WithDefault([Default])
                    .MapEachInherited(p => p.OptionalShapes, MapTypes, invalidType), wrongElement: $"[{Circle},true]");
    }
    
    [Fact]
    public void MapEachInherited_ShouldMapDerivedTypes_WhenOptional()
    {
        Optional<IEnumerable<Shape>>("optionalShapes", $"[{Circle},{Square}]", [new Circle("a", 5), new Square("b", 7)], (builder, invalidType) =>
                builder.ListProperty(r => r.Value)
                    .Optional()
                    .MapEachInherited(p => p.OptionalShapes, MapTypes, invalidType), wrongElement: $"[{Circle},true]");
    }
    
    private static Shape GetExpected(string json) => json == Circle ? new Circle("a", 5) : new Square("b", 7);
}