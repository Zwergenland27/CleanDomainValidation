using System.Text.Json.Serialization;
using CleanDomainValidation.Domain;

namespace Tests.ApplicationTests;

public enum Color { Red, Blue, Forbidden }

/// <summary>
/// Parameter object with a field for every kind of value: class, struct, enum, nested class and nested struct
/// </summary>
public sealed class Parameters
{
    public required string Text { get; set; }
    public string? OptionalText { get; set; }
    public required int Number { get; set; }
    public int? OptionalNumber { get; set; }
    public required Color Color { get; set; }
    public Color? OptionalColor { get; set; }
    public required ClassParameters Class { get; set; }
    public ClassParameters? OptionalClass { get; set; }
    public required StructParameters Struct { get; set; }
    public StructParameters? OptionalStruct { get; set; }
    public required List<string> Texts { get; set; }
    public List<string>? OptionalTexts { get; set; }
    public required List<int> Numbers { get; set; }
    public List<int>? OptionalNumbers { get; set; }
    public required List<Color> Colors { get; set; }
    public List<Color>? OptionalColors { get; set; }
    public required List<ClassParameters> Classes { get; set; }
    public List<ClassParameters>? OptionalClasses { get; set; }
    public required List<StructParameters> Structs { get; set; }
    public List<StructParameters>? OptionalStructs { get; set; }
    public required ShapeParameters Shape { get; set; }
    public ShapeParameters? OptionalShape { get; set; }
    public required List<ShapeParameters> Shapes { get; set; }
    public List<ShapeParameters>? OptionalShapes { get; set; }
    public required bool Bool { get; set; }
    public required byte Byte { get; set; }
    public required short Short { get; set; }
    public required long Long { get; set; }
    public required float Float { get; set; }
    public required double Double { get; set; }
    public required decimal Decimal { get; set; }
}

public sealed record ClassParameters(int Number);

public readonly record struct StructParameters(int Number);

/// <summary>
/// Closed parameter object whose discriminators are declared
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(CircleParameters), "circle")]
[JsonDerivedType(typeof(SquareParameters), "square")]
public closed record ShapeParameters
{
    public required string Name { get; init; }
}

public sealed record CircleParameters : ShapeParameters
{
    public required int Radius { get; init; }
}

public sealed record SquareParameters : ShapeParameters
{
    public required int Length { get; init; }
}

public closed record Shape(string Name);
public sealed record Circle(string Name, int Radius) : Shape(Name);
public sealed record Square(string Name, int Length) : Shape(Name);

/// <summary>
/// Property that is a class and can be created from a class, a struct and an enum
/// </summary>
public sealed record ClassProperty(string Text)
{
    public ClassProperty(int number) : this(number.ToString()) { }
    
    public ClassProperty(Color color) : this(color.ToString()) { }
    
    public static Validated<ClassProperty> Create(string value) =>
        value == "forbidden" ? PropertyViolations.Forbidden : new ClassProperty(value);
    
    public static Validated<ClassProperty> Create(int value) =>
        value < 0 ? PropertyViolations.Forbidden : new ClassProperty(value);
    
    public static Validated<ClassProperty> Create(Color value) =>
        value is Color.Forbidden ? PropertyViolations.Forbidden : new ClassProperty(value);
}

/// <summary>
/// Property that is a struct and can be created from a class, a struct and an enum
/// </summary>
public readonly record struct StructProperty(string Text)
{
    public StructProperty(int number) : this(number.ToString()) { }
    
    public StructProperty(Color color) : this(color.ToString()) { }
    
    public static Validated<StructProperty> Create(string value) =>
        value == "forbidden" ? PropertyViolations.Forbidden : new StructProperty(value);
    
    public static Validated<StructProperty> Create(int value) =>
        value < 0 ? PropertyViolations.Forbidden : new StructProperty(value);
    
    public static Validated<StructProperty> Create(Color value) =>
        value is Color.Forbidden ? PropertyViolations.Forbidden : new StructProperty(value);
}

public static class PropertyViolations
{
    public static Violation Forbidden => new("Property.Forbidden", "The value is forbidden");
}

/// <summary>
/// Request object with only the property that is tested
/// </summary>
public sealed record Result<T>(T Value);