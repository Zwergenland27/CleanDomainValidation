using CleanDomainValidation.Domain;

namespace CleanDomainValidation.Application.Lists;

/// <summary>
/// The property is a list that can be null
/// </summary>
public sealed class OptionalListProperty<TParameters, TProperty> : MappableProperty<TParameters>
	where TParameters : notnull
	where TProperty : notnull
{
	internal OptionalListProperty(TParameters parameters, NameStack nameStack) : base(parameters, nameStack) { }
	
	internal IEnumerable<TProperty>? Accept<TValue>(
		Field<TValue> field, Func<TValue, Validated<IEnumerable<TProperty>>> convert, Violation? invalidType = null)
		where TValue : notnull =>
		Resolve(field, convert, invalidType) switch
		{
			IEnumerable<TProperty> value => value,
			Missing or Failed => null
		};
}
