using CleanDomainValidation.Domain;

namespace CleanDomainValidation.Application;

/// <summary>
/// Defines how every derived type of <typeparamref name="TParameters"/> is mapped to <typeparamref name="TProperty"/>
/// </summary>
/// <typeparam name="TParameters">Base type of the parameter objects</typeparam>
/// <typeparam name="TProperty">Base type of the properties</typeparam>
public sealed class TypeMappings<TParameters, TProperty>
    where TParameters : class
    where TProperty : class
{
    private readonly Dictionary<Type, Func<Request<TParameters>, NameStack, ValidatedRequest<TProperty>>> _mappings = [];
    internal TypeMappings() { }
    
    /// <summary>
    /// Map a derived type with a nested builder
    /// </summary>
    /// <param name="propertyBuilder">Maps the fields of the derived type, including the fields of its base type</param>
    /// <typeparam name="TDerivedParameters">Derived type of the parameter object</typeparam>
    /// <typeparam name="TDerivedProperty">Type that is created from it</typeparam>
    public TypeMappings<TParameters, TProperty> Add<TDerivedParameters, TDerivedProperty>(
        Func<RequiredPropertyBuilder<Request<TDerivedParameters>, TDerivedProperty>, ValidatedRequiredProperty<TDerivedProperty>> propertyBuilder)
        where TDerivedParameters : TParameters
        where TDerivedProperty : TProperty
    {
        var added = _mappings.TryAdd(typeof(TDerivedParameters), (request, nameStack) =>
            propertyBuilder(new RequiredPropertyBuilder<Request<TDerivedParameters>, TDerivedProperty>(
                        request.As<TDerivedParameters>(), nameStack))
                    .Build() switch
                {
                    TDerivedProperty property => (TProperty)property,
                    InvalidRequest invalid => invalid
                });
        if (!added) throw new InvalidOperationException($"{typeof(TDerivedParameters).Name} is already mapped.");
        return this;
    }
    
    /// <summary>
    /// The compiler can't check if every derived type is mapped. This is done with every request, regardless of its content,
    /// so that a forgotten type is noticed with the first one.
    /// </summary>
    internal void EnsureComplete(Discriminator discriminator)
    {
        var missing = discriminator.Types.Except(_mappings.Keys).ToList();
        if (missing.Count > 0)
        {
            throw new InvalidOperationException(
                $"{GetNames(missing)} must be mapped, because the json contract of {typeof(TParameters).Name} contains it.");
        }
        var unknown = _mappings.Keys.Except(discriminator.Types).ToList();
        if (unknown.Count > 0)
        {
            throw new InvalidOperationException(
                $"{GetNames(unknown)} can't be mapped, because the json contract of {typeof(TParameters).Name} doesn't contain it.");
        }
    }
    
    internal ValidatedRequest<TProperty> Map(
        Request<TParameters> request, Discriminator discriminator, NameStack nameStack, Violation? invalidType)
    {
        nameStack.PushProperty(discriminator.Name);
        nameStack.SetJsonName(discriminator.Name);
        var type = request.ReadType(discriminator);
        var violation = type switch
        {
            Type => null,
            Missing => nameStack.Locate(new Violation(nameStack.MissingErrorCode, nameStack.MissingErrorMessage)),
            InvalidType { Reason: var reason } => nameStack.Locate(invalidType ?? nameStack.CreateInvalidTypeError(reason))
        };
        
        //The fields of the derived type belong to the object and not to its discriminator
        nameStack.Pop();
        if (type is Type derived) return _mappings[derived](request, nameStack);
        return new InvalidRequest(violation!);
    }
    
    private static string GetNames(IEnumerable<Type> types) => string.Join(", ", types.Select(type => type.Name));
}