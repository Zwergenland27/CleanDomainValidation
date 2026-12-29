using System.Linq.Expressions;

namespace CleanDomainValidation.Application;

internal static class JsonNameExtensions
{
    /// <summary>
    /// Get the json name of a field and use it for the path of all violations of this property
    /// </summary>
    internal static string UseJsonName<TParameters>(this MappableProperty<Request<TParameters>> property, LambdaExpression field)
        where TParameters : notnull
    {
        var name = property.Parameters.GetJsonName(field);
        property.NameStack.SetJsonName(name);
        return name;
    }
}