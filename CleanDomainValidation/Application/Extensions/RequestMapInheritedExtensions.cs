using System.Linq.Expressions;
using CleanDomainValidation.Domain;

namespace CleanDomainValidation.Application.Extensions;

/// <summary>
/// Map objects whose type depends on a discriminator in the json
/// </summary>
/// <remarks>
/// The derived types and their discriminators are taken from the json contract of the parameter object.
/// </remarks>
public static class RequestMapInheritedExtensions
{
    #region Single
    
    /// <summary>
    /// Map a nested object to the property that belongs to its derived type
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="types">Maps every derived type with its own nested builder</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type or the discriminator is unknown</param>
    public static MappedValue<TProperty> MapInherited<TParameters, TProperty, TNested>(
        this RequiredProperty<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TNested>> field,
        Action<TypeMappings<TNested, TProperty>> types,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : class
        where TNested : class
    {
        var map = CreateMapping(property, types, invalidType);
        return property.Accept(property.Parameters.ReadNested<TNested>(field, property.NameStack), map, invalidType);
    }
    
    /// <summary>
    /// Map a nested object to the property that belongs to its derived type
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="types">Maps every derived type with its own nested builder</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type or the discriminator is unknown</param>
    public static MappedValue<TProperty> MapInherited<TParameters, TProperty, TNested>(
        this PropertyWithDefault<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TNested?>> field,
        Action<TypeMappings<TNested, TProperty>> types,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : class
        where TNested : class
    {
        var map = CreateMapping(property, types, invalidType);
        return property.Accept(property.Parameters.ReadNested<TNested>(field, property.NameStack), map, invalidType);
    }
    
    /// <summary>
    /// Map a nested object to the property that belongs to its derived type
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="types">Maps every derived type with its own nested builder</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type or the discriminator is unknown</param>
    public static MappedValue<TProperty?> MapInherited<TParameters, TProperty, TNested>(
        this OptionalProperty<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TNested?>> field,
        Action<TypeMappings<TNested, TProperty>> types,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : class
        where TNested : class
    {
        var map = CreateMapping(property, types, invalidType);
        return property.CreateValue(property.Accept(property.Parameters.ReadNested<TNested>(field, property.NameStack), map, invalidType) is TProperty mapped ? mapped : null);
    }
    
    #endregion
    
    #region List
    
    /// <summary>
    /// Map every object of a list to the property that belongs to its derived type
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="types">Maps every derived type with its own nested builder</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type or the discriminator is unknown</param>
    public static MappedValue<IEnumerable<TProperty>> MapEachInherited<TParameters, TProperty, TNested>(
        this RequiredProperty<Request<TParameters>, IEnumerable<TProperty>> property,
        Expression<Func<TParameters, IEnumerable<TNested>>> field,
        Action<TypeMappings<TNested, TProperty>> types,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : class
        where TNested : class
    {
        var map = CreateMapping(property, types, invalidType);
        return property.Accept(
            property.Parameters.ReadEachNested<TNested>(field, property.NameStack),
            items => RequestMapEachExtensions.ConvertEach(items, map, property.NameStack, invalidType),
            invalidType);
    }
    
    /// <summary>
    /// Map every object of a list to the property that belongs to its derived type
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="types">Maps every derived type with its own nested builder</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type or the discriminator is unknown</param>
    public static MappedValue<IEnumerable<TProperty>> MapEachInherited<TParameters, TProperty, TNested>(
        this PropertyWithDefault<Request<TParameters>, IEnumerable<TProperty>> property,
        Expression<Func<TParameters, IEnumerable<TNested>?>> field,
        Action<TypeMappings<TNested, TProperty>> types,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : class
        where TNested : class
    {
        var map = CreateMapping(property, types, invalidType);
        return property.Accept(
            property.Parameters.ReadEachNested<TNested>(field, property.NameStack),
            items => RequestMapEachExtensions.ConvertEach(items, map, property.NameStack, invalidType),
            invalidType);
    }
    
    /// <summary>
    /// Map every object of a list to the property that belongs to its derived type
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="types">Maps every derived type with its own nested builder</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type or the discriminator is unknown</param>
    public static MappedValue<IEnumerable<TProperty>?> MapEachInherited<TParameters, TProperty, TNested>(
        this OptionalProperty<Request<TParameters>, IEnumerable<TProperty>> property,
        Expression<Func<TParameters, IEnumerable<TNested>?>> field,
        Action<TypeMappings<TNested, TProperty>> types,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : class
        where TNested : class
    {
        var map = CreateMapping(property, types, invalidType);
        return property.CreateValue(property.Accept(
            property.Parameters.ReadEachNested<TNested>(field, property.NameStack),
            items => RequestMapEachExtensions.ConvertEach(items, map, property.NameStack, invalidType),
            invalidType) is IEnumerable<TProperty> mapped ? mapped : null);
    }
    
    #endregion
    
    private static Func<Request<TNested>, ValidatedRequest<TProperty>> CreateMapping<TParameters, TProperty, TNested>(
        MappableProperty<Request<TParameters>> property, Action<TypeMappings<TNested, TProperty>> types, Violation? invalidType)
        where TParameters : notnull
        where TProperty : class
        where TNested : class
    {
        var mappings = new TypeMappings<TNested, TProperty>();
        types(mappings);
        var discriminator = property.Parameters.GetDiscriminator<TNested>();
        mappings.EnsureComplete(discriminator);
        return nested => mappings.Map(nested, discriminator, property.NameStack, invalidType);
    }
}