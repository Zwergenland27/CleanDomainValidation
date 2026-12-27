namespace CleanDomainValidation.Application;

/// <summary>
/// Builder for validating <typeparamref name="TParameters"/> and mapping it to a request of type <typeparamref name="TRequest"/>
/// </summary>
public interface IValidator<TParameters, TRequest>
	where TParameters: notnull
	where TRequest : notnull

{
	/// <summary>
	/// Configures the required properties
	/// </summary>
	ValidatedRequiredProperty<TRequest> Configure(RequiredPropertyBuilder<TParameters, TRequest> builder);
}
