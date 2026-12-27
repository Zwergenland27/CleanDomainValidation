using System.Reflection;
using CleanDomainValidation.Application;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Routing.Patterns;

namespace CleanDomainValidation.AspNetCore;

internal sealed class RequestApiDescriptionProvider: IApiDescriptionProvider
{
    private static readonly EmptyModelMetadataProvider MetadataProvider = new();

    //The descriptions are changed after all providers have created them
    public int Order => 0;
    
    public void OnProvidersExecuting(ApiDescriptionProviderContext context)
    {
    }
    
    public void OnProvidersExecuted(ApiDescriptionProviderContext context)
    {
        foreach (var description in context.Results) AddUrlValues(description);
        foreach (var parameter in context.Results.SelectMany(description => description.ParameterDescriptions))
        {
            if (FindWrapper(parameter.Type) is not { } wrapper) continue;
            
            //Missing values are checked by the validator, so only the type shows if the value is required
            if (wrapper.GetGenericTypeDefinition() == typeof(UrlValue<>))
            {
                parameter.IsRequired = Nullable.GetUnderlyingType(parameter.Type) is null;
            }
            
            parameter.Type = wrapper.GetGenericArguments()[0];
            parameter.ModelMetadata = MetadataProvider.GetMetadataForType(parameter.Type);
        }
    }
    
    /// <summary>
    /// Find Request or UrlValue, also if it is nullable
    /// </summary>
    /// <param name="type">
    /// Can be null despite its annotation: controllers have no type for route parameters that the method doesn't use
    /// </param>
    private static Type? FindWrapper(Type? type)
    {
        if (type is null) return null;

        type = Nullable.GetUnderlyingType(type) ?? type;
        if (!type.IsGenericType) return null;

        var definition = type.GetGenericTypeDefinition();
        return definition == typeof(Request<>) || definition == typeof(UrlValue<>) ? type : null;
    }
    
    /// <summary>
    /// ASP.NET doesn't describe parameters with a BindAsync method, because it can't know where the value is from
    /// </summary>
    private static void AddUrlValues(ApiDescription description)
    {
        var route = RoutePatternFactory.Parse(description.RelativePath ?? "");
        var position = 0;
        foreach (var binding in description.ActionDescriptor.EndpointMetadata.OfType<IParameterBindingMetadata>())
        {
            var described = description.ParameterDescriptions
                .FirstOrDefault(parameter => parameter.Name.Equals(binding.Name, StringComparison.OrdinalIgnoreCase));
            if (described is not null) position = description.ParameterDescriptions.IndexOf(described) + 1;
            if (described is not null || !IsUrlValue(binding.ParameterInfo)) continue;
            
            description.ParameterDescriptions.Insert(position++, new ApiParameterDescription
            {
                Name = binding.Name,
                Type = binding.ParameterInfo.ParameterType,
                Source = route.GetParameter(binding.Name) is null ? BindingSource.Query : BindingSource.Path,
                ParameterDescriptor = new UrlValueDescriptor(binding.ParameterInfo)
            });
        }
    }
    
    //Parameters with an attribute are already described
    private static bool IsUrlValue(ParameterInfo parameter)
    {
        var type = Nullable.GetUnderlyingType(parameter.ParameterType) ?? parameter.ParameterType;
        return type.IsGenericType && type.GetGenericTypeDefinition() == typeof(UrlValue<>)
                                  && !parameter.GetCustomAttributes().Any(attribute =>
                                      attribute is IFromRouteMetadata or IFromQueryMetadata or IFromHeaderMetadata or IFromFormMetadata);
    }
    
    private sealed class UrlValueDescriptor : ParameterDescriptor, IParameterInfoParameterDescriptor
    {
        public ParameterInfo ParameterInfo { get; }
        public UrlValueDescriptor(ParameterInfo parameter)
        {
            ParameterInfo = parameter;
            Name = parameter.Name!;
            ParameterType = parameter.ParameterType;
        }
    }
}