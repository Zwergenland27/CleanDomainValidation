using CleanDomainValidation.Domain;

namespace CleanDomainValidation.Application.Extensions;

/// <summary>
/// Map values that are not part of the parameter object
/// </summary>
public static class ValueMapExtensions
{
    #region Direct
    
    /// <summary>
    /// Use the value directly
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="value">Value of the request</param>
    public static MappedValue<TProperty> MapValue<TParameters, TProperty>(
        this RequiredProperty<TParameters, TProperty> property,
        RequestValue<TProperty> value)
        where TParameters : notnull
        where TProperty : notnull =>
        property.Accept(value.Read(), result => result);
    
    /// <summary>
    /// Use the value directly
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="value">Value of the request</param>
    public static MappedValue<TProperty> MapValue<TParameters, TProperty>(
        this PropertyWithDefault<TParameters, TProperty> property,
        RequestValue<TProperty>? value)
        where TParameters : notnull
        where TProperty : notnull =>
        property.Accept(value.GetValueOrDefault().Read(), result => result);
    
    /// <summary>
    /// Use the value directly
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="value">Value of the request</param>
    public static MappedValue<TProperty?> MapValue<TParameters, TProperty>(
        this OptionalProperty<TParameters, TProperty> property,
        RequestValue<TProperty>? value)
        where TParameters : notnull
        where TProperty : class =>
        property.CreateValue(property.Accept(value.GetValueOrDefault().Read(), result => result) is TProperty mapped ? mapped : null);

    #endregion
    
    #region Constructor
    
    /// <summary>
    /// Create the property from the value with its constructor
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="value">Value of the request</param>
    /// <param name="constructor">Creates the property from the value</param>
    public static MappedValue<TProperty> MapValue<TParameters, TProperty, TValue>(
        this RequiredProperty<TParameters, TProperty> property,
        RequestValue<TValue> value,
        Func<TValue, TProperty> constructor)
        where TParameters : notnull
        where TProperty : notnull
        where TValue : notnull =>
        property.Accept(value.Read(), result => constructor(result));
    
    /// <summary>
    /// Create the property from the value with its constructor
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="value">Value of the request</param>
    /// <param name="constructor">Creates the property from the value</param>
    public static MappedValue<TProperty> MapValue<TParameters, TProperty, TValue>(
        this PropertyWithDefault<TParameters, TProperty> property,
        RequestValue<TValue>? value,
        Func<TValue, TProperty> constructor)
        where TParameters : notnull
        where TProperty : notnull
        where TValue : notnull =>
        property.Accept(value.GetValueOrDefault().Read(), result => constructor(result));
    
    /// <summary>
    /// Create the property from the value with its constructor
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="value">Value of the request</param>
    /// <param name="constructor">Creates the property from the value</param>
    public static MappedValue<TProperty?> MapValue<TParameters, TProperty, TValue>(
        this OptionalProperty<TParameters, TProperty> property,
        RequestValue<TValue>? value,
        Func<TValue, TProperty> constructor)
        where TParameters : notnull
        where TProperty : class
        where TValue : notnull =>
        property.CreateValue(property.Accept(value.GetValueOrDefault().Read(), result => constructor(result)) is TProperty mapped ? mapped : null);
    
    #endregion
    
    #region Factory
    
    /// <summary>
    /// Create the property from the value with a factory method that can fail
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="value">Value of the request</param>
    /// <param name="factoryMethod">Creates the property from the value or returns the reasons why it is invalid</param>
    public static MappedValue<TProperty> MapValue<TParameters, TProperty, TValue>(
        this RequiredProperty<TParameters, TProperty> property,
        RequestValue<TValue> value,
        Func<TValue, Validated<TProperty>> factoryMethod)
        where TParameters : notnull
        where TProperty : notnull
        where TValue : notnull =>
        property.Accept(value.Read(), result => property.NameStack.Locate(factoryMethod(result)));
    
    /// <summary>
    /// Create the property from the value with a factory method that can fail
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="value">Value of the request</param>
    /// <param name="factoryMethod">Creates the property from the value or returns the reasons why it is invalid</param>
    public static MappedValue<TProperty> MapValue<TParameters, TProperty, TValue>(
        this PropertyWithDefault<TParameters, TProperty> property,
        RequestValue<TValue>? value,
        Func<TValue, Validated<TProperty>> factoryMethod)
        where TParameters : notnull
        where TProperty : notnull
        where TValue : notnull =>
        property.Accept(value.GetValueOrDefault().Read(), result => property.NameStack.Locate(factoryMethod(result)));

    /// <summary>
    /// Create the property from the value with a factory method that can fail
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="value">Value of the request</param>
    /// <param name="factoryMethod">Creates the property from the value or returns the reasons why it is invalid</param>
    public static MappedValue<TProperty?> MapValue<TParameters, TProperty, TValue>(
        this OptionalProperty<TParameters, TProperty> property,
        RequestValue<TValue>? value,
        Func<TValue, Validated<TProperty>> factoryMethod)
        where TParameters : notnull
        where TProperty : class
        where TValue : notnull =>
        property.CreateValue(property.Accept(value.GetValueOrDefault().Read(), result => property.NameStack.Locate(factoryMethod(result))) is TProperty mapped ? mapped : null);
    
    #endregion
}

/// <summary>
/// Optional value types, separated because c# can not overload methods by constraints
/// </summary>
public static class OptionalValueMapExtensions
{
    #region Direct
    
    /// <summary>
    /// Use the value directly
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="value">Value of the request</param>
    public static MappedValue<TProperty?> MapValue<TParameters, TProperty>(
        this OptionalProperty<TParameters, TProperty> property,
        RequestValue<TProperty>? value)
        where TParameters : notnull
        where TProperty : struct =>
        property.CreateValue<TProperty?>(property.Accept(value.GetValueOrDefault().Read(), result => result) is TProperty mapped ? mapped : null);
    
    #endregion
    
    #region Constructor
    
    /// <summary>
    /// Create the property from the value with its constructor
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="value">Value of the request</param>
    /// <param name="constructor">Creates the property from the value</param>
    public static MappedValue<TProperty?> MapValue<TParameters, TProperty, TValue>(
        this OptionalProperty<TParameters, TProperty> property,
        RequestValue<TValue>? value,
        Func<TValue, TProperty> constructor)
        where TParameters : notnull
        where TProperty : struct
        where TValue : notnull =>
        property.CreateValue<TProperty?>(property.Accept(value.GetValueOrDefault().Read(), result => constructor(result)) is TProperty mapped ? mapped : null);
    
    #endregion
    
    #region Factory
    
    /// <summary>
    /// Create the property from the value with a factory method that can fail
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="value">Value of the request</param>
    /// <param name="factoryMethod">Creates the property from the value or returns the reasons why it is invalid</param>
    public static MappedValue<TProperty?> MapValue<TParameters, TProperty, TValue>(
        this OptionalProperty<TParameters, TProperty> property,
        RequestValue<TValue>? value,
        Func<TValue, Validated<TProperty>> factoryMethod)
        where TParameters : notnull
        where TProperty : struct
        where TValue : notnull =>
        property.CreateValue<TProperty?>(property.Accept(value.GetValueOrDefault().Read(), result => property.NameStack.Locate(factoryMethod(result))) is TProperty mapped ? mapped : null);
    
    #endregion
}