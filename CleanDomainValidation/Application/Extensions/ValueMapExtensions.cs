using CleanDomainValidation.Domain;

namespace CleanDomainValidation.Application.Extensions;

/// <summary>
/// Map values that are not part of the parameter object
/// </summary>
public static class ValueMapExtensions
{
    #region Direct
    
    /// <summary>
    /// Use a value that is already available, for example from the url
    /// </summary>
    public static TProperty MapValue<TParameters, TProperty>(
        this RequiredProperty<TParameters, TProperty> property,
        TProperty value)
        where TParameters : notnull
        where TProperty : notnull =>
        property.Accept(ToField(value), result => result);
    
    /// <summary>
    /// Use a value that is already available, for example from the url
    /// </summary>
    public static TProperty MapValue<TParameters, TProperty>(
        this PropertyWithDefault<TParameters, TProperty> property,
        TProperty? value)
        where TParameters : notnull
        where TProperty : class =>
        property.Accept(ToField(value), result => result);
    
    /// <summary>
    /// Use a value that is already available, for example from the url
    /// </summary>
    public static TProperty MapValue<TParameters, TProperty>(
        this PropertyWithDefault<TParameters, TProperty> property,
        TProperty? value)
        where TParameters : notnull
        where TProperty : struct =>
        property.Accept(ToField(value), result => result);
    
    /// <summary>
    /// Use a value that is already available, for example from the url
    /// </summary>
    public static TProperty? MapValue<TParameters, TProperty>(
        this OptionalProperty<TParameters, TProperty> property,
        TProperty? value)
        where TParameters : notnull
        where TProperty : class =>
        property.Accept(ToField(value), result => result) is TProperty mapped ? mapped : null;
    
    /// <summary>
    /// Use a value that is already available, for example from the url
    /// </summary>
    public static TProperty? MapValue<TParameters, TProperty>(
        this OptionalProperty<TParameters, TProperty> property,
        TProperty? value)
        where TParameters : notnull
        where TProperty : struct =>
        property.Accept(ToField(value), result => result) is TProperty mapped ? mapped : null;

    #endregion
    
    #region Constructor
    
    /// <summary>
    /// Create the property with its constructor from a value that is already available, for example from the url
    /// </summary>
    public static TProperty MapValue<TParameters, TProperty, TValue>(
        this RequiredProperty<TParameters, TProperty> property,
        TValue value,
        Func<TValue, TProperty> constructor)
        where TParameters : notnull
        where TProperty : notnull
        where TValue : notnull =>
        property.Accept(ToField(value), result => constructor(result));
    
    /// <summary>
    /// Create the property with its constructor from a value that is already available, for example from the url
    /// </summary>
    public static TProperty MapValue<TParameters, TProperty, TValue>(
        this PropertyWithDefault<TParameters, TProperty> property,
        TValue? value,
        Func<TValue, TProperty> constructor)
        where TParameters : notnull
        where TProperty : notnull
        where TValue : class =>
        property.Accept(ToField(value), result => constructor(result));
    
    /// <summary>
    /// Create the property with its constructor from a value that is already available, for example from the url
    /// </summary>
    public static TProperty MapValue<TParameters, TProperty, TValue>(
        this PropertyWithDefault<TParameters, TProperty> property,
        TValue? value,
        Func<TValue, TProperty> constructor)
        where TParameters : notnull
        where TProperty : notnull
        where TValue : struct =>
        property.Accept(ToField(value), result => constructor(result));
    
    /// <summary>
    /// Create the property with its constructor from a value that is already available, for example from the url
    /// </summary>
    public static TProperty? MapValue<TParameters, TProperty, TValue>(
        this OptionalProperty<TParameters, TProperty> property,
        TValue? value,
        Func<TValue, TProperty> constructor)
        where TParameters : notnull
        where TProperty : class
        where TValue : class =>
        property.Accept(ToField(value), result => constructor(result)) is TProperty mapped ? mapped : null;
    
    /// <summary>
    /// Create the property with its constructor from a value that is already available, for example from the url
    /// </summary>
    public static TProperty? MapValue<TParameters, TProperty, TValue>(
        this OptionalProperty<TParameters, TProperty> property,
        TValue? value,
        Func<TValue, TProperty> constructor)
        where TParameters : notnull
        where TProperty : class
        where TValue : struct =>
        property.Accept(ToField(value), result => constructor(result)) is TProperty mapped ? mapped : null;
    
    #endregion
    
    #region Factory
    
    /// <summary>
    /// Create the property with a factory method that can fail from a value that is already available, for example from the url
    /// </summary>
    public static TProperty MapValue<TParameters, TProperty, TValue>(
        this RequiredProperty<TParameters, TProperty> property,
        TValue value,
        Func<TValue, Validated<TProperty>> factoryMethod)
        where TParameters : notnull
        where TProperty : notnull
        where TValue : notnull =>
        property.Accept(ToField(value), factoryMethod);
    
    /// <summary>
    /// Create the property with a factory method that can fail from a value that is already available, for example from the url
    /// </summary>
    public static TProperty MapValue<TParameters, TProperty, TValue>(
        this PropertyWithDefault<TParameters, TProperty> property,
        TValue? value,
        Func<TValue, Validated<TProperty>> factoryMethod)
        where TParameters : notnull
        where TProperty : notnull
        where TValue : class =>
        property.Accept(ToField(value), factoryMethod);
    
    /// <summary>
    /// Create the property with a factory method that can fail from a value that is already available, for example from the url
    /// </summary>
    public static TProperty MapValue<TParameters, TProperty, TValue>(
        this PropertyWithDefault<TParameters, TProperty> property,
        TValue? value,
        Func<TValue, Validated<TProperty>> factoryMethod)
        where TParameters : notnull
        where TProperty : notnull
        where TValue : struct =>
        property.Accept(ToField(value), factoryMethod);

    /// <summary>
    /// Create the property with a factory method that can fail from a value that is already available, for example from the url
    /// </summary>
    public static TProperty? MapValue<TParameters, TProperty, TValue>(
        this OptionalProperty<TParameters, TProperty> property,
        TValue? value,
        Func<TValue, Validated<TProperty>> factoryMethod)
        where TParameters : notnull
        where TProperty : class
        where TValue : class =>
        property.Accept(ToField(value), factoryMethod) is TProperty mapped ? mapped : null;

    /// <summary>
    /// Create the property with a factory method that can fail from a value that is already available, for example from the url
    /// </summary>
    public static TProperty? MapValue<TParameters, TProperty, TValue>(
        this OptionalProperty<TParameters, TProperty> property,
        TValue? value,
        Func<TValue, Validated<TProperty>> factoryMethod)
        where TParameters : notnull
        where TProperty : class
        where TValue : struct =>
        property.Accept(ToField(value), factoryMethod) is TProperty mapped ? mapped : null;
    
    #endregion
    
    internal static Field<TValue> ToField<TValue>(TValue? value) where TValue : notnull =>
        value is null ? new Missing() : value;
    internal static Field<TValue> ToField<TValue>(TValue? value) where TValue : struct =>
        value is null ? new Missing() : value.Value;
}

/// <summary>
/// Optional value types, separated because c# can not overload methods by constraints
/// </summary>
public static class OptionalValueMapExtensions
{
    #region Direct
    
    /// <summary>
    /// Use a value that is already available, for example from the url
    /// </summary>
    public static TProperty? MapValue<TParameters, TProperty>(
        this OptionalProperty<TParameters, TProperty> property,
        TProperty? value)
        where TParameters : notnull
        where TProperty : struct =>
        property.Accept(ValueMapExtensions.ToField(value), result => result) is TProperty mapped ? mapped : null;
    
    #endregion
    
    #region Constructor
    
    /// <summary>
    /// Create the property with its constructor from a value that is already available, for example from the url
    /// </summary>
    public static TProperty? MapValue<TParameters, TProperty, TValue>(
        this OptionalProperty<TParameters, TProperty> property,
        TValue? value,
        Func<TValue, TProperty> constructor)
        where TParameters : notnull
        where TProperty : struct
        where TValue : class =>
        property.Accept(ValueMapExtensions.ToField(value), result => constructor(result)) is TProperty mapped ? mapped : null;
    
    /// <summary>
    /// Create the property with its constructor from a value that is already available, for example from the url
    /// </summary>
    public static TProperty? MapValue<TParameters, TProperty, TValue>(
        this OptionalProperty<TParameters, TProperty> property,
        TValue? value,
        Func<TValue, TProperty> constructor)
        where TParameters : notnull
        where TProperty : struct
        where TValue : struct =>
        property.Accept(ValueMapExtensions.ToField(value), result => constructor(result)) is TProperty mapped ? mapped : null;
    
    #endregion
    
    #region Factory
    
    /// <summary>
    /// Create the property with a factory method that can fail from a value that is already available, for example from the url
    /// </summary>
    public static TProperty? MapValue<TParameters, TProperty, TValue>(
        this OptionalProperty<TParameters, TProperty> property,
        TValue? value,
        Func<TValue, Validated<TProperty>> factoryMethod)
        where TParameters : notnull
        where TProperty : struct
        where TValue : class =>
        property.Accept(ValueMapExtensions.ToField(value), factoryMethod) is TProperty mapped ? mapped : null;
    
    /// <summary>
    /// Create the property with a factory method that can fail from a value that is already available, for example from the url
    /// </summary>
    public static TProperty? MapValue<TParameters, TProperty, TValue>(
        this OptionalProperty<TParameters, TProperty> property,
        TValue? value,
        Func<TValue, Validated<TProperty>> factoryMethod)
        where TParameters : notnull
        where TProperty : struct
        where TValue : struct =>
        property.Accept(ValueMapExtensions.ToField(value), factoryMethod) is TProperty mapped ? mapped : null;
    
    #endregion
}