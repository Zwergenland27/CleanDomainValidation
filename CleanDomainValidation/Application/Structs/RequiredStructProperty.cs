using CleanDomainValidation.Domain;

namespace CleanDomainValidation.Application.Structs;

/// <summary>
/// The property is a struct that cannot be null
/// </summary>
public sealed class RequiredStructProperty<TParameters, TProperty> : DefiniteProperty<TParameters, TProperty>
	where TParameters : notnull
	where TProperty : struct
{
	internal Violation MissingError { get; }

	internal RequiredStructProperty(TParameters parameters, Violation missingError, NameStack nameStack)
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
