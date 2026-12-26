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
	public ValidatedRequiredProperty<TResult> Build(Func<TResult> creationMethod)
	{
		var invalid = CollectViolations();
		
		if (invalid.HasViolations) return new ValidatedRequiredProperty<TResult>(invalid);
		
		return new ValidatedRequiredProperty<TResult>(creationMethod.Invoke());
	}

	/// <summary>
	/// Create an instance of <typeparamref name="TResult"/> using the provided factory method which can fail
	/// </summary>
	public ValidatedRequiredProperty<TResult> Build(Func<Validated<TResult>> factoryMethod)
	{
		var invalid = CollectViolations();
		
		if (invalid.HasViolations) return new ValidatedRequiredProperty<TResult>(invalid);
		
		return new ValidatedRequiredProperty<TResult>(factoryMethod.Invoke());
	}
}
