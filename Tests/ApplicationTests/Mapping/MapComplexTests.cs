using CleanDomainValidation.Application.Extensions;
using static Tests.ApplicationTests.Mapping.MappingAssert;

namespace Tests.ApplicationTests.Mapping;

public class MapComplexTests
{
    [Fact]
    public void MapComplex_ShouldMapNestedFieldsToClass_WhenRequired()
    {
        Required("class", "{\"number\":5}", new ClassProperty(5), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Required()
                .MapComplex(p => p.Class, inner => 
                {
                    var number = inner.Property<int>("Number").Required().Map(p => p.Number);
                    return inner.Build(v => new ClassProperty(v.Get(number)));
                }, invalidType));
        
        Required("struct", "{\"number\":5}", new ClassProperty(5), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Required()
                .MapComplex(p => p.Struct, inner =>
                {
                    var number = inner.Property<int>("Number").Required().Map(p => p.Number);
                    return inner.Build(v => new ClassProperty(v.Get(number)));
                }, invalidType));
    }
    
    [Fact]
    public void MapComplex_ShouldMapNestedFieldsToStruct_WhenRequired()
    {
        Required("class", "{\"number\":5}", new StructProperty(5), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Required()
                .MapComplex(p => p.Class, inner =>
                {
                    var number = inner.Property<int>("Number").Required().Map(p => p.Number);
                    return inner.Build(v => new StructProperty(v.Get(number)));
                }, invalidType));
        
        Required("struct", "{\"number\":5}", new StructProperty(5), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Required()
                .MapComplex(p => p.Struct, inner =>
                {
                    var number = inner.Property<int>("Number").Required().Map(p => p.Number);
                    return inner.Build(v => new StructProperty(v.Get(number)));
                }, invalidType));
    }
    
    [Fact]
    public void MapComplex_ShouldMapNestedFieldsToClass_WhenDefaultIsSet()
    {
        WithDefault("optionalClass", "{\"number\":5}", new ClassProperty(5), new ClassProperty("default"), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .WithDefault(new ClassProperty("default"))
                .MapComplex(p => p.OptionalClass, inner =>
                {
                    var number = inner.Property<int>("Number").Required().Map(p => p.Number);
                    return inner.Build(v => new ClassProperty(v.Get(number)));
                }, invalidType));
        
        WithDefault("optionalStruct", "{\"number\":5}", new ClassProperty(5), new ClassProperty("default"), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .WithDefault(new ClassProperty("default"))
                .MapComplex(p => p.OptionalStruct, inner =>
                {
                    var number = inner.Property<int>("Number").Required().Map(p => p.Number);
                    return inner.Build(v => new ClassProperty(v.Get(number)));
                }, invalidType));
    }
    
    [Fact]
    public void MapComplex_ShouldMapNestedFieldsToStruct_WhenDefaultIsSet()
    {
        WithDefault("optionalClass", "{\"number\":5}", new StructProperty(5), new StructProperty("default"), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .WithDefault(new StructProperty("default"))
                .MapComplex(p => p.OptionalClass, inner =>
                {
                    var number = inner.Property<int>("Number").Required().Map(p => p.Number);
                    return inner.Build(v => new StructProperty(v.Get(number)));
                }, invalidType));
       
        WithDefault("optionalStruct", "{\"number\":5}", new StructProperty(5), new StructProperty("default"), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .WithDefault(new StructProperty("default"))
                .MapComplex(p => p.OptionalStruct, inner =>
                {
                    var number = inner.Property<int>("Number").Required().Map(p => p.Number);
                    return inner.Build(v => new StructProperty(v.Get(number)));
                }, invalidType));
    }
    
    [Fact]
    public void MapComplex_ShouldMapNestedFieldsToClass_WhenOptional()
    {
        Optional<ClassProperty?>("optionalClass", "{\"number\":5}", new ClassProperty(5), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Optional()
                .MapComplex(p => p.OptionalClass, inner =>
                {
                    var number = inner.Property<int>("Number").Required().Map(p => p.Number);
                    return inner.Build(v => new ClassProperty(v.Get(number)));
                }, invalidType));
       
        Optional<ClassProperty?>("optionalStruct", "{\"number\":5}", new ClassProperty(5), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Optional()
                .MapComplex(p => p.OptionalStruct, inner =>
                {
                    var number = inner.Property<int>("Number").Required().Map(p => p.Number);
                    return inner.Build(v => new ClassProperty(v.Get(number)));
                }, invalidType));
    }
    
    [Fact]
    public void MapComplex_ShouldMapNestedFieldsToStruct_WhenOptional()
    {
        Optional<StructProperty?>("optionalClass", "{\"number\":5}", new StructProperty(5), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Optional()
                .MapComplex(p => p.OptionalClass, inner =>
                {
                    var number = inner.Property<int>("Number").Required().Map(p => p.Number);
                    return inner.Build(v => new StructProperty(v.Get(number)));
                }, invalidType));
        
        Optional<StructProperty?>("optionalStruct", "{\"number\":5}", new StructProperty(5), (builder, invalidType) =>
            builder.Property(r => r.Value)
                .Optional()
                .MapComplex(p => p.OptionalStruct, inner =>
                {
                    var number = inner.Property<int>("Number").Required().Map(p => p.Number);
                    return inner.Build(v => new StructProperty(v.Get(number)));
                }, invalidType));
    }
}