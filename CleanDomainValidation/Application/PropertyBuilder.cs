using System.Linq.Expressions;
using CleanDomainValidation.Domain;

namespace CleanDomainValidation.Application;

/// <summary>
/// Builder for creating <typeparamref name="TResult"/> mapped from parameters of type <typeparamref name="TParameters"/>
/// </summary>
public abstract class PropertyBuilder<TParameters, TResult>
	where TParameters : notnull
	where TResult : notnull
{
	private readonly TParameters _parameters;
	private readonly List<ValidatableProperty> _properties = [];
	private protected NameStack NameStack { get; }
	private readonly int _depth;

    /// <summary>
    /// List of properties that have been added to the builder and will be validated
    /// </summary>
    protected IReadOnlyList<ValidatableProperty> Properties => _properties.AsReadOnly();

	internal PropertyBuilder(TParameters parameters, NameStack nameStack)
	{
		_parameters = parameters;
		NameStack = nameStack;
		_depth = nameStack.Depth;
	}

	/// <summary>
	/// Configure a property of the request
	/// </summary>
	/// <param name="property">Property of the request</param>
	/// <param name="name">Custom name that's used in generated codes and messages</param>
	public Property<TParameters, TProperty> Property<TProperty>(
		Expression<Func<TResult, TProperty?>> property,
		string? name = null)
		where TProperty : notnull => Add<TProperty>(name ?? GetPropertyName(property));

	/// <summary>
	/// Configure a nullable value type of the request
	/// </summary>
	/// <param name="property">Property of the request</param>
	/// <param name="name">Custom name that is used in generated codes and messages</param>
	public Property<TParameters, TProperty> Property<TProperty>(
		Expression<Func<TResult, TProperty?>> property,
		string? name = null)
		where TProperty : struct => Add<TProperty>(name ?? GetPropertyName(property));

	/// <summary>
	/// Configure a value that is not a property of the request
	/// </summary>
	/// <param name="name">Name that is used in generated codes and messages</param>
	public Property<TParameters, TProperty> Property<TProperty>(string name)
		where TProperty : notnull => Add<TProperty>(name);
    
	/// <summary>
	/// Configure a list of the request
	/// </summary>
	/// <param name="property">Property of the request</param>
	/// <param name="name">Custom name that is used in generated codes and messages</param>
	public Property<TParameters, IEnumerable<TProperty>> ListProperty<TProperty>(
		Expression<Func<TResult, IEnumerable<TProperty>?>> property,
		string? name = null)
		where TProperty : notnull =>
		Add<IEnumerable<TProperty>>(name ?? GetPropertyName(property));
    
	/// <summary>
	/// Configure a list that is not a property of the request
	/// </summary>
	/// <param name="name">Name that is used in generated codes and messages</param>
	public Property<TParameters, IEnumerable<TProperty>> ListProperty<TProperty>(string name)
		where TProperty : notnull =>
		Add<IEnumerable<TProperty>>(name);

	private Property<TParameters, TProperty> Add<TProperty>(string name)
		where TProperty : notnull
	{
		EnsureMapped();
		NameStack.PushProperty(name);
		var property = new Property<TParameters, TProperty>(this, _parameters, NameStack);
		_properties.Add(property);
		return property;
	}

	private static string GetPropertyName<T1, T2>(Expression<Func<T1, T2>> expression)
	{
		Expression body = expression.Body;
		
		while(body is UnaryExpression unaryExpression)
		{
			body =  unaryExpression.Operand;
		}
		
		if (body is ParameterExpression)
		{
			throw new InvalidOperationException("Please provide a custom name when using a self referencing property.");
		}

		if (body is MemberExpression member)
		{
			return member.Member.Name;
		}
		
		throw new InvalidOperationException("Expression is not referencing a property");
	}
	
	private protected InvalidRequest CollectViolations()
	{
		EnsureMapped();
		var invalid = new InvalidRequest();
		foreach (var property in _properties) invalid.Add(property.Invalid);
		return invalid;
	}
	
	//A property stays on the name stack until it is mapped, the following properties would get a wrong name
	private void EnsureMapped()
	{
		if (NameStack.Depth <= _depth) return;
		throw new InvalidOperationException(
			$"Property \"{NameStack.CurrentName}\" must be mapped before the next property is configured or the request is built.");
	}
}
