using System.Linq.Expressions;
using CleanDomainValidation.Domain;

namespace CleanDomainValidation.Application.Extensions;

/// <summary>
/// Map single fields of a <see cref="Request{TParameters}"/>
/// </summary>
/// <remarks>
/// Required properties can't be mapped from nullable value types and optional properties need a nullable field.
/// The parameter object therefore always matches what is actually validated.
/// </remarks>
public static class RequestMapExtensions
{
    #region Direct

    /// <summary>
    /// Map a field that already has the type of the property
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static TProperty Map<TParameters, TProperty>(
        this DefiniteProperty<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TProperty>> field,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : notnull =>
        property.Accept(property.Parameters.Read<TProperty>(field), value => value, invalidType);

    /// <summary>
    /// Map a field that already has the type of the property
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static TProperty Map<TParameters, TProperty>(
        this PropertyWithDefault<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TProperty?>> field,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : class =>
        property.Accept(property.Parameters.Read<TProperty>(field), value => value, invalidType);

    /// <summary>
    /// Map a field that already has the type of the property
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static TProperty Map<TParameters, TProperty>(
        this PropertyWithDefault<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TProperty?>> field,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : struct =>
        property.Accept(property.Parameters.Read<TProperty>(field), value => value, invalidType);

    /// <summary>
    /// Map a field that already has the type of the property
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static TProperty? Map<TParameters, TProperty>(
        this OptionalProperty<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TProperty?>> field,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : class =>
        property.Accept(property.Parameters.Read<TProperty>(field), value => value, invalidType) is TProperty mapped ? mapped : null;

    #endregion

    #region Constructor

    /// <summary>
    /// Create the property from a field with its constructor
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="constructor">Creates the property from the value</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static TProperty Map<TParameters, TProperty, TValue>(
        this DefiniteProperty<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TValue>> field,
        Func<TValue, TProperty> constructor,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : notnull
        where TValue : notnull =>
        property.Accept(property.Parameters.Read<TValue>(field), value => constructor(value), invalidType);

    /// <summary>
    /// Create the property from a field with its constructor
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="constructor">Creates the property from the value</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static TProperty Map<TParameters, TProperty, TValue>(
        this PropertyWithDefault<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TValue?>> field,
        Func<TValue, TProperty> constructor,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : notnull
        where TValue : class =>
        property.Accept(property.Parameters.Read<TValue>(field), value => constructor(value), invalidType);

    /// <summary>
    /// Create the property from a field with its constructor
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="constructor">Creates the property from the value</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static TProperty Map<TParameters, TProperty, TValue>(
        this PropertyWithDefault<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TValue?>> field,
        Func<TValue, TProperty> constructor,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : notnull
        where TValue : struct =>
        property.Accept(property.Parameters.Read<TValue>(field), value => constructor(value), invalidType);

    /// <summary>
    /// Create the property from a field with its constructor
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="constructor">Creates the property from the value</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static TProperty? Map<TParameters, TProperty, TValue>(
        this OptionalProperty<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TValue?>> field,
        Func<TValue, TProperty> constructor,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : class
        where TValue : class =>
        property.Accept(property.Parameters.Read<TValue>(field), value => constructor(value), invalidType) is TProperty mapped ? mapped : null;

    /// <summary>
    /// Create the property from a field with its constructor
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="constructor">Creates the property from the value</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static TProperty? Map<TParameters, TProperty, TValue>(
        this OptionalProperty<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TValue?>> field,
        Func<TValue, TProperty> constructor,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : class
        where TValue : struct =>
        property.Accept(property.Parameters.Read<TValue>(field), value => constructor(value), invalidType) is TProperty mapped ? mapped : null;

    #endregion

    #region Factory

    /// <summary>
    /// Create the property from a field with a factory method that can fail
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="factoryMethod">Creates the property from the value and can fail</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static TProperty Map<TParameters, TProperty, TValue>(
        this DefiniteProperty<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TValue>> field,
        Func<TValue, Validated<TProperty>> factoryMethod,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : notnull
        where TValue : notnull =>
        property.Accept(property.Parameters.Read<TValue>(field), factoryMethod, invalidType);

    /// <summary>
    /// Create the property from a field with a factory method that can fail
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="factoryMethod">Creates the property from the value and can fail</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static TProperty Map<TParameters, TProperty, TValue>(
        this PropertyWithDefault<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TValue?>> field,
        Func<TValue, Validated<TProperty>> factoryMethod,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : notnull
        where TValue : class =>
        property.Accept(property.Parameters.Read<TValue>(field), factoryMethod, invalidType);

    /// <summary>
    /// Create the property from a field with a factory method that can fail
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="factoryMethod">Creates the property from the value and can fail</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static TProperty Map<TParameters, TProperty, TValue>(
        this PropertyWithDefault<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TValue?>> field,
        Func<TValue, Validated<TProperty>> factoryMethod,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : notnull
        where TValue : struct =>
        property.Accept(property.Parameters.Read<TValue>(field), factoryMethod, invalidType);

    /// <summary>
    /// Create the property from a field with a factory method that can fail
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="factoryMethod">Creates the property from the value and can fail</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static TProperty? Map<TParameters, TProperty, TValue>(
        this OptionalProperty<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TValue?>> field,
        Func<TValue, Validated<TProperty>> factoryMethod,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : class
        where TValue : class =>
        property.Accept(property.Parameters.Read<TValue>(field), factoryMethod, invalidType) is TProperty mapped ? mapped : null;

    /// <summary>
    /// Create the property from a field with a factory method that can fail
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="factoryMethod">Creates the property from the value and can fail</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static TProperty? Map<TParameters, TProperty, TValue>(
        this OptionalProperty<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TValue?>> field,
        Func<TValue, Validated<TProperty>> factoryMethod,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : class
        where TValue : struct =>
        property.Accept(property.Parameters.Read<TValue>(field), factoryMethod, invalidType) is TProperty mapped ? mapped : null;

    #endregion

}

/// <summary>
/// Optional value types, separated because c# can not overload methods by constraints
/// </summary>
public static class OptionalRequestMapExtensions
{

    /// <summary>
    /// Create the property from a field with a factory method that can fail
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="factoryMethod">Creates the property from the value and can fail</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static TProperty? Map<TParameters, TProperty, TValue>(
        this OptionalProperty<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TValue?>> field,
        Func<TValue, Validated<TProperty>> factoryMethod,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : struct
        where TValue : class =>
        property.Accept(property.Parameters.Read<TValue>(field), factoryMethod, invalidType) is TProperty mapped ? mapped : null;
    
    /// <summary>
    /// Create the property from a field with a factory method that can fail
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="factoryMethod">Creates the property from the value and can fail</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static TProperty? Map<TParameters, TProperty, TValue>(
        this OptionalProperty<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TValue?>> field,
        Func<TValue, Validated<TProperty>> factoryMethod,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : struct
        where TValue : struct =>
        property.Accept(property.Parameters.Read<TValue>(field), factoryMethod, invalidType) is TProperty mapped ? mapped : null;
}