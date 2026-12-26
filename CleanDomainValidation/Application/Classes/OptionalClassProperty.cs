using CleanDomainValidation.Domain;

namespace CleanDomainValidation.Application.Classes;

/// <summary>
/// The property is a class that can be null
/// </summary>
public sealed class OptionalClassProperty<TParameters, TProperty> : MappableProperty<TParameters>
	where TParameters : notnull
	where TProperty : class
{
	
	internal OptionalClassProperty(TParameters parameters, NameStack nameStack): base(parameters, nameStack) { }

	internal TProperty? Accept<TValue>(Field<TValue> field, Func<TValue, Validated<TProperty>> convert, Violation? invalidType = null)
		where TValue : notnull =>
		Resolve(field, convert, invalidType) switch 
		{
			TProperty value => value,
			Missing or Failed => null
		};
}
