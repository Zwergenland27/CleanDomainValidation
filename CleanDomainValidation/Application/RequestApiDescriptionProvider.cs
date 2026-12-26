using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace CleanDomainValidation.Application;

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
        foreach (var parameter in context.Results.SelectMany(description => description.ParameterDescriptions))
        {
            if (parameter.Type is not { IsGenericType: true } type) continue;
            if (type.GetGenericTypeDefinition() != typeof(Request<>)) continue;
            parameter.Type = type.GetGenericArguments()[0];
            parameter.ModelMetadata = MetadataProvider.GetMetadataForType(parameter.Type);
        }
    }
}