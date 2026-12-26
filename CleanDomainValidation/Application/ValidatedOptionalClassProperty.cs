using CleanDomainValidation.Domain;

namespace CleanDomainValidation.Application;

/// <summary>
/// Wrapper for ValidationResult of an optional class property of type <typeparamref name="TRequest"/>
/// </summary>
/// <remarks>
/// The wrapper is used to ensure that the user cannot return a manually created <see cref="Validated{TResult}"/> and bypassing the validation logic
/// </remarks>
public sealed class ValidatedOptionalClassProperty<TRequest>
	where TRequest : notnull
{
	private readonly Validated<TRequest> _result;

	internal ValidatedOptionalClassProperty(Validated<TRequest> result)
	{
		_result = result;
	}

	/// <summary>
	/// Gets the result of the validation
	/// </summary>
	public Validated<TRequest> Build()
	{
		return _result;
	}
}
