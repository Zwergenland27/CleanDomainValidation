using CleanDomainValidation.Domain;

namespace CleanDomainValidation.Application.Enums;

/// <summary>
/// The property is an enum that cannot be null
/// </summary>
public sealed class RequiredEnumProperty<TParameters, TProperty> : DefiniteProperty<TParameters, TProperty>
	where TParameters : notnull
	where TProperty : struct
{
	internal Violation MissingError { get; }

	internal RequiredEnumProperty(TParameters parameters, Violation missingError, NameStack nameStack)
		: base(parameters, nameStack)
	{
		MissingError = missingError;
	}
	
	private protected override TProperty OnMissing()
	{
		Invalid.Add(MissingError);
		return default;
	}
}