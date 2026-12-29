using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Schema;
using CleanDomainValidation.Application;
using CleanDomainValidation.Application.Extensions;
using CleanDomainValidation.AspNetCore;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Tests.ApplicationTests;
using Tests.ApplicationTests.Mapping;

namespace Tests.AspNetCoreTests;

public class RequestEndpointTests
{
    private const string Valid =
        """
        {"name":"Florian","age":30,"type":"Admin","address":{"street":"Hauptstr.","zip":1067},"phones":[]}
        """;
    
    private static Task<TestServer> StartAsync() => TestServer.StartAsync(app =>
        app.MapPut("/users/{id}", (UrlValue<int> id, string filter, Request<UserParameters> request) => TestServer.ToResult(
            Builder<User>
                .WithName("Users.Update")
                .BindParameters(request)
                .BuildUsing(new UserValidator(id)))));
    
    private static Task<HttpResponseMessage> PutAsync(TestServer server, string id, string json) => server.Client.PutAsync(
        $"/users/{id}?filter=a", new StringContent(json, Encoding.UTF8, "application/json"), TestContext.Current.CancellationToken);

    [Fact]
    public async Task Endpoint_ShouldReturnOk_WhenRequestIsValid()
    {
        await using var server = await StartAsync();
        Assert.Equal(HttpStatusCode.OK, (await PutAsync(server, "1", Valid)).StatusCode);
    }
    
    [Fact]
    public async Task Endpoint_ShouldReportUrlAndBodyTogether_WhenBothAreInvalid()
    {
        await using var server = await StartAsync();
        var response = await PutAsync(server, "a", Valid.Replace("30", "\"30\"").Replace("Admin", "King"));
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(
            "Users.Update.Id.InvalidType;Users.Update.Age.InvalidType;Users.Update.Type.InvalidType",
            await response.Content.ReadFromJsonAsync<string>(TestContext.Current.CancellationToken));
    }
    
    [Fact]
    public async Task Endpoint_ShouldReturnBadRequest_WhenJsonIsMalformed()
    {
        await using var server = await StartAsync();
        Assert.Equal(HttpStatusCode.BadRequest, (await PutAsync(server, "1", """{"name":""")).StatusCode);
    }
    
    [Fact]
    public async Task ApiDescription_ShouldContainParameterObject_WhenRequestIsUsed()
    {
        await using var server = await StartAsync();
        List<string> expected =
            ["id Path Int32 required", "filter Query String required", "request Body UserParameters required"];
        Assert.Equal(expected, server.Describe("users/{id}"));
    }

    [Fact]
    public async Task JsonSchema_ShouldDescribeRequiredFieldsAndEnumValues_WhenPackageIsRegistered()
    {
        await using var server = await StartAsync();
        var options =
            new JsonSerializerOptions(server.Services.GetRequiredService<IOptions<JsonOptions>>().Value
                .SerializerOptions);

        options.MakeReadOnly(populateMissingResolver: true);
        var schema = options.GetJsonSchemaAsNode(typeof(UserParameters));

        Assert.Equal("""["name","age","type","address","phones"]""", schema["required"]!.ToJsonString());
        Assert.Equal("""{"type":"integer"}""", schema["properties"]!["age"]!.ToJsonString());
        Assert.Equal("""{"enum":["Admin","Customer"]}""", schema["properties"]!["type"]!.ToJsonString());
    }
    
    [Fact]
    public async Task Endpoint_ShouldReportFieldsOfDerivedType_WhenParametersAreInherited()
    {
        await using var server = await TestServer.StartAsync(app =>
            app.MapPost("/shapes", (Request<ShapesParameters> request) => TestServer.ToResult(
                Builder<Shapes>
                    .WithName("Shapes.Create")
                    .BindParameters(request)
                    .BuildUsing(new ShapesValidator()))));
        
        var response = await server.Client.PostAsync("/shapes", new StringContent(
            """{"items":[{"type":"circle","name":"a","radius":5},{"type":"square","name":"b","length":"7"},{"type":"oval"}]}""",
            Encoding.UTF8, "application/json"), TestContext.Current.CancellationToken);
        
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(
            "Shapes.Create.Items[1].Length.InvalidType;Shapes.Create.Items[2].type.InvalidType",
            await response.Content.ReadFromJsonAsync<string>(TestContext.Current.CancellationToken));
    }
    
    [Fact]
    public async Task JsonSchema_ShouldDescribeDerivedTypes_WhenParametersAreInherited()
    {
        await using var server = await StartAsync();
        var options = new JsonSerializerOptions(server.Services.GetRequiredService<IOptions<JsonOptions>>().Value.SerializerOptions);
        options.MakeReadOnly(populateMissingResolver: true);
        var schema = options.GetJsonSchemaAsNode(typeof(ShapeParameters));
        Assert.Equal("""["type"]""", schema["required"]!.ToJsonString());
        Assert.Equal("""{"const":"circle"}""", schema["anyOf"]![0]!["properties"]!["type"]!.ToJsonString());
        Assert.Equal("""{"const":"square"}""", schema["anyOf"]![1]!["properties"]!["type"]!.ToJsonString());
    }
    
    private sealed record ShapesParameters(List<ShapeParameters> Items);
    
    private sealed record Shapes(IEnumerable<Shape> Items);
    
    private sealed class ShapesValidator : IValidator<Request<ShapesParameters>, Shapes>
    {
        public ValidatedRequiredProperty<Shapes> Configure(RequiredPropertyBuilder<Request<ShapesParameters>, Shapes> builder)
        {
            var items = builder.ListProperty(s => s.Items)
                .Required()
                .MapEachInherited(p => p.Items, MapInheritedTests.MapTypes);
            return builder.Build(v => new Shapes(v.Get(items)));
        }
    }
}