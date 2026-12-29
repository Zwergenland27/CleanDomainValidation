using System.Linq.Expressions;
using System.Reflection;
using CleanDomainValidation;
using CleanDomainValidation.Application;
using CleanDomainValidation.Application.Extensions;
using CleanDomainValidation.Domain;

namespace Tests.ApplicationTests.Mapping;

/// <summary>
/// Looks for the map method of every combination of property, value and creation
/// </summary>
public class MapMethodCompletenessTests
{
    public enum Creation { Direct, Constructor, Factory, Nested, Inherited }
    
    private static readonly Type[] PropertyKinds = [typeof(RequiredProperty<,>), typeof(PropertyWithDefault<,>), typeof(OptionalProperty<,>)];
    private static readonly Type[] Values = [typeof(string), typeof(int), typeof(Color)];
    private static readonly Type[] NestedParameters = [typeof(ClassParameters), typeof(StructParameters)];
    private static readonly Type[] Properties = [typeof(ClassProperty), typeof(StructProperty)];
    
    private static readonly List<MethodInfo> MapMethods = typeof(RequestMapExtensions).Assembly.GetExportedTypes()
        .Where(type => type.Namespace == typeof(RequestMapExtensions).Namespace)
        .SelectMany(type => type.GetMethods(BindingFlags.Public | BindingFlags.Static))
        .ToList();
    
    private static readonly List<(string Name, Type Kind, Creation Creation, Type Property, Type Value)> AllCombinations =
    [
        ..from name in new[] { "Map", "MapEach", "MapValue" }
        from kind in PropertyKinds
        from value in Values
        select (name, kind, Creation.Direct, value, value),
        ..from name in new[] { "Map", "MapEach", "MapValue" }
        from kind in PropertyKinds
        from creation in new[] { Creation.Constructor, Creation.Factory }
        from property in Properties
        from value in Values
        select (name, kind, creation, property, value),
        ..from name in new[] { "MapComplex", "MapEachComplex" }
        from kind in PropertyKinds
        from property in Properties
        from nested in NestedParameters
        select (name, kind, Creation.Nested, property, nested),
        //Only classes and interfaces can be inherited
        ..from name in new[] { "MapInherited", "MapEachInherited" }
        from kind in PropertyKinds
        select (name, kind, Creation.Inherited, typeof(Shape), typeof(ShapeParameters))
    ];
    
    public static TheoryData<string, Type, Creation, Type, Type> Combinations
    {
        get
        {
            var data = new TheoryData<string, Type, Creation, Type, Type>();
            foreach (var (name, kind, creation, property, value) in AllCombinations)
            {
                data.Add(name, kind, creation, property, value);
            }
            return data;
        }
    }
    
    [Theory]
    [MemberData(nameof(Combinations))]
    public void MapMethods_ShouldContainExactlyOneMethod_WhenCombinationIsUsed(
        string name, Type kind, Creation creation, Type property, Type value)
    {
        //None means that the method is missing, more than one that the call is ambiguous
        Assert.Single(MapMethods, method => Matches(method, name, kind, creation, property, value));
    }
    
    [Fact]
    public void MapMethods_ShouldNotContainOtherMethods_WhenAllCombinationsAreChecked()
    {
        var untested = MapMethods.Where(method => !AllCombinations.Any(combination => Matches(
            method, combination.Name, combination.Kind, combination.Creation, combination.Property, combination.Value)));
        Assert.Empty(untested);
    }
    
    public static TheoryData<string, bool> Nullabilities
    {
        get
        {
            var data = new TheoryData<string, bool>();
            foreach (var method in MapMethods) data.Add(method.ToString()!, IsOptional(method));
            return data;
        }
    }
    
    //The compiler only warns about missing values if the nullability is part of the returned type
    [Theory]
    [MemberData(nameof(Nullabilities))]
    public void MapMethods_ShouldOnlyReturnNullableValue_WhenPropertyIsOptional(string signature, bool isOptional)
    {
        var method = Assert.Single(MapMethods, method => method.ToString() == signature && IsOptional(method) == isOptional);
        var value = new NullabilityInfoContext().Create(method.ReturnParameter).GenericTypeArguments[0];
        Assert.Equal(isOptional ? NullabilityState.Nullable : NullabilityState.NotNull, value.ReadState);
    }
    
    private static bool IsOptional(MethodInfo method) =>
        method.GetParameters()[0].ParameterType.GetGenericTypeDefinition() == typeof(OptionalProperty<,>);
    
    private static bool Matches(MethodInfo method, string name, Type kind, Creation creation, Type property, Type value)
    {
        if (method.Name != name) return false;
        
        var isValue = name == "MapValue";
        Type[] typeArguments = creation is Creation.Direct
            ? [typeof(Parameters), property]
            : [typeof(Parameters), property, value];
        
        if (method.GetGenericArguments().Length != typeArguments.Length) return false;
        
        MethodInfo closed;
        try
        {
            closed = method.MakeGenericMethod(typeArguments);
        }
        catch (ArgumentException)
        {
            //The constraints don't allow these types
            return false;
        }
        
        var isEach = name.StartsWith("MapEach");
        var isOptional = kind == typeof(OptionalProperty<,>);
        var target = isEach ? typeof(IEnumerable<>).MakeGenericType(property) : property;
        var source = isEach ? typeof(IEnumerable<>).MakeGenericType(value) : value;
        List<Type> expected =
        [
            kind.MakeGenericType(isValue ? typeof(Parameters) : typeof(Request<Parameters>), target),
            isValue
                ? NullableIf(kind != typeof(RequiredProperty<,>), typeof(RequestValue<>).MakeGenericType(source))
                : typeof(Expression<>).MakeGenericType(typeof(Func<,>).MakeGenericType(
                    typeof(Parameters), NullableIf(kind != typeof(RequiredProperty<,>), source)))
        ];
        
        if (creation is Creation.Constructor) expected.Add(typeof(Func<,>).MakeGenericType(value, property));
        
        if (creation is Creation.Factory)
        {
            expected.Add(typeof(Func<,>).MakeGenericType(value, typeof(Validated<>).MakeGenericType(property)));
        }
        
        if (creation is Creation.Nested)
        {
            expected.Add(typeof(Func<,>).MakeGenericType(
                typeof(RequiredPropertyBuilder<,>).MakeGenericType(typeof(Request<>).MakeGenericType(value), property),
                typeof(ValidatedRequiredProperty<>).MakeGenericType(property)));
        }
        
        if (creation is Creation.Inherited)
        {
            expected.Add(typeof(Action<>).MakeGenericType(typeof(TypeMappings<,>).MakeGenericType(value, property)));
        }
        
        if (!isValue) expected.Add(typeof(Violation));
        
        return closed.ReturnType == typeof(MappedValue<>).MakeGenericType(NullableIf(isOptional, target))
               && closed.GetParameters().Select(parameter => parameter.ParameterType).SequenceEqual(expected);
    }
    
    //Only value types have their own nullable type
    private static Type NullableIf(bool condition, Type type) =>
        condition && type.IsValueType ? typeof(Nullable<>).MakeGenericType(type) : type;
}