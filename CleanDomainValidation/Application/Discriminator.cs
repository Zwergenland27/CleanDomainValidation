using System.Text.Json;

namespace CleanDomainValidation.Application;

/// <summary>
/// Json field that decides which derived type an object has
/// </summary>
/// <remarks>
/// Name and values are taken from the json contract. It doesn't matter if they are declared with
/// JsonDerivedTypeAttribute or inferred from a closed class.
/// </remarks>
internal sealed class Discriminator
{
    private readonly Dictionary<object, Type> _types;
    
    public string Name { get; }
    public IReadOnlyCollection<Type> Types => _types.Values;
    
    private Discriminator(string name, Dictionary<object, Type> types)
    {
        Name = name;
        _types = types;
    }
    
    public static Discriminator Create(Type baseType, JsonSerializerOptions options)
    {
        var polymorphism = options.GetTypeInfo(baseType).PolymorphismOptions;
        if (polymorphism is null || polymorphism.DerivedTypes.Count == 0)
        {
            throw new InvalidOperationException(
                $"{baseType.Name} has no derived types in the json contract. Add a JsonDerivedType attribute for every derived type, " +
                "or declare the class as closed and set InferClosedTypePolymorphism in its JsonPolymorphic attribute.");
        }
        Dictionary<object, Type> types = [];
        foreach (var derived in polymorphism.DerivedTypes)
        {
            if (derived.TypeDiscriminator is not { } value)
            {
                throw new InvalidOperationException(
                    $"{derived.DerivedType.Name} has no type discriminator. Set it in the JsonDerivedType attribute of {baseType.Name}.");
            }
            types.Add(value, derived.DerivedType);
        }
        return new Discriminator(polymorphism.TypeDiscriminatorPropertyName, types);
    }
    
    public Field<Type> Read(JsonElement element)
    {
        //Values are either strings or integers and compared exactly, the same way as in System.Text.Json
        object? value = element.ValueKind switch
        {
            JsonValueKind.String => element.GetString(),
            JsonValueKind.Number when element.TryGetInt32(out var number) => number,
            _ => null
        };
        if (value is not null && _types.TryGetValue(value, out var type)) return type;
        return new InvalidType(JsonDescription.WrongEnumValue(element, _types.Keys.Select(key => key.ToString()!)));
    }
}