using CleanDomainValidation.Domain;

namespace CleanDomainValidation.Application;

/// <summary>
/// Builder for creating an optional validated class of type <typeparamref name="TResult"/> mapped from parameters of type <typeparamref name="TParameters"/>
/// </summary>
public sealed class OptionalClassPropertyBuilder<TParameters, TResult> : PropertyBuilder<TParameters, TResult>
	where TParameters : notnull
	where TResult : class
{
	internal OptionalClassPropertyBuilder(TParameters parameters, NameStack nameStack) : base(parameters, nameStack) { }

    /// <summary>
    /// Create an instance of <typeparamref name="TResult"/> using the provided creation method
    /// </summary>
    /// <remarks>
    /// The creation method can be anything that returns an instance of <typeparamref name="TResult"/>
    /// </remarks>
    public ValidatedOptionalClassProperty<TResult> Build(Func<TResult> creationMethod)
    {
	    var invalid = CollectViolations();
	    
	    if (invalid.HasViolations) return new ValidatedOptionalClassProperty<TResult>(invalid);

	    return new ValidatedOptionalClassProperty<TResult>(creationMethod.Invoke());
	}

    /// <summary>
    /// Create an instance of <typeparamref name="TResult"/> using the provided factory method which can fail
    /// </summary>
    public ValidatedOptionalClassProperty<TResult> Build(Func<Validated<TResult>> factoryMethod)
	{
		var invalid = CollectViolations();
		
		if (invalid.HasViolations) return new ValidatedOptionalClassProperty<TResult>(invalid);
		
		return new ValidatedOptionalClassProperty<TResult>(factoryMethod.Invoke());
	}
}
