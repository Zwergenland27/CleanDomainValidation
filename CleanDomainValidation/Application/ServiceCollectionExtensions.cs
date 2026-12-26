using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CleanDomainValidation.Application;

/// <summary>
/// Register CleanDomainValidation in ASP.NET Core
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Configure the json options of minimal APIs and describe <see cref="Request{TParameters}"/> correctly in OpenAPI
    /// </summary>
    /// <remarks>
    /// Numbers in quotation marks are no longer accepted as numbers and enums are represented by their names.
    /// The json options also apply to responses.
    /// </remarks>
    public static IServiceCollection AddCleanDomainValidation(this IServiceCollection services)
    {
        //TODO: Those methods are only available with FrameworkReference Microsoft.AspNetCore.App
        // services.ConfigureHttpJsonOptions(options =>
        // {
        //     options.SerializerOptions.NumberHandling = JsonNumberHandling.Strict;
        //     options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false));
        // });
        services.TryAddEnumerable(ServiceDescriptor.Transient<IApiDescriptionProvider, RequestApiDescriptionProvider>());
        return services;
    }
}