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
    public static MappedValue<TProperty> Map<TParameters, TProperty>(
        this RequiredProperty<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TProperty>> field,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : notnull =>
        property.Accept(property.Parameters.Read<TProperty>(field, property.NameStack), value => value, invalidType);

    /// <summary>
    /// Map a field that already has the type of the property
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static MappedValue<TProperty> Map<TParameters, TProperty>(
        this PropertyWithDefault<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TProperty?>> field,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : class =>
        property.Accept(property.Parameters.Read<TProperty>(field, property.NameStack), value => value, invalidType);

    /// <summary>
    /// Map a field that already has the type of the property
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static MappedValue<TProperty> Map<TParameters, TProperty>(
        this PropertyWithDefault<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TProperty?>> field,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : struct =>
        property.Accept(property.Parameters.Read<TProperty>(field, property.NameStack), value => value, invalidType);

    /// <summary>
    /// Map a field that already has the type of the property
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static MappedValue<TProperty?> Map<TParameters, TProperty>(
        this OptionalProperty<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TProperty?>> field,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : class =>
        property.CreateValue(property.Accept(property.Parameters.Read<TProperty>(field, property.NameStack), value => value, invalidType) is TProperty mapped ? mapped : null);

    #endregion

    #region Constructor

    /// <summary>
    /// Create the property from a field with its constructor
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="constructor">Creates the property from the value</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static MappedValue<TProperty> Map<TParameters, TProperty, TValue>(
        this RequiredProperty<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TValue>> field,
        Func<TValue, TProperty> constructor,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : notnull
        where TValue : notnull =>
        property.Accept(property.Parameters.Read<TValue>(field, property.NameStack), value => constructor(value), invalidType);

    /// <summary>
    /// Create the property from a field with its constructor
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="constructor">Creates the property from the value</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static MappedValue<TProperty> Map<TParameters, TProperty, TValue>(
        this PropertyWithDefault<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TValue?>> field,
        Func<TValue, TProperty> constructor,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : notnull
        where TValue : class =>
        property.Accept(property.Parameters.Read<TValue>(field, property.NameStack), value => constructor(value), invalidType);

    /// <summary>
    /// Create the property from a field with its constructor
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="constructor">Creates the property from the value</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static MappedValue<TProperty> Map<TParameters, TProperty, TValue>(
        this PropertyWithDefault<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TValue?>> field,
        Func<TValue, TProperty> constructor,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : notnull
        where TValue : struct =>
        property.Accept(property.Parameters.Read<TValue>(field, property.NameStack), value => constructor(value), invalidType);

    /// <summary>
    /// Create the property from a field with its constructor
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="constructor">Creates the property from the value</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static MappedValue<TProperty?> Map<TParameters, TProperty, TValue>(
        this OptionalProperty<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TValue?>> field,
        Func<TValue, TProperty> constructor,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : class
        where TValue : class =>
        property.CreateValue(property.Accept(property.Parameters.Read<TValue>(field, property.NameStack), value => constructor(value), invalidType) is TProperty mapped ? mapped : null);

    /// <summary>
    /// Create the property from a field with its constructor
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="constructor">Creates the property from the value</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static MappedValue<TProperty?> Map<TParameters, TProperty, TValue>(
        this OptionalProperty<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TValue?>> field,
        Func<TValue, TProperty> constructor,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : class
        where TValue : struct =>
        property.CreateValue(property.Accept(property.Parameters.Read<TValue>(field, property.NameStack), value => constructor(value), invalidType) is TProperty mapped ? mapped : null);

    #endregion

    #region Factory

    /// <summary>
    /// Create the property from a field with a factory method that can fail
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="factoryMethod">Creates the property from the value and can fail</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static MappedValue<TProperty> Map<TParameters, TProperty, TValue>(
        this RequiredProperty<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TValue>> field,
        Func<TValue, Validated<TProperty>> factoryMethod,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : notnull
        where TValue : notnull =>
        property.Accept(property.Parameters.Read<TValue>(field, property.NameStack), value => property.NameStack.Locate(factoryMethod(value)), invalidType);

    /// <summary>
    /// Create the property from a field with a factory method that can fail
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="factoryMethod">Creates the property from the value and can fail</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static MappedValue<TProperty> Map<TParameters, TProperty, TValue>(
        this PropertyWithDefault<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TValue?>> field,
        Func<TValue, Validated<TProperty>> factoryMethod,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : notnull
        where TValue : class =>
        property.Accept(property.Parameters.Read<TValue>(field, property.NameStack), value => property.NameStack.Locate(factoryMethod(value)), invalidType);

    /// <summary>
    /// Create the property from a field with a factory method that can fail
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="factoryMethod">Creates the property from the value and can fail</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static MappedValue<TProperty> Map<TParameters, TProperty, TValue>(
        this PropertyWithDefault<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TValue?>> field,
        Func<TValue, Validated<TProperty>> factoryMethod,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : notnull
        where TValue : struct =>
        property.Accept(property.Parameters.Read<TValue>(field, property.NameStack), value => property.NameStack.Locate(factoryMethod(value)), invalidType);

    /// <summary>
    /// Create the property from a field with a factory method that can fail
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="factoryMethod">Creates the property from the value and can fail</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static MappedValue<TProperty?> Map<TParameters, TProperty, TValue>(
        this OptionalProperty<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TValue?>> field,
        Func<TValue, Validated<TProperty>> factoryMethod,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : class
        where TValue : class =>
        property.CreateValue(property.Accept(property.Parameters.Read<TValue>(field, property.NameStack), value => property.NameStack.Locate(factoryMethod(value)), invalidType) is TProperty mapped ? mapped : null);

    /// <summary>
    /// Create the property from a field with a factory method that can fail
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="factoryMethod">Creates the property from the value and can fail</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static MappedValue<TProperty?> Map<TParameters, TProperty, TValue>(
        this OptionalProperty<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TValue?>> field,
        Func<TValue, Validated<TProperty>> factoryMethod,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : class
        where TValue : struct =>
        property.CreateValue(property.Accept(property.Parameters.Read<TValue>(field, property.NameStack), value => property.NameStack.Locate(factoryMethod(value)), invalidType) is TProperty mapped ? mapped : null);

    #endregion
    
    #region Complex
    
    /// <summary>
    /// Map a nested object with a nested builder
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="propertyBuilder">Maps the fields of the nested object</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static MappedValue<TProperty> MapComplex<TParameters, TProperty, TNested>(
        this RequiredProperty<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TNested>> field,
        Func<RequiredPropertyBuilder<Request<TNested>, TProperty>, ValidatedRequiredProperty<TProperty>> propertyBuilder,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : notnull
        where TNested : notnull =>
        property.Accept(
            property.Parameters.ReadNested<TNested>(field, property.NameStack),
            nested => propertyBuilder(
                new RequiredPropertyBuilder<Request<TNested>, TProperty>(nested, property.NameStack)).Build(),
            invalidType);
    
    /// <summary>
    /// Map a nested object with a nested builder
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="propertyBuilder">Maps the fields of the nested object</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static MappedValue<TProperty> MapComplex<TParameters, TProperty, TNested>(
        this PropertyWithDefault<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TNested?>> field,
        Func<RequiredPropertyBuilder<Request<TNested>, TProperty>, ValidatedRequiredProperty<TProperty>> propertyBuilder,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : notnull
        where TNested : class =>
        property.Accept(
            property.Parameters.ReadNested<TNested>(field, property.NameStack),
            nested => propertyBuilder(
                new RequiredPropertyBuilder<Request<TNested>, TProperty>(nested, property.NameStack)).Build(),
            invalidType);
    
    /// <summary>
    /// Map a nested object with a nested builder
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="propertyBuilder">Maps the fields of the nested object</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static MappedValue<TProperty> MapComplex<TParameters, TProperty, TNested>(
        this PropertyWithDefault<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TNested?>> field,
        Func<RequiredPropertyBuilder<Request<TNested>, TProperty>, ValidatedRequiredProperty<TProperty>> propertyBuilder,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : notnull
        where TNested : struct =>
        property.Accept(
            property.Parameters.ReadNested<TNested>(field, property.NameStack),
            nested => propertyBuilder(
                new RequiredPropertyBuilder<Request<TNested>, TProperty>(nested, property.NameStack)).Build(),
            invalidType);

    /// <summary>
    /// Map a nested object with a nested builder
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="propertyBuilder">Maps the fields of the nested object</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static MappedValue<TProperty?> MapComplex<TParameters, TProperty, TNested>(
        this OptionalProperty<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TNested?>> field,
        Func<RequiredPropertyBuilder<Request<TNested>, TProperty>, ValidatedRequiredProperty<TProperty>>
            propertyBuilder,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : class
        where TNested : class =>
        property.CreateValue(property.Accept(
            property.Parameters.ReadNested<TNested>(field, property.NameStack),
            nested => propertyBuilder(
                new RequiredPropertyBuilder<Request<TNested>, TProperty>(nested, property.NameStack)).Build(),
            invalidType) is TProperty mapped ? mapped : null);
    
    /// <summary>
    /// Map a nested object with a nested builder
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="propertyBuilder">Maps the fields of the nested object</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static MappedValue<TProperty?> MapComplex<TParameters, TProperty, TNested>(
        this OptionalProperty<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TNested?>> field,
        Func<RequiredPropertyBuilder<Request<TNested>, TProperty>, ValidatedRequiredProperty<TProperty>> propertyBuilder,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : class
        where TNested : struct =>
        property.CreateValue(property.Accept(
            property.Parameters.ReadNested<TNested>(field, property.NameStack),
            nested => propertyBuilder(
                new RequiredPropertyBuilder<Request<TNested>, TProperty>(nested, property.NameStack)).Build(),
            invalidType) is TProperty mapped ? mapped : null);
    
    #endregion

}

/// <summary>
/// Optional value types, separated because c# can not overload methods by constraints
/// </summary>
public static class OptionalRequestMapExtensions
{
    #region Direct
    
    /// <summary>
    /// Map a field that already has the type of the property
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static MappedValue<TProperty?> Map<TParameters, TProperty>(
        this OptionalProperty<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TProperty?>> field,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : struct =>
        property.CreateValue<TProperty?>(property.Accept(property.Parameters.Read<TProperty>(field, property.NameStack), value => value, invalidType) is TProperty mapped ? mapped : null);
    
    #endregion
    
    #region Constructor
    
    /// <summary>
    /// Create the property from a field with its constructor
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="constructor">Creates the property from the value</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static MappedValue<TProperty?> Map<TParameters, TProperty, TValue>(
        this OptionalProperty<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TValue?>> field,
        Func<TValue, TProperty> constructor,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : struct
        where TValue : class =>
        property.CreateValue<TProperty?>(property.Accept(property.Parameters.Read<TValue>(field, property.NameStack), value => constructor(value), invalidType) is TProperty mapped ? mapped : null);
    
    /// <summary>
    /// Create the property from a field with its constructor
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="constructor">Creates the property from the value</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static MappedValue<TProperty?> Map<TParameters, TProperty, TValue>(
        this OptionalProperty<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TValue?>> field,
        Func<TValue, TProperty> constructor,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : struct
        where TValue : struct =>
        property.CreateValue<TProperty?>(property.Accept(property.Parameters.Read<TValue>(field, property.NameStack), value => constructor(value), invalidType) is TProperty mapped ? mapped : null);
    
    #endregion
    
    #region Factory
    
    /// <summary>
    /// Create the property from a field with a factory method that can fail
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="factoryMethod">Creates the property from the value and can fail</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static MappedValue<TProperty?> Map<TParameters, TProperty, TValue>(
        this OptionalProperty<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TValue?>> field,
        Func<TValue, Validated<TProperty>> factoryMethod,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : struct
        where TValue : class =>
        property.CreateValue<TProperty?>(property.Accept(property.Parameters.Read<TValue>(field, property.NameStack), value => property.NameStack.Locate(factoryMethod(value)), invalidType) is TProperty mapped ? mapped : null);
    
    /// <summary>
    /// Create the property from a field with a factory method that can fail
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="factoryMethod">Creates the property from the value and can fail</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static MappedValue<TProperty?> Map<TParameters, TProperty, TValue>(
        this OptionalProperty<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TValue?>> field,
        Func<TValue, Validated<TProperty>> factoryMethod,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : struct
        where TValue : struct =>
        property.CreateValue<TProperty?>(property.Accept(property.Parameters.Read<TValue>(field, property.NameStack), value => property.NameStack.Locate(factoryMethod(value)), invalidType) is TProperty mapped ? mapped : null);
    
    #endregion
    
    #region Complex
    
     /// <summary>
    /// Map a nested object with a nested builder
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="propertyBuilder">Maps the fields of the nested object</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static MappedValue<TProperty?> MapComplex<TParameters, TProperty, TNested>(
        this OptionalProperty<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TNested?>> field,
        Func<RequiredPropertyBuilder<Request<TNested>, TProperty>, ValidatedRequiredProperty<TProperty>> propertyBuilder,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : struct
        where TNested : class =>
        property.CreateValue<TProperty?>(property.Accept(
            property.Parameters.ReadNested<TNested>(field, property.NameStack),
            nested => propertyBuilder(new RequiredPropertyBuilder<Request<TNested>, TProperty>(nested, property.NameStack)).Build(),
            invalidType) is TProperty mapped ? mapped : null);
    
    /// <summary>
    /// Map a nested object with a nested builder
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="propertyBuilder">Maps the fields of the nested object</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static MappedValue<TProperty?> MapComplex<TParameters, TProperty, TNested>(
        this OptionalProperty<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TNested?>> field,
        Func<RequiredPropertyBuilder<Request<TNested>, TProperty>, ValidatedRequiredProperty<TProperty>> propertyBuilder,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : struct
        where TNested : struct =>
        property.CreateValue<TProperty?>(property.Accept(
            property.Parameters.ReadNested<TNested>(field, property.NameStack),
            nested => propertyBuilder(new RequiredPropertyBuilder<Request<TNested>, TProperty>(nested, property.NameStack)).Build(),
            invalidType) is TProperty mapped ? mapped : null);
    
    #endregion
}