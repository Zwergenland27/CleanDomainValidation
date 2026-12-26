using CleanDomainValidation.Domain;

namespace CleanDomainValidation.Application.Lists;

/// <summary>
/// The property is a list that cannot be null
/// </summary>
public sealed class RequiredListProperty<TParameters, TProperty> : DefiniteProperty<TParameters, IEnumerable<TProperty>>
	where TParameters : notnull
	where TProperty : notnull
{
	internal Violation MissingError { get; }

	internal RequiredListProperty(TParameters parameters, Violation missingError, NameStack nameStack)
		: base(parameters, nameStack)
	{
		MissingError = missingError;
	}
	
	private protected override IEnumerable<TProperty> OnMissing()
	{
		Invalid.Add(MissingError);
		return null!;
	}
}
