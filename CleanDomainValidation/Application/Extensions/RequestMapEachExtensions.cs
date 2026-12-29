using System.Linq.Expressions;
using CleanDomainValidation.Domain;

namespace CleanDomainValidation.Application.Extensions;

/// <summary>
/// Map lists of a <see cref="Request{TParameters}"/>
/// </summary>
public static class RequestMapEachExtensions
{
    #region Direct
    /// <summary>
    /// Map every element of a list that already has the type of the property
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static MappedValue<IEnumerable<TProperty>> MapEach<TParameters, TProperty>(
        this RequiredProperty<Request<TParameters>, IEnumerable<TProperty>> property,
        Expression<Func<TParameters, IEnumerable<TProperty>>> field,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : notnull =>
        property.Accept(
            property.Parameters.ReadEach<TProperty>(property.UseJsonName(field)),
            items => property.ConvertEach<TProperty, TProperty>(
                items, value => value, invalidType),
            invalidType);
    
    /// <summary>
    /// Map every element of a list that already has the type of the property
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static MappedValue<IEnumerable<TProperty>> MapEach<TParameters, TProperty>(
        this PropertyWithDefault<Request<TParameters>, IEnumerable<TProperty>> property,
        Expression<Func<TParameters, IEnumerable<TProperty>?>> field,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : notnull =>
        property.Accept(
            property.Parameters.ReadEach<TProperty>(property.UseJsonName(field)),
            items => property.ConvertEach<TProperty, TProperty>(
                items, value => value, invalidType),
            invalidType);
    
    /// <summary>
    /// Map every element of a list that already has the type of the property
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static MappedValue<IEnumerable<TProperty>?> MapEach<TParameters, TProperty>(
        this OptionalProperty<Request<TParameters>, IEnumerable<TProperty>> property,
        Expression<Func<TParameters, IEnumerable<TProperty>?>> field,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : notnull =>
        property.CreateValue(property.Accept(
            property.Parameters.ReadEach<TProperty>(property.UseJsonName(field)),
            items => property.ConvertEach<TProperty, TProperty>(
                items, value => value, invalidType),
            invalidType) is IEnumerable<TProperty> mapped ? mapped : null);
    
    #endregion
    
    #region Constructor
    
    /// <summary>
    /// Create every element of a list with its constructor
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="constructor">Creates the property from the value</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static MappedValue<IEnumerable<TProperty>> MapEach<TParameters, TProperty, TValue>(
        this RequiredProperty<Request<TParameters>, IEnumerable<TProperty>> property,
        Expression<Func<TParameters, IEnumerable<TValue>>> field,
        Func<TValue, TProperty> constructor,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : notnull
        where TValue : notnull =>
        property.Accept(
            property.Parameters.ReadEach<TValue>(property.UseJsonName(field)),
            items => property.ConvertEach<TValue, TProperty>(
                items, value => constructor(value), invalidType),
            invalidType);
    
    /// <summary>
    /// Create every element of a list with its constructor
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="constructor">Creates the property from the value</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static MappedValue<IEnumerable<TProperty>> MapEach<TParameters, TProperty, TValue>(
        this PropertyWithDefault<Request<TParameters>, IEnumerable<TProperty>> property,
        Expression<Func<TParameters, IEnumerable<TValue>?>> field,
        Func<TValue, TProperty> constructor,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : notnull
        where TValue : notnull =>
        property.Accept(
            property.Parameters.ReadEach<TValue>(property.UseJsonName(field)),
            items => property.ConvertEach<TValue, TProperty>(
                items, value => constructor(value), invalidType),
            invalidType);
    
    /// <summary>
    /// Create every element of a list with its constructor
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="constructor">Creates the property from the value</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static MappedValue<IEnumerable<TProperty>?> MapEach<TParameters, TProperty, TValue>(
        this OptionalProperty<Request<TParameters>, IEnumerable<TProperty>> property,
        Expression<Func<TParameters, IEnumerable<TValue>?>> field,
        Func<TValue, TProperty> constructor,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : notnull
        where TValue : notnull =>
        property.CreateValue(property.Accept(
            property.Parameters.ReadEach<TValue>(property.UseJsonName(field)),
            items => property.ConvertEach<TValue, TProperty>(
                items, value => constructor(value), invalidType),
            invalidType) is IEnumerable<TProperty> mapped ? mapped : null);
    
    #endregion
    
    #region Factory
    
    /// <summary>
    /// Create every element of a list with a factory method that can fail
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="factoryMethod">Creates the property from the value and can fail</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static MappedValue<IEnumerable<TProperty>> MapEach<TParameters, TProperty, TValue>(
        this RequiredProperty<Request<TParameters>, IEnumerable<TProperty>> property,
        Expression<Func<TParameters, IEnumerable<TValue>>> field,
        Func<TValue, Validated<TProperty>> factoryMethod,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : notnull
        where TValue : notnull =>
        property.Accept(
            property.Parameters.ReadEach<TValue>(property.UseJsonName(field)),
            items => property.ConvertEach(
                items, property.Locate(factoryMethod), invalidType),
            invalidType);
    
    /// <summary>
    /// Create every element of a list with a factory method that can fail
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="factoryMethod">Creates the property from the value and can fail</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static MappedValue<IEnumerable<TProperty>> MapEach<TParameters, TProperty, TValue>(
        this PropertyWithDefault<Request<TParameters>, IEnumerable<TProperty>> property,
        Expression<Func<TParameters, IEnumerable<TValue>?>> field,
        Func<TValue, Validated<TProperty>> factoryMethod,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : notnull
        where TValue : notnull =>
        property.Accept(
            property.Parameters.ReadEach<TValue>(property.UseJsonName(field)),
            items => property.ConvertEach(
                items, property.Locate(factoryMethod), invalidType),
            invalidType);
    
    /// <summary>
    /// Create every element of a list with a factory method that can fail
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="factoryMethod">Creates the property from the value and can fail</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static MappedValue<IEnumerable<TProperty>?> MapEach<TParameters, TProperty, TValue>(
        this OptionalProperty<Request<TParameters>, IEnumerable<TProperty>> property,
        Expression<Func<TParameters, IEnumerable<TValue>?>> field,
        Func<TValue, Validated<TProperty>> factoryMethod,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : notnull
        where TValue : notnull =>
        property.CreateValue(property.Accept(
            property.Parameters.ReadEach<TValue>(property.UseJsonName(field)),
            items => property.ConvertEach(
                items, property.Locate(factoryMethod), invalidType),
            invalidType) is IEnumerable<TProperty> mapped ? mapped : null);
    
    #endregion
    
    #region Complex
    
    /// <summary>
    /// Map every object of a list with a nested builder
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="propertyBuilder">Maps the fields of the nested object</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static MappedValue<IEnumerable<TProperty>> MapEachComplex<TParameters, TProperty, TNested>(
        this RequiredProperty<Request<TParameters>, IEnumerable<TProperty>> property,
        Expression<Func<TParameters, IEnumerable<TNested>>> field,
        Func<RequiredPropertyBuilder<Request<TNested>, TProperty>, ValidatedRequiredProperty<TProperty>> propertyBuilder,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : notnull
        where TNested : notnull =>
        property.Accept(
            property.Parameters.ReadEachNested<TNested>(property.UseJsonName(field)),
            items => property.ConvertEach(
                items, property.Nested(propertyBuilder), invalidType),
            invalidType);
    
    /// <summary>
    /// Map every object of a list with a nested builder
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="propertyBuilder">Maps the fields of the nested object</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static MappedValue<IEnumerable<TProperty>> MapEachComplex<TParameters, TProperty, TNested>(
        this PropertyWithDefault<Request<TParameters>, IEnumerable<TProperty>> property,
        Expression<Func<TParameters, IEnumerable<TNested>?>> field,
        Func<RequiredPropertyBuilder<Request<TNested>, TProperty>, ValidatedRequiredProperty<TProperty>> propertyBuilder,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : notnull
        where TNested : notnull =>
        property.Accept(
            property.Parameters.ReadEachNested<TNested>(property.UseJsonName(field)),
            items => property.ConvertEach(
                items, property.Nested(propertyBuilder), invalidType),
            invalidType);
    
    /// <summary>
    /// Map every object of a list with a nested builder
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="propertyBuilder">Maps the fields of the nested object</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static MappedValue<IEnumerable<TProperty>?> MapEachComplex<TParameters, TProperty, TNested>(
        this OptionalProperty<Request<TParameters>, IEnumerable<TProperty>> property,
        Expression<Func<TParameters, IEnumerable<TNested>?>> field,
        Func<RequiredPropertyBuilder<Request<TNested>, TProperty>, ValidatedRequiredProperty<TProperty>> propertyBuilder,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : notnull
        where TNested : notnull =>
        property.CreateValue(property.Accept(
            property.Parameters.ReadEachNested<TNested>(property.UseJsonName(field)),
            items => property.ConvertEach(
                items, property.Nested(propertyBuilder), invalidType),
            invalidType) is IEnumerable<TProperty> mapped ? mapped : null);
    
    #endregion
}