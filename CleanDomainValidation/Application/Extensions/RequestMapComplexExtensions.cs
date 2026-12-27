using System.Linq.Expressions;
using CleanDomainValidation.Domain;

namespace CleanDomainValidation.Application.Extensions;

/// <summary>
/// Map nested objects of a <see cref="Request{TParameters}"/>
/// </summary>
/// <remarks>
/// The nested object is passed on as <see cref="Request{TParameters}"/>, so all rules apply on every level
/// </remarks>
public static class RequestMapComplexExtensions
{
    /// <summary>
    /// Map a nested object with a nested builder
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="propertyBuilder">Maps the fields of the nested object</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static TProperty MapComplex<TParameters, TProperty, TNested>(
        this DefiniteProperty<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TNested?>> field,
        Func<RequiredPropertyBuilder<Request<TNested>, TProperty>, ValidatedRequiredProperty<TProperty>>
            propertyBuilder,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : notnull
        where TNested : class =>
        property.Accept(
            property.Parameters.ReadNested<TNested>(field),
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
    public static TProperty? MapComplex<TParameters, TProperty, TNested>(
        this OptionalProperty<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TNested?>> field,
        Func<RequiredPropertyBuilder<Request<TNested>, TProperty>, ValidatedRequiredProperty<TProperty>>
            propertyBuilder,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : class
        where TNested : class =>
        property.Accept(
            property.Parameters.ReadNested<TNested>(field),
            nested => propertyBuilder(
                new RequiredPropertyBuilder<Request<TNested>, TProperty>(nested, property.NameStack)).Build(),
            invalidType) is TProperty mapped ? mapped : null;
}

/// <summary>
/// Optional value types, separated because c# can not overload methods by constraints
/// </summary>
public static class OptionalRequestMapComplexExtensions
{
    /// <summary>
    /// Map a nested object with a nested builder
    /// </summary>
    /// <param name="property">Property to map</param>
    /// <param name="field">Field of the request, must be selected directly</param>
    /// <param name="propertyBuilder">Maps the fields of the nested object</param>
    /// <param name="invalidType">Custom violation if the field has the wrong type</param>
    public static TProperty? MapComplex<TParameters, TProperty, TNested>(
        this OptionalProperty<Request<TParameters>, TProperty> property,
        Expression<Func<TParameters, TNested?>> field,
        Func<RequiredPropertyBuilder<Request<TNested>, TProperty>, ValidatedRequiredProperty<TProperty>> propertyBuilder,
        Violation? invalidType = null)
        where TParameters : notnull
        where TProperty : struct
        where TNested : class =>
        property.Accept(
            property.Parameters.ReadNested<TNested>(field),
            nested => propertyBuilder(new RequiredPropertyBuilder<Request<TNested>, TProperty>(nested, property.NameStack)).Build(),
            invalidType) is TProperty mapped ? mapped : null;
}