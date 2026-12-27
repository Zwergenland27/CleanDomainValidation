using System.Text.Json;

namespace CleanDomainValidation.Application;

/// <summary>
/// Explains why a json value could not be converted, in the terms of the OpenAPI specification
/// </summary>
internal static class JsonDescription
{
	private const int MaxValueLength = 50;

	/// <summary>
	/// Types that can be mapped directly. Everything else is created by a factory method or a nested builder.
	/// </summary>
	private static readonly Dictionary<Type, string> TypeNames = new()
	{
		[typeof(string)] = "string",
		[typeof(bool)] = "boolean",
		[typeof(byte)] = "integer",
		[typeof(short)] = "integer",
		[typeof(int)] = "integer",
		[typeof(long)] = "integer",
		[typeof(float)] = "number",
		[typeof(double)] = "number",
		[typeof(decimal)] = "number"
	};

	public static string GetExpectedType(Type type) =>
		TypeNames.TryGetValue(type, out var name)
			? name
			: throw new NotSupportedException(
				$"{type.Name} can't be mapped directly. Use a primitive type with a factory method, MapComplex or MapEach.");

	public static string WrongType(string expected, JsonElement element)
	{
		var actual = GetActualType(element);

		//For example a number that is too big
		return expected == actual
			? $"is not a valid {expected}."
			: $"must be of type {expected}, but was {actual}.";
	}

	public static string WrongEnumValue(JsonElement element, IEnumerable<string> validValues)
	{
		var actual = element.ValueKind is JsonValueKind.String or JsonValueKind.Number
			? Shorten(element.GetRawText())
			: GetActualType(element);

		return $"must be one of {string.Join(", ", validValues)}, but was {actual}.";
	}

	/// <summary>
	/// Get all values of an enum with the name that is used in json
	/// </summary>
	public static Dictionary<string, TEnum> GetEnumValues<TEnum>(JsonSerializerOptions options) where TEnum : notnull
	{
		Dictionary<string, TEnum> values = [];
		foreach (var name in Enum.GetNames(typeof(TEnum)))
		{
			var value = (TEnum)Enum.Parse(typeof(TEnum), name);
			var json = JsonSerializer.SerializeToElement(value, options);
			values.TryAdd(json.ValueKind is JsonValueKind.String ? json.GetString()! : name, value);
		}

		return values;
	}

	public static string GetActualType(JsonElement element) => element.ValueKind switch
	{
		JsonValueKind.Number => element.GetRawText().AsSpan().ContainsAny('.', 'e', 'E') ? "number" : "integer",
		JsonValueKind.True or JsonValueKind.False => "boolean",
		_ => element.ValueKind.ToString().ToLowerInvariant()
	};

	private static string Shorten(string value) =>
		value.Length <= MaxValueLength ? value : $"{value[..MaxValueLength]}...";
}