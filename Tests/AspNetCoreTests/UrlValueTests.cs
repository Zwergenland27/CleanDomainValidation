using System.Net;
using CleanDomainValidation;
using CleanDomainValidation.Application;
using CleanDomainValidation.Application.Extensions;
using CleanDomainValidation.AspNetCore;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Tests.AspNetCoreTests;

public enum SortOrder { Name, Date }

public sealed record Search(int Id, int Page, SortOrder Order, int Size, string? Name)
{
    public override string ToString() => $"{Id},{Page},{Order},{Size},{Name}";
}

public sealed class SearchValidator(
    RequestValue<int> id,
    RequestValue<int> page,
    RequestValue<SortOrder> order,
    RequestValue<int>? size,
    RequestValue<string>? name) : IValidator<NoParameters, Search>
{
    public ValidatedRequiredProperty<Search> Configure(RequiredPropertyBuilder<NoParameters, Search> builder)
    {
        var searchId = builder.Property(s => s.Id)
            .Required()
            .MapValue(id);
        
        var searchPage = builder.Property(s => s.Page)
            .Required()
            .MapValue(page);
        
        var searchOrder = builder.Property(s => s.Order)
            .Required()
            .MapValue(order);
        
        var searchSize = builder.Property(s => s.Size)
            .WithDefault(10)
            .MapValue(size);
        
        var searchName = builder.Property(s => s.Name)
            .Optional()
            .MapValue(name);
        
        return builder.Build(v => new Search(
            v.Get(searchId), v.Get(searchPage), v.Get(searchOrder), v.Get(searchSize), v.Get(searchName)));
    }
}

//Controllers have to be public and not nested to be found
[ApiController]
public sealed class SearchController : ControllerBase
{
    [HttpGet("controller/{tenant}/{id}")]
    public IResult Get(
        [FromRoute] UrlValue<int> id, [FromQuery] UrlValue<int> page, [FromQuery] UrlValue<SortOrder> order,
        [FromQuery] UrlValue<int>? size, [FromQuery] UrlValue<string>? name) =>
        UrlValueTests.Handle(id, page, order, size, name);
}

public class UrlValueTests
{
    private sealed record SearchParameters(
        UrlValue<int> Page, UrlValue<SortOrder> Order, UrlValue<int>? Size, UrlValue<string>? Name);
    
    internal static IResult Handle(
        RequestValue<int> id, RequestValue<int> page, RequestValue<SortOrder> order,
        RequestValue<int>? size, RequestValue<string>? name) =>
        TestServer.ToResult(Builder<Search>
            .WithName("Search")
            .BindParameters(new NoParameters())
            .BuildUsing(new SearchValidator(id, page, order, size, name)));
    
    private static Task<TestServer> StartAsync() => TestServer.StartAsync(app =>
    {
        app.MapControllers();
        
        app.MapGet("/direct/{id}", (
                UrlValue<int> id, UrlValue<int> page, UrlValue<SortOrder> order, UrlValue<int>? size, UrlValue<string>? name) =>
            Handle(id, page, order, size, name));
        
        app.MapGet("/object/{id}", (UrlValue<int> id, [AsParameters] SearchParameters search) =>
            Handle(id, search.Page, search.Order, search.Size, search.Name));
        
        app.MapGet("/attributes", (
                [FromHeader(Name = "X-Id")] UrlValue<int> id, [FromQuery(Name = "p")] UrlValue<int> page) =>
            Handle(id, page, SortOrder.Name, null, null));
    });
    
    private static async Task<(HttpStatusCode Status, string? Content)> GetAsync(TestServer server, string url)
    {
        var response = await server.Client.GetAsync(url, TestContext.Current.CancellationToken);
        return (response.StatusCode, await response.Content.ReadFromJsonAsync<string>(TestContext.Current.CancellationToken));
    }
    
    [Theory]
    [InlineData("/direct")]
    [InlineData("/object")]
    [InlineData("/controller/tenant")]
    public async Task Endpoint_ShouldPassValuesToValidator_WhenUrlIsValid(string path)
    {
        await using var server = await StartAsync();
        Assert.Equal(
            (HttpStatusCode.OK, "1,2,Date,5,Dresden Hbf"),
            await GetAsync(server, $"{path}/1?page=2&order=date&size=5&name=Dresden%20Hbf"));
        Assert.Equal((HttpStatusCode.OK, "1,2,Name,10,"), await GetAsync(server, $"{path}/1?page=2&order=Name"));
    }
    
    [Theory]
    [InlineData("/direct")]
    [InlineData("/object")]
    [InlineData("/controller/tenant")]
    public async Task Endpoint_ShouldReportViolations_WhenRequiredValuesAreMissing(string path)
    {
        await using var server = await StartAsync();
        Assert.Equal(
            (HttpStatusCode.BadRequest, "Search.Page.Missing;Search.Order.Missing"), await GetAsync(server, $"{path}/1"));
    }
    
    [Theory]
    [InlineData("/direct")]
    [InlineData("/object")]
    [InlineData("/controller/tenant")]
    public async Task Endpoint_ShouldReportViolations_WhenValuesHaveWrongType(string path)
    {
        await using var server = await StartAsync();
        Assert.Equal(
            (HttpStatusCode.BadRequest,
                "Search.Id.InvalidType;Search.Page.InvalidType;Search.Order.InvalidType;Search.Size.InvalidType"),
            await GetAsync(server, $"{path}/a?page=b&order=c&size=1.5"));
    }
    
    [Fact]
    public async Task Endpoint_ShouldPreferRoute_WhenQueryContainsTheSameName()
    {
        await using var server = await StartAsync();
        Assert.Equal((HttpStatusCode.OK, "1,2,Name,10,"), await GetAsync(server, "/direct/1?id=9&page=2&order=Name"));
    }
    
    [Fact]
    public async Task Endpoint_ShouldReadHeaderAndRenamedQuery_WhenAttributesAreUsed()
    {
        await using var server = await StartAsync();
        server.Client.DefaultRequestHeaders.Add("X-Id", "7");
        Assert.Equal((HttpStatusCode.OK, "7,3,Name,10,"), await GetAsync(server, "/attributes?p=3"));
    }
    
    [Fact]
    public async Task ApiDescription_ShouldContainEveryValueInOrder_WhenParametersAreDeclaredDirectly()
    {
        await using var server = await StartAsync();
        List<string> expected =
        [
            "id Path Int32 required", "page Query Int32 required", "order Query SortOrder required",
            "size Query Int32 optional", "name Query String optional"
        ];
        Assert.Equal(expected, server.Describe("direct/{id}"));
    }
    
    [Fact]
    public async Task ApiDescription_ShouldContainEveryValueInOrder_WhenParametersAreInAnObject()
    {
        await using var server = await StartAsync();
        List<string> expected =
        [
            "id Path Int32 required", "Page Query Int32 required", "Order Query SortOrder required",
            "Size Query Int32 optional", "Name Query String optional"
        ];
        Assert.Equal(expected, server.Describe("object/{id}"));
    }
    
    [Fact]
    public async Task ApiDescription_ShouldNotContainValuesTwice_WhenAttributesAreUsed()
    {
        await using var server = await StartAsync();
        List<string> expected = ["X-Id Header Int32 required", "p Query Int32 required"];
        Assert.Equal(expected, server.Describe("attributes"));
    }
    
    [Fact]
    public async Task ApiDescription_ShouldBeCreated_WhenControllerIgnoresRouteParameter()
    {
        await using var server = await StartAsync();
        var parameters = server.GetParameters("controller/{tenant}/{id}");
        
        //ASP.NET doesn't know the type of a route parameter that the method doesn't use
        Assert.Null(parameters.Single(parameter => parameter.Name == "tenant").Type);
        Assert.Equal(6, parameters.Count);
    }
}