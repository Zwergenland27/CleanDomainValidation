using System.Text.Json.Serialization;
using CleanDomainValidation.Application;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CleanDomainValidation.AspNetCore;

/// <summary>
/// Register CleanDomainValidation in ASP.NET Core
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Configure the json options of minimal APIs and describe <see cref="Request{TParameters}"/> and <see cref="UrlValue{TValue}"/> correctly in OpenAPI
    /// </summary>
    /// <remarks>
    /// Numbers in quotation marks are no longer accepted as numbers and enums are represented by their names.
    /// The json options also apply to responses.
    /// </remarks>
    public static IServiceCollection AddCleanDomainValidation(this IServiceCollection services)
    {
        services.ConfigureHttpJsonOptions(options =>
        {
            options.SerializerOptions.NumberHandling = JsonNumberHandling.Strict;
            options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false));
        });
        services.TryAddEnumerable(ServiceDescriptor.Transient<IApiDescriptionProvider, RequestApiDescriptionProvider>());
        return services;
    }
}