using CleanDomainValidation.Domain;

namespace CleanDomainValidation.Application.Enums;

/// <summary>
/// The property is an enum that can be null
/// </summary>
public sealed class OptionalEnumProperty<TParameters, TProperty> : MappableProperty<TParameters>
	where TParameters : notnull
	where TProperty : struct
{
	internal OptionalEnumProperty(TParameters parameters, NameStack nameStack) : base(parameters, nameStack) { }
	
	internal TProperty? Accept<TValue>(Field<TValue> field, Func<TValue, Validated<TProperty>> convert, Violation? invalidType = null)
		where TValue : notnull => 
		Resolve(field, convert, invalidType) switch 
		{
			TProperty value => value,
			Missing or Failed => null
		};
}
