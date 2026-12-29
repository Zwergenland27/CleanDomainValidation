using CleanDomainValidation.Application;
using CleanDomainValidation.AspNetCore;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Tests.AspNetCoreTests;

/// <summary>
/// Real server on a free port, configured like an application that uses the package
/// </summary>
internal sealed class TestServer : IAsyncDisposable
{
    private readonly WebApplication _app;
    public HttpClient Client { get; }
    public IServiceProvider Services => _app.Services;
    
    private TestServer(WebApplication app)
    {
        _app = app;
        Client = new HttpClient(new HttpClientHandler { UseProxy = false }) { BaseAddress = new Uri(app.Urls.First()) };
    }
    
    public static async Task<TestServer> StartAsync(Action<WebApplication> mapEndpoints)
    {
        var builder = WebApplication.CreateBuilder();
        builder.Logging.ClearProviders();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddControllers().AddApplicationPart(typeof(TestServer).Assembly);
        builder.Services.AddCleanDomainValidation();
        var app = builder.Build();
        mapEndpoints(app);
        await app.StartAsync(TestContext.Current.CancellationToken);
        return new TestServer(app);
    }
    
    /// <summary>
    /// Every parameter as "name source type required"
    /// </summary>
    public List<string> Describe(string path) => GetParameters(path)
        .Select(parameter =>
            $"{parameter.Name} {parameter.Source.Id} {parameter.Type.Name} {(parameter.IsRequired ? "required" : "optional")}")
        .ToList();

    public IList<ApiParameterDescription> GetParameters(string path) => Services
        .GetRequiredService<IApiDescriptionGroupCollectionProvider>()
        .ApiDescriptionGroups.Items
        .SelectMany(group => group.Items)
        .Single(description => description.RelativePath == path)
        .ParameterDescriptions;
    
    public static IResult ToResult<T>(ValidatedRequest<T> result) where T : notnull => result switch
    {
        T value => Results.Ok(value.ToString()),
        InvalidRequest invalid => Results.BadRequest(string.Join(";", invalid.Violations.Select(violation => violation.Code)))
    };
    
    public async ValueTask DisposeAsync()
    {
        Client.Dispose();
        await _app.DisposeAsync();
    }
}