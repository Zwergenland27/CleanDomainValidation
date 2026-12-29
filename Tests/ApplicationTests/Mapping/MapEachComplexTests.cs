using CleanDomainValidation.Application.Extensions;
using static Tests.ApplicationTests.Mapping.MappingAssert;

namespace Tests.ApplicationTests.Mapping;

public class MapEachComplexTests
{
    [Fact]
    public void MapEachComplex_ShouldMapNestedFieldsToClass_WhenRequired()
    {
        Required<IEnumerable<ClassProperty>>("classes", "[{\"number\":5}]", [new ClassProperty(5)], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .Required()
                .MapEachComplex(p => p.Classes, inner =>
                {
                    var number = inner.Property<int>("Number").Required().Map(p => p.Number);
                    return inner.Build(v => new ClassProperty(v.Get(number)));
                }, invalidType), wrongElement: "[{\"number\":5},true]");
        
        Required<IEnumerable<ClassProperty>>("structs", "[{\"number\":5}]", [new ClassProperty(5)], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .Required()
                .MapEachComplex(p => p.Structs, inner =>
                {
                    var number = inner.Property<int>("Number").Required().Map(p => p.Number);
                    return inner.Build(v => new ClassProperty(v.Get(number)));
                }, invalidType), wrongElement: "[{\"number\":5},true]");
    }
    
    [Fact]
    public void MapEachComplex_ShouldMapNestedFieldsToStruct_WhenRequired()
    {
        Required<IEnumerable<StructProperty>>("classes", "[{\"number\":5}]", [new StructProperty(5)], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .Required()
                .MapEachComplex(p => p.Classes, inner =>
                {
                    var number = inner.Property<int>("Number").Required().Map(p => p.Number);
                    return inner.Build(v => new StructProperty(v.Get(number)));
                }, invalidType), wrongElement: "[{\"number\":5},true]");
        
        Required<IEnumerable<StructProperty>>("structs", "[{\"number\":5}]", [new StructProperty(5)], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .Required()
                .MapEachComplex(p => p.Structs, inner =>
            {
                var number = inner.Property<int>("Number").Required().Map(p => p.Number);
                return inner.Build(v => new StructProperty(v.Get(number)));
            }, invalidType), wrongElement: "[{\"number\":5},true]");
    }
    
    [Fact]
    public void MapEachComplex_ShouldMapNestedFieldsToClass_WhenDefaultIsSet()
    {
        WithDefault<IEnumerable<ClassProperty>>("optionalClasses", "[{\"number\":5}]", [new ClassProperty(5)], [new ClassProperty("default")], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .WithDefault([new ClassProperty("default")])
                .MapEachComplex(p => p.OptionalClasses, inner =>
                {
                    var number = inner.Property<int>("Number").Required().Map(p => p.Number);
                    return inner.Build(v => new ClassProperty(v.Get(number)));
                }, invalidType), wrongElement: "[{\"number\":5},true]");
        
        WithDefault<IEnumerable<ClassProperty>>("optionalStructs", "[{\"number\":5}]", [new ClassProperty(5)], [new ClassProperty("default")], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .WithDefault([new ClassProperty("default")])
                .MapEachComplex(p => p.OptionalStructs, inner =>
                {
                    var number = inner.Property<int>("Number").Required().Map(p => p.Number);
                    return inner.Build(v => new ClassProperty(v.Get(number)));
                }, invalidType), wrongElement: "[{\"number\":5},true]");
    }
    
    [Fact]
    public void MapEachComplex_ShouldMapNestedFieldsToStruct_WhenDefaultIsSet()
    {
        WithDefault<IEnumerable<StructProperty>>("optionalClasses", "[{\"number\":5}]", [new StructProperty(5)], [new StructProperty("default")], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .WithDefault([new StructProperty("default")])
                .MapEachComplex(p => p.OptionalClasses, inner =>
                {
                    var number = inner.Property<int>("Number").Required().Map(p => p.Number);
                    return inner.Build(v => new StructProperty(v.Get(number)));
                }, invalidType), wrongElement: "[{\"number\":5},true]");
        
        WithDefault<IEnumerable<StructProperty>>("optionalStructs", "[{\"number\":5}]", [new StructProperty(5)], [new StructProperty("default")], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .WithDefault([new StructProperty("default")])
                .MapEachComplex(p => p.OptionalStructs, inner =>
                {
                    var number = inner.Property<int>("Number").Required().Map(p => p.Number);
                    return inner.Build(v => new StructProperty(v.Get(number)));
                }, invalidType), wrongElement: "[{\"number\":5},true]");
    }
    
    [Fact]
    public void MapEachComplex_ShouldMapNestedFieldsToClass_WhenOptional()
    {
        Optional<IEnumerable<ClassProperty>>("optionalClasses", "[{\"number\":5}]", [new ClassProperty(5)], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .Optional()
                .MapEachComplex(p => p.OptionalClasses, inner =>
                {
                    var number = inner.Property<int>("Number").Required().Map(p => p.Number);
                    return inner.Build(v => new ClassProperty(v.Get(number)));
                }, invalidType), wrongElement: "[{\"number\":5},true]");
        
        Optional<IEnumerable<ClassProperty>>("optionalStructs", "[{\"number\":5}]", [new ClassProperty(5)], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .Optional()
                .MapEachComplex(p => p.OptionalStructs, inner =>
                {
                    var number = inner.Property<int>("Number").Required().Map(p => p.Number);
                    return inner.Build(v => new ClassProperty(v.Get(number)));
                }, invalidType), wrongElement: "[{\"number\":5},true]");
    }
    
    [Fact]
    public void MapEachComplex_ShouldMapNestedFieldsToStruct_WhenOptional()
    {
        Optional<IEnumerable<StructProperty>>("optionalClasses", "[{\"number\":5}]", [new StructProperty(5)], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .Optional()
                .MapEachComplex(p => p.OptionalClasses, inner =>
                {
                    var number = inner.Property<int>("Number").Required().Map(p => p.Number);
                    return inner.Build(v => new StructProperty(v.Get(number)));
                }, invalidType), wrongElement: "[{\"number\":5},true]");
        
        Optional<IEnumerable<StructProperty>>("optionalStructs", "[{\"number\":5}]", [new StructProperty(5)], (builder, invalidType) =>
            builder.ListProperty(r => r.Value)
                .Optional()
                .MapEachComplex(p => p.OptionalStructs, inner =>
                {
                    var number = inner.Property<int>("Number").Required().Map(p => p.Number);
                    return inner.Build(v => new StructProperty(v.Get(number)));
                }, invalidType), wrongElement: "[{\"number\":5},true]");
    }

}