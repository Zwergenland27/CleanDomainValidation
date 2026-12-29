using CleanDomainValidation.Application;
using CleanDomainValidation.Application.Extensions;
using CleanDomainValidation.Domain;

namespace Tests.ApplicationTests;

public class PropertyBuilderTests
{
    private sealed record Station(string Name, int? Platforms, IEnumerable<int> Tracks, Station? Parent)
    {
        public string GetName() => Name;
    }
    
    private static RequiredPropertyBuilder<NoParameters, Station> CreateBuilder() =>
        new(new NoParameters(), new NameStack("Test"));
    
    private static string MissingCode(RequiredPropertyBuilder<NoParameters, Station> builder)
    {
        var result = builder.Build(_ => new Station("Dresden", null, [], null)).Build();
        return Assert.Single(Assert.IsType<InvalidRequest>(result.Value).Violations).Code;
    }
    
    [Fact]
    public void Property_ShouldUseMemberName_WhenPropertyIsClass()
    {
        var builder = CreateBuilder();
        
        builder.Property(s => s.Name)
            .Required()
            .MapValue(default);
        
        Assert.Equal("Test.Name.Missing", MissingCode(builder));
    }
    
    [Fact]
    public void Property_ShouldUseMemberName_WhenPropertyIsNullableStruct()
    {
        var builder = CreateBuilder();
        
        var platforms = builder.Property(s => s.Platforms)
            .Required()
            .MapValue(default);
        
        Assert.IsType<MappedValue<int>>(platforms);
        Assert.Equal("Test.Platforms.Missing", MissingCode(builder));
    }
    
    [Fact]
    public void Property_ShouldUseCustomName_WhenExpressionAndNameArePassed()
    {
        var builder = CreateBuilder();
        
        builder.Property(s => s.Name, "Title")
            .Required()
            .MapValue(default);
        
        Assert.Equal("Test.Title.Missing", MissingCode(builder));
    }
    
    [Fact]
    public void Property_ShouldUseCustomName_WhenOnlyNameIsPassed()
    {
        var builder = CreateBuilder();
        
        builder.Property<int>("Number")
            .Required()
            .MapValue(default);
        
        Assert.Equal("Test.Number.Missing", MissingCode(builder));
    }
    
    [Fact]
    public void Property_ShouldThrowInvalidOperationException_WhenExpressionReferencesItself()
    {
        Assert.Throws<InvalidOperationException>(() => CreateBuilder().Property(s => s));
    }
    
    [Fact]
    public void Property_ShouldAcceptSelfReference_WhenNameIsPassed()
    {
        var builder = CreateBuilder();
        
        builder.Property(s => s, "Station")
            .Required()
            .MapValue(default);
        
        Assert.Equal("Test.Station.Missing", MissingCode(builder));
    }
    
    [Fact]
    public void Property_ShouldThrowInvalidOperationException_WhenExpressionIsNotAProperty()
    {
        Assert.Throws<InvalidOperationException>(() => CreateBuilder().Property(s => s.GetName()));
    }
    
    [Fact]
    public void Property_ShouldThrowInvalidOperationException_WhenPreviousPropertyIsNotMapped()
    {
        var builder = CreateBuilder();
        
        builder.Property(s => s.Name)
            .Required();
        
        var exception = Assert.Throws<InvalidOperationException>(() => builder.Property(s => s.Platforms));
        Assert.Contains("Name", exception.Message);
    }
    
    [Fact]
    public void Build_ShouldThrowInvalidOperationException_WhenPropertyIsNotMapped()
    {
        var builder = CreateBuilder();
        
        builder.Property(s => s.Name)
            .Required();
        
        Assert.Throws<InvalidOperationException>(() => MissingCode(builder));
    }
    
    [Fact]
    public void ListProperty_ShouldUseMemberName_WhenExpressionIsPassed()
    {
        var builder = CreateBuilder();
        
        builder.ListProperty(s => s.Tracks)
            .Required()
            .MapValue(default);
        
        Assert.Equal("Test.Tracks.Missing", MissingCode(builder));
    }
    
    [Fact]
    public void ListProperty_ShouldUseCustomName_WhenNameIsPassed()
    {
        var builder = CreateBuilder();
        
        builder.ListProperty(s => s.Tracks, "Rails")
            .Required()
            .MapValue(default);
        
        Assert.Equal("Test.Rails.Missing", MissingCode(builder));
    }
    
    [Fact]
    public void ListProperty_ShouldUseCustomName_WhenOnlyNameIsPassed()
    {
        var builder = CreateBuilder();
        
        builder.ListProperty<int>("Numbers")
            .Required()
            .MapValue(default);
        
        Assert.Equal("Test.Numbers.Missing", MissingCode(builder));
    }
    
    [Fact]
    public void Required_ShouldUseDefaultMessage_WhenNothingIsPassed()
    {
        var builder = CreateBuilder();
        
        builder.Property(s => s.Name)
            .Required()
            .MapValue(default);
        
        Assert.Equal(
            new RequestViolation("Test.Name.Missing", "Property \"Name\" is required but missing or null in the request.", "name"),
            Missing(builder));
    }
    
    [Fact]
    public void Required_ShouldUseCustomMessage_WhenMessageIsPassed()
    {
        var builder = CreateBuilder();
        
        builder.Property(s => s.Name)
            .Required("The name is needed")
            .MapValue(default);
        
        Assert.Equal(new RequestViolation("Test.Name.Missing", "The name is needed", "name"), Missing(builder));
    }
    
    [Fact]
    public void Required_ShouldUseCustomViolation_WhenViolationIsPassed()
    {
        var violation = new Violation("Station.Unnamed", "A station needs a name");
        var builder = CreateBuilder();

        builder.Property(s => s.Name)
            .Required(violation)
            .MapValue(default);
        
        Assert.Equal(new RequestViolation(violation.Code, violation.Message, "name"), Missing(builder));
    }
    
    private static RequestViolation Missing(RequiredPropertyBuilder<NoParameters, Station> builder) =>
        Assert.Single(Assert.IsType<InvalidRequest>(
            builder.Build(_ => new Station("Dresden", null, [], null)).Build().Value).Violations);
}