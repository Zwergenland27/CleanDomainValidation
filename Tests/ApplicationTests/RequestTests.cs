using System.Text.Json;
using System.Text.Json.Serialization;
using CleanDomainValidation;
using CleanDomainValidation.Application;
using CleanDomainValidation.Application.Extensions;
using CleanDomainValidation.Domain;

namespace Tests.ApplicationTests;

public enum UserType { Admin, Customer }

public sealed record AddressParameters(string Street, int Zip);

public sealed record PhoneParameters(string Number, List<int>? Extensions);

public sealed class UserParameters
{
    public required string Name { get; set; }
    public required int Age { get; set; }
    public required UserType Type { get; set; }
    public required AddressParameters Address { get; set; }
    public required List<PhoneParameters> Phones { get; set; }
    public AddressParameters? Invoice { get; set; }
    public string? Language { get; set; }
    [JsonPropertyName("e-mail")] public string? Email { get; set; }
}

public sealed record Username(string Value)
{
    public static Validated<Username> Create(string value) => value.Length < 3
        ? new Violation("Username.TooShort", "The username is too short")
        : new Username(value);
}

public sealed record Address(string Street, int Zip);

public sealed record Phone(string Number, IEnumerable<int>? Extensions);

public sealed record User(
    int Id, Username Name, int Age, UserType Type, Address Address, IEnumerable<Phone> Phones,
    Address? Invoice, string Language, string? Email);

/// <summary>
/// Complete example with values from the url and the body
/// </summary>
public sealed class UserValidator(RequestValue<int> id) : IValidator<Request<UserParameters>, User>
{
    public ValidatedRequiredProperty<User> Configure(RequiredPropertyBuilder<Request<UserParameters>, User> builder)
    {
        var userId = builder.Property(u => u.Id)
            .Required()
            .MapValue(id);
        
        var name = builder.Property(u => u.Name)
            .Required()
            .Map(p => p.Name, Username.Create);
        
        var age = builder.Property(u => u.Age)
            .Required()
            .Map(p => p.Age);
        
        var type = builder.Property(u => u.Type)
            .Required()
            .Map(p => p.Type);
        
        var address = builder.Property(u => u.Address)
            .Required()
            .MapComplex(p => p.Address, MapAddress);
        
        var phones = builder.ListProperty(u => u.Phones)
            .Required()
            .MapEachComplex(p => p.Phones, inner =>
            {
                var number = inner.Property(p => p.Number)
                    .Required()
                    .Map(p => p.Number);
                
                var extensions = inner.ListProperty(p => p.Extensions)
                    .Optional()
                    .MapEach(p => p.Extensions);
                
                return inner.Build(v => new Phone(v.Get(number), v.Get(extensions)));
            });
        
        var invoice = builder.Property(u => u.Invoice)
            .Optional()
            .MapComplex(p => p.Invoice, MapAddress);
        
        var language = builder.Property(u => u.Language)
            .WithDefault("de")
            .Map(p => p.Language);
        
        var email = builder.Property(u => u.Email)
            .Optional()
            .Map(p => p.Email);
        
        return builder.Build(v => new User(
            v.Get(userId), v.Get(name), v.Get(age), v.Get(type), v.Get(address),
            v.Get(phones), v.Get(invoice), v.Get(language), v.Get(email)));
    }
    
    private static ValidatedRequiredProperty<Address> MapAddress(
        RequiredPropertyBuilder<Request<AddressParameters>, Address> builder)
    {
        var street = builder.Property(a => a.Street)
            .Required()
            .Map(p => p.Street);
        
        var zip = builder.Property(a => a.Zip)
            .Required()
            .Map(p => p.Zip);
        
        return builder.Build(v => new Address(v.Get(street), v.Get(zip)));
    }
}

public class RequestTests
{
    private const string Minimal =
        """
        {"name":"Florian","age":30,"type":"Admin","address":{"street":"Hauptstr.","zip":1067},"phones":[{"number":"1"}]}
        """;
    
    private static Request<T> Parse<T>(string json, JsonSerializerOptions? options = null) where T : notnull =>
        JsonSerializer.Deserialize<Request<T>>(json, options ?? JsonSerializerOptions.Web)!;
    
    private static ValidatedRequest<User> Build(string json, JsonSerializerOptions? options = null) => Builder<User>
        .WithName("Users.Create")
        .BindParameters(Parse<UserParameters>(json, options))
        .BuildUsing(new UserValidator(1));
    
    private static List<string> Codes(ValidatedRequest<User> result) =>
        Assert.IsType<InvalidRequest>(result.Value).Violations.Select(violation => violation.Code).ToList();
    
    [Fact]
    public void BuildUsing_ShouldCreateRequest_WhenOnlyRequiredFieldsAreSet()
    {
        var user = Build(Minimal).GetValueOrThrow();
        Assert.Equal(1, user.Id);
        Assert.Equal(new Username("Florian"), user.Name);
        Assert.Equal(30, user.Age);
        Assert.Equal(UserType.Admin, user.Type);
        Assert.Equal(new Address("Hauptstr.", 1067), user.Address);
        Assert.Equal(new Phone("1", null), Assert.Single(user.Phones));
        Assert.Null(user.Invoice);
        Assert.Equal("de", user.Language);
        Assert.Null(user.Email);
    }
    
    [Fact]
    public void BuildUsing_ShouldReportEveryMissingField_WhenBodyIsEmpty()
    {
        List<string> expected =
        [
            "Users.Create.Name.Missing", "Users.Create.Age.Missing", "Users.Create.Type.Missing",
            "Users.Create.Address.Missing", "Users.Create.Phones.Missing"
        ];
        Assert.Equal(expected, Codes(Build("{}")));
    }
    
    [Fact]
    public void BuildUsing_ShouldReportAllViolations_WhenFieldsAreWrongForDifferentReasons()
    {
        List<string> expected =
        [
            "Username.TooShort", "Users.Create.Age.InvalidType", "Users.Create.Type.Missing",
            "Users.Create.Address.Street.Missing", "Users.Create.Address.Zip.InvalidType",
            "Users.Create.Phones.Number.Missing", "Users.Create.Phones.InvalidType",
            "Users.Create.Phones.Extensions.InvalidType", "Users.Create.Invoice.Zip.Missing"
        ];
        List<string> expectedPaths =
        [
            "name", "age", "type", "address.street", "address.zip",
            "phones[1].number", "phones[2]", "phones[3].extensions[1]", "invoice.zip"
        ];
        var result = Build(
            """
            {"name":"F","age":"abc","address":{"zip":"abc"},
            "phones":[{"number":"1"},{},null,{"number":"2","extensions":[1,"a"]}],"invoice":{"street":"Weg"}}
            """);
        Assert.Equal(expected, Codes(result));
        Assert.Equal(expectedPaths, Assert.IsType<InvalidRequest>(result.Value).Violations.Select(violation => violation.Path!).ToList());
    }
    
    [Theory]
    [InlineData("[]")]
    [InlineData("5")]
    [InlineData("\"text\"")]
    public void BuildUsing_ShouldReportEveryField_WhenBodyIsNotAnObject(string json)
    {
        Assert.Equal(8, Codes(Build(json)).Count(code => code.EndsWith(".InvalidType")));
    }
    
    [Fact]
    public void Map_ShouldUseJsonName_WhenFieldHasCustomName()
    {
        Assert.Equal("a@b.de", Build(Minimal.Replace("{\"name\"", "{\"e-mail\":\"a@b.de\",\"name\"")).GetValueOrThrow().Email);
    }
    
    [Fact]
    public void Map_ShouldIgnoreCasing_WhenJsonOptionsAreCaseInsensitive()
    {
        var json = Minimal.Replace("\"name\"", "\"NAME\"");
        var caseSensitive = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        Assert.Equal(new Username("Florian"), Build(json).GetValueOrThrow().Name);
        Assert.Equal("Users.Create.Name.Missing", Codes(Build(json, caseSensitive))[0]);
    }
    
    private sealed class ActionValidator<T>(Action<RequiredPropertyBuilder<Request<T>, string>> map)
        : IValidator<Request<T>, string> where T : notnull
    {
        public ValidatedRequiredProperty<string> Configure(RequiredPropertyBuilder<Request<T>, string> builder)
        {
            map(builder);
            return builder.Build(_ => "");
        }
    }
    
    private static void Configure<T>(Action<RequiredPropertyBuilder<Request<T>, string>> map) where T : notnull => Builder<string>
        .WithName("Test")
        .BindParameters(Parse<T>("{}"))
        .BuildUsing(new ActionValidator<T>(map));
    
    [Fact]
    public void Map_ShouldThrowArgumentException_WhenNestedFieldIsSelected()
    {
        Assert.Throws<ArgumentException>(() =>
            Configure<UserParameters>(builder => builder.Property<string>("Street").Required().Map(p => p.Address.Street)));
    }
    
    [Fact]
    public void Map_ShouldThrowNotSupportedException_WhenFieldIsNotPrimitive()
    {
        Assert.Throws<NotSupportedException>(() =>
            Configure<UserParameters>(builder => builder.Property<AddressParameters>("Address").Required().Map(p => p.Address)));
    }
    
    [Fact]
    public void MapEach_ShouldThrowNotSupportedException_WhenElementsAreNotPrimitive()
    {
        Assert.Throws<NotSupportedException>(() =>
            Configure<UserParameters>(builder => builder.ListProperty<PhoneParameters>("Phones").Required().MapEach(p => p.Phones)));
    }
    
    private sealed record ConverterParameters(
        [property: JsonConverter(typeof(JsonStringEnumConverter<UserType>))] UserType Type);
    
    [Fact]
    public void Map_ShouldThrowNotSupportedException_WhenFieldHasOwnConverter()
    {
        Assert.Throws<NotSupportedException>(() =>
            Configure<ConverterParameters>(builder => builder.Property<UserType>("Type").Required().Map(p => p.Type)));
    }
    
    [Fact]
    public void Serialize_ShouldReturnOriginalJson_WhenRequestIsWritten()
    {
        const string json = """{"name":"Florian","unknown":[1,2]}""";
        Assert.Equal(json, JsonSerializer.Serialize(Parse<UserParameters>(json), JsonSerializerOptions.Web));
    }
    
    [Fact]
    public void Deserialize_ShouldThrowJsonException_WhenJsonIsMalformed()
    {
        Assert.Throws<JsonException>(() => Parse<UserParameters>("""{"name":"""));
    }
}