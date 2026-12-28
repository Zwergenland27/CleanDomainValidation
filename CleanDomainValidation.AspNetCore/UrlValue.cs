using System.ComponentModel;
using System.Reflection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace CleanDomainValidation.AspNetCore;

/// <summary>
/// Route or query parameter of an endpoint
/// </summary>
/// <remarks>
/// The value is not checked by ASP.NET. It is converted implicitly to <see cref="RequestValue{TValue}"/>,
/// so that missing and wrong values are reported by the validator
/// </remarks>
/// <typeparam name="TValue">Expected type of the value</typeparam>
public readonly struct UrlValue<TValue> where TValue : notnull
{
    private readonly string? _text;
    private UrlValue(string? text) => _text = text;
    
    /// <summary>
    /// Pass the value to a validator
    /// </summary>
    public static implicit operator RequestValue<TValue>(UrlValue<TValue> value) =>
        RequestValue<TValue>.FromText(value._text);
    
    /// <summary>
    /// Called by minimal apis, also if the value is missing. Reads the value from the route or the query
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public static ValueTask<UrlValue<TValue>> BindAsync(HttpContext context, ParameterInfo parameter)
    {
        var name = parameter.Name!;
        var text = context.GetRouteValue(name)?.ToString();
        if (text is null && context.Request.Query.TryGetValue(name, out var values)) text = values.ToString();
        return ValueTask.FromResult(new UrlValue<TValue>(text));
    }
    
    /// <summary>
    /// Called by controllers and for parameters with an attribute like FromHeader.
    /// Always succeeds, so that the validator can report a wrong type
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public static bool TryParse(string? text, IFormatProvider? provider, out UrlValue<TValue> value)
    {
        value = new UrlValue<TValue>(text);
        return true;
    }
}