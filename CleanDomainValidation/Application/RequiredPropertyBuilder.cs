using CleanDomainValidation.Domain;

namespace CleanDomainValidation.Application;

/// <summary>
/// Builder for creating an required validated object of type <typeparamref name="TResult"/> mapped from parameters of type <typeparamref name="TParameters"/>
/// </summary>
public sealed class RequiredPropertyBuilder<TParameters, TResult> : PropertyBuilder<TParameters, TResult>
	where TParameters : notnull
	where TResult : notnull
{
	internal RequiredPropertyBuilder(TParameters parameters, NameStack nameStack) : base(parameters, nameStack) { }

	/// <summary>
	/// Create an instance of <typeparamref name="TResult"/> using the provided creation method
	/// </summary>
	/// <remarks>
	/// The creation method can be anything that returns an instance of <typeparamref name="TResult"/>
	/// </remarks>
	/// <param name="creationMethod">Is only called if all properties are valid and gets access to their values</param>
	public ValidatedRequiredProperty<TResult> Build(Func<ValidatedValues, TResult> creationMethod)
	{
		var invalid = CollectViolations();
		
		if (invalid.HasViolations) return new ValidatedRequiredProperty<TResult>(invalid);
		
		return new ValidatedRequiredProperty<TResult>(creationMethod.Invoke(new ValidatedValues(this)));
	}

	/// <summary>
	/// Create an instance of <typeparamref name="TResult"/> using the provided factory method which can fail
	/// </summary>
	/// <param name="factoryMethod">Is only called if all properties are valid and gets access to their values</param>
	public ValidatedRequiredProperty<TResult> Build(Func<ValidatedValues, Validated<TResult>> factoryMethod)
	{
		var invalid = CollectViolations();
		
		if (invalid.HasViolations) return new ValidatedRequiredProperty<TResult>(invalid);
		
		return new ValidatedRequiredProperty<TResult>(NameStack.Locate(factoryMethod.Invoke(new ValidatedValues(this))));
	}
}
