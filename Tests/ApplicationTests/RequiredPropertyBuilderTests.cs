using CleanDomainValidation;
using CleanDomainValidation.Application;
using CleanDomainValidation.Application.Extensions;
using CleanDomainValidation.Domain;

namespace Tests.ApplicationTests;

public class RequiredPropertyBuilderTests
{
    private static Violation Forbidden => new("Route.Forbidden", "The route is forbidden");
    
    private sealed record Route(string From, string To)
    {
        public static Validated<Route> Create(string from, string to) => from == to ? Forbidden : new Route(from, to);
    }
    
    private static (RequiredPropertyBuilder<NoParameters, Route> Builder, MappedValue<string> From, MappedValue<string> To) Map(string? from, string? to)
    {
        var builder = new RequiredPropertyBuilder<NoParameters, Route>(new NoParameters(), new NameStack(""));
        
        var mappedFrom = builder.Property(r => r.From)
            .Required()
            .MapValue(RequestValue<string>.FromText(from));
        
        var mappedTo = builder.Property(r => r.To)
            .Required()
            .MapValue(RequestValue<string>.FromText(to));
        
        return (builder, mappedFrom, mappedTo);
    }
    
    private static List<string> Codes(ValidatedRequiredProperty<Route> property) =>
        Assert.IsType<InvalidRequest>(property.Build().Value).Violations.Select(violation => violation.Code).ToList();
    
    [Fact]
    public void Build_ShouldReturnValue_WhenConstructorIsUsed()
    {
        var (builder, from, to) = Map("Dresden", "Leipzig");
        Assert.Equal(new Route("Dresden", "Leipzig"), builder.Build(v => new Route(v.Get(from), v.Get(to))).Build().GetValueOrThrow());
    }
    
    [Fact]
    public void Build_ShouldReturnValue_WhenFactoryMethodSucceeds()
    {
        var (builder, from, to) = Map("Dresden", "Leipzig");
        Assert.Equal(new Route("Dresden", "Leipzig"), builder.Build(v => Route.Create(v.Get(from), v.Get(to))).Build().GetValueOrThrow());
    }
    
    [Fact]
    public void Build_ShouldReturnViolation_WhenFactoryMethodFails()
    {
        var (builder, from, to) = Map("Dresden", "Dresden");
        List<string> expected = [Forbidden.Code];
        Assert.Equal(expected, Codes(builder.Build(v => Route.Create(v.Get(from), v.Get(to)))));
    }
    
    [Fact]
    public void Build_ShouldNotCallConstructor_WhenPropertiesAreInvalid()
    {
        var (builder, _, _) = Map(null, null);
        List<string> expected = ["From.Missing", "To.Missing"];
        Assert.Equal(expected, Codes(builder.Build(Route (ValidatedValues _) => throw new InvalidOperationException("Must not be called"))));
    }
    
    [Fact]
    public void Build_ShouldNotCallFactoryMethod_WhenPropertiesAreInvalid()
    {
        var (builder, _, _) = Map(null, null);
        List<string> expected = ["From.Missing", "To.Missing"];
        Assert.Equal(expected, Codes(builder.Build(Validated<Route> (ValidatedValues _) => throw new InvalidOperationException("Must not be called"))));
    }
    
    [Fact]
    public void Map_ShouldThrowInvalidOperationException_WhenFactoryMethodReturnsUninitializedResult()
    {
        var builder = new RequiredPropertyBuilder<NoParameters, Route>(new NoParameters(), new NameStack(""));
        RequestValue<string> value = "Dresden";
        Assert.Throws<InvalidOperationException>(() =>
            builder.Property<string>("From").Required().MapValue(value, _ => default(Validated<string>)));
    }
}