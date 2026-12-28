using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Schema;
using CleanDomainValidation.Application;
using CleanDomainValidation.AspNetCore;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Tests.ApplicationTests;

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
}