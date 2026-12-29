using System.Text.Json;
using System.Text.Json.Serialization;
using CleanDomainValidation;
using CleanDomainValidation.Application;
using CleanDomainValidation.Application.Extensions;
using CleanDomainValidation.Domain;

namespace Tests.ApplicationTests;

public class ViolationPathTests
{
    public sealed record ItemParameters(int From, int To, [property: JsonPropertyName("display-name")] string? Name);
    
    public sealed record BodyParameters(List<ItemParameters> Entries);
    
    private static readonly Invalid SharedInvalid = new("Name.Forbidden", "The name is forbidden");
    
    public sealed record Item(int From, int To, string? Name)
    {
        public static Validated<Item> Create(int from, int to, string? name) =>
            from > to ? new Violation("Item.WrongOrder", "From must not be greater than to") : new Item(from, to, name);
    }
    
    public sealed record Body(int UserId, IEnumerable<Item> Items);
    
    private sealed class BodyValidator(RequestValue<int> userId) : IValidator<Request<BodyParameters>, Body>
    {
        public ValidatedRequiredProperty<Body> Configure(RequiredPropertyBuilder<Request<BodyParameters>, Body> builder)
        {
            var id = builder.Property(b => b.UserId).Required().MapValue(userId);
            var items = builder.ListProperty(b => b.Items).Required().MapEachComplex(p => p.Entries, inner =>
            {
                var from = inner.Property(i => i.From).Required().Map(p => p.From);
                var to = inner.Property(i => i.To).Required().Map(p => p.To);
                var name = inner.Property(i => i.Name).Optional().Map(
                    p => p.Name, value => value == "forbidden" ? SharedInvalid : (Validated<string>)value);
                return inner.Build(v => Item.Create(v.Get(from), v.Get(to), v.Get(name)));
            });
            return builder.Build(v => v.Get(id) == 0
                ? (Validated<Body>)new Violation("Body.Rejected", "The body is rejected")
                : new Body(v.Get(id), v.Get(items)));
        }
    }
    
    private static RequestViolation GetViolation(string json, RequestValue<int> userId) => Assert.Single(Assert.IsType<InvalidRequest>(
        Builder<Body>
            .WithName("Test")
            .BindParameters(JsonSerializer.Deserialize<Request<BodyParameters>>(json, JsonSerializerOptions.Web)!)
            .BuildUsing(new BodyValidator(userId)).Value).Violations);
    
    [Fact]
    public void Path_ShouldUseJsonNames_WhenTheyDifferFromTheProperties()
    {
        var violation = GetViolation("""{"entries":[{"from":1,"to":2},{"from":1,"to":2,"display-name":5}]}""", 1);
        Assert.Equal("Test.Items.Name.InvalidType", violation.Code);
        Assert.Equal("entries[1].display-name", violation.Path);
    }
    
    [Fact]
    public void Path_ShouldBeSetForEveryElement_WhenFactoryMethodReturnsSharedInstance()
    {
        Assert.Equal(
            "entries[0].display-name",
            GetViolation("""{"entries":[{"from":1,"to":2,"display-name":"forbidden"}]}""", 1).Path);
        Assert.Equal(
            "entries[1].display-name",
            GetViolation("""{"entries":[{"from":1,"to":2},{"from":1,"to":2,"display-name":"forbidden"}]}""", 1).Path);
    }
    
    [Fact]
    public void Path_ShouldReferenceObject_WhenFactoryMethodOfNestedBuilderFails()
    {
        var violation = GetViolation("""{"entries":[{"from":1,"to":2},{"from":2,"to":1}]}""", 1);
        Assert.Equal("Item.WrongOrder", violation.Code);
        Assert.Equal("entries[1]", violation.Path);
    }
    
    [Fact]
    public void Path_ShouldBeNull_WhenWholeRequestIsRejected()
    {
        Assert.Null(GetViolation("""{"entries":[]}""", 0).Path);
    }
    
    [Fact]
    public void Path_ShouldUsePropertyName_WhenValueIsNotPartOfBody()
    {
        Assert.Equal("userId", GetViolation("""{"entries":[]}""", RequestValue<int>.FromText("a")).Path);
    }
    
    [Fact]
    public void Path_ShouldBeSerialized_WhenViolationIsReturned()
    {
        var json = JsonSerializer.Serialize(new RequestViolation("Code", "Message", "entries[1]"), JsonSerializerOptions.Web);
        Assert.Equal("""{"code":"Code","message":"Message","path":"entries[1]"}""", json);
    }
}