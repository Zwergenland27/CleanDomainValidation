# CleanDomainValidation

Write your validation rules once in the domain layer and reuse them to validate requests in the application layer.

- **Every failure is visible in the return type.** Results are C# unions, so the compiler checks that you handle every case.
- **All mistakes of a request are reported at once**, including missing fields, wrong types and unknown enum values.
- **Your parameter objects say what you mean.** A required field is not nullable, and the OpenAPI document matches what is validated.

```json
[
  {
    "code": "Username.TooShort",
    "message": "The username needs at least 3 characters.",
    "path": "name"
  },
  {
    "code": "Users.Update.Age.InvalidType",
    "message": "Property \"Age\" must be of type integer, but was string.",
    "path": "age"
  },
  {
    "code": "Users.Update.Phones.Number.Missing",
    "message": "Property \"Number\" is required but missing or null in the request.",
    "path": "phones[1].number"
  }
]
```

## Contents

- [Installation](#installation)
- [Domain layer](#domain-layer)
- [Application layer](#application-layer)
- [ASP.NET Core](#aspnet-core)
- [Upgrading from version 1](#upgrading-from-version-1)

## Installation

| Package | Use it in |
| --- | --- |
| `Zwergenland.CleanDomainValidation` | Domain and application layer, has no dependency on ASP.NET Core |
| `Zwergenland.CleanDomainValidation.AspNetCore` | Presentation layer: url values, json settings and OpenAPI |

```
dotnet add package Zwergenland.CleanDomainValidation
dotnet add package Zwergenland.CleanDomainValidation.AspNetCore
```

Both packages need .NET 11 and C# 15. The examples use these namespaces:

```csharp
using System.Text.Json.Serialization;                //only for inheritance
using CleanDomainValidation;                         //RequestValue
using CleanDomainValidation.Domain;                  //Validated, Invalid, Violation, DomainError, Success
using CleanDomainValidation.Application;             //IValidator, Request, Builder, InvalidRequest
using CleanDomainValidation.Application.Extensions;  //all map methods
using CleanDomainValidation.AspNetCore;              //UrlValue, AddCleanDomainValidation
```

A forgotten case in a `switch` is only a warning by default. Turn it into an error in your project file:

```xml
<PropertyGroup>
  <WarningsAsErrors>CS8509</WarningsAsErrors>
</PropertyGroup>
```

## Domain layer

There are two kinds of failures:

| Failure | Type | How many |
| --- | --- | --- |
| An input is invalid | `Violation`, collected in `Invalid` | All of them at once |
| An operation is not possible | Your own type that inherits from `DomainError` | Exactly one |

### Validate a value

A factory method that can fail returns `Validated<T>`. It contains either the value or an `Invalid` with at least one violation. Both are converted implicitly.

```cs
public sealed record Username
{
    public string Value { get; }

    private Username(string value) => Value = value;

    public static Validated<Username> Create(string value)
    {
        var invalid = new Invalid();
        if (value.Length < 3) invalid.Add(new Violation("Username.TooShort", "The username needs at least 3 characters."));
        if (value.Contains(' ')) invalid.Add(new Violation("Username.Whitespace", "The username must not contain spaces."));
        if (invalid.HasViolations) return invalid;

        return new Username(value);
    }
}
```

If there is only one rule, return the violation directly:

```cs
public sealed record Age
{
    public int Value { get; }

    private Age(int value) => Value = value;

    public static Validated<Age> Create(int value)
    {
        if (value < 18) return new Violation("Age.TooYoung", $"The user must be 18 years old, but is only {value}.");
        return new Age(value);
    }
}
```

Use a `switch` to read the result. For values that are known to be valid, for example because they were loaded from the database, there is `GetValueOrThrow()`.

### Describe the result of an operation

Every error is its own record:

```cs
public sealed record NameUnchanged() : DomainError("User.NameUnchanged", "The user already has this name.");

public sealed record UserNotFound(int Id) : DomainError("User.NotFound", $"User {Id} does not exist.");
```

Every operation declares a union with everything that can happen. Use `Success` if there is no value to return.

```cs
public union RenameResult(Success, NameUnchanged);

public sealed class User(int id, Username name)
{
    public int Id { get; } = id;
    public Username Name { get; private set; } = name;

    public RenameResult Rename(Username name)
    {
        if (Name == name) return new NameUnchanged();

        Name = name;
        return new Success();
    }
}
```

An outer operation passes on the errors of an inner one with a `switch`:

```cs
public union UpdateUserResult(User, UserNotFound, NameUnchanged);

public sealed class UserService
{
    private readonly Dictionary<int, User> _users = new()
    {
        [1] = new User(1, Username.Create("Florian").GetValueOrThrow())
    };

    public UpdateUserResult Update(UpdateUser command)
    {
        if (!_users.TryGetValue(command.Id, out var user)) return new UserNotFound(command.Id);

        return user.Rename(command.Name) switch
        {
            Success => user,
            NameUnchanged error => error
        };
    }
}
```

The errors don't know anything about HTTP. Which status code belongs to which error is decided in the [presentation layer](#aspnet-core).

## Application layer

A validator maps an unvalidated parameter object to a request that only contains valid values.

### Parameters and request

The parameter object describes the json body with simple types. Fields that are required are not nullable, optional fields are.

```cs
public enum UserType { Admin, Customer }

public sealed record UpdateUserParameters(
    string Name,
    int Age,
    UserType? Type,
    string? Language,
    List<PhoneParameters> Phones);

public sealed record PhoneParameters(string Number, string? Label);
```

The request contains the types of your domain:

```cs
public sealed record UpdateUser(
    int Id,
    Username Name,
    Age Age,
    UserType? Type,
    string Language,
    IEnumerable<Phone> Phones);

public sealed record Phone(string Number, string? Label);
```

### Validator

```cs
public sealed class UpdateUserValidator(RequestValue<int> id) : IValidator<Request<UpdateUserParameters>, UpdateUser>
{
    public ValidatedRequiredProperty<UpdateUser> Configure(
        RequiredPropertyBuilder<Request<UpdateUserParameters>, UpdateUser> builder)
    {
        var userId = builder.Property(u => u.Id)
            .Required()
            .MapValue(id);

        var name = builder.Property(u => u.Name)
            .Required()
            .Map(p => p.Name, Username.Create);

        var age = builder.Property(u => u.Age)
            .Required()
            .Map(p => p.Age, Age.Create);

        var type = builder.Property(u => u.Type)
            .Optional()
            .Map(p => p.Type);

        var language = builder.Property(u => u.Language)
            .WithDefault("en")
            .Map(p => p.Language);

        var phones = builder.ListProperty(u => u.Phones)
            .Required()
            .MapEachComplex(p => p.Phones, MapPhone);

        return builder.Build(v => new UpdateUser(
            v.Get(userId), v.Get(name), v.Get(age), v.Get(type), v.Get(language), v.Get(phones)));
    }

    private static ValidatedRequiredProperty<Phone> MapPhone(
        RequiredPropertyBuilder<Request<PhoneParameters>, Phone> builder)
    {
        var number = builder.Property(p => p.Number)
            .Required()
            .Map(p => p.Number);

        var label = builder.Property(p => p.Label)
            .Optional()
            .Map(p => p.Label);

        return builder.Build(v => new Phone(v.Get(number), v.Get(label)));
    }
}
```

Every property is configured in three steps, and `Build` creates the request at the end.

#### 1. Select the property

Use `Property`, or `ListProperty` for lists. The name of the property is used in the generated codes. You can pass another one as second parameter, or only a name if the value is not a property of the request.

#### 2. Define what happens if the value is missing

| Method | Missing or null | Nullable |
| --- | --- | --- |
| `Required()` | Adds a violation | No |
| `WithDefault(value)` | Uses the default value | No |
| `Optional()` | Results in null | Yes |

`Required` also accepts your own message or a complete `Violation`.

#### 3. Map the value

| Method | Source |
| --- | --- |
| `Map(p => p.Name)` | A field that already has the right type |
| `Map(p => p.Name, value => new Name(value))` | A field and a constructor |
| `Map(p => p.Name, Username.Create)` | A field and a factory method that returns `Validated<T>` |
| `MapComplex(p => p.Address, MapAddress)` | A nested object |
| `MapInherited(p => p.Payment, types => ...)` | A nested object with [several types](#inheritance) |
| `MapValue(id)` | A value that is not part of the body, with the same constructor and factory variants as `Map` |

For lists there are `MapEach`, `MapEachComplex` and `MapEachInherited`.

Fields can be a `string`, `bool`, number or enum. Use a `string` with a factory method for everything else, for example dates or ids. Your factory method then decides which formats are valid.

#### Build

The map methods don't return the value itself, because it can still be invalid at this point. They return a `MappedValue<T>`, which can only be read with `v.Get(...)` inside of `Build`. The function that you pass to `Build` is only called if every property is valid.

It can also return a `Validated<T>`. Use this for rules that need more than one property.

Methods that map shared properties return the `MappedValue<T>` as well.

### Code, path and message

The code describes what is wrong. Generated codes consist of the name of the builder, the names of the properties and the reason. The path describes where it is wrong, with the names of the json fields and the index of list elements:

| Body | Code | Path |
| --- | --- | --- |
| `age` is missing or null | `Users.Update.Age.Missing` | `age` |
| `"age": "abc"` | `Users.Update.Age.InvalidType` | `age` |
| `"type": "King"` | `Users.Update.Type.InvalidType` | `type` |
| `number` is missing in the second phone | `Users.Update.Phones.Number.Missing` | `phones[1].number` |
| `"name": "F"` | `Username.TooShort`, from your factory method | `name` |

The builder returns a `ValidatedRequest<T>`. It contains either the request or an `InvalidRequest`, whose violations are of type `RequestViolation`. Your factory methods still return a normal `Violation` without a path, the validator adds the location. The domain therefore doesn't have to know the request.

Two cases are special:

- **Values that are not part of the body** use the name of the property in camel case, for example `id`.
- **Factory methods in `Build`** result in the path of the nested object, or in null if the whole request is rejected.

The messages contain the expected and the actual type, or all valid values of an enum:

```
Property "Type" must be one of Admin, Customer, but was "King".
```

To replace `InvalidType`, pass your own `Violation` as last parameter to the map method.

### Inheritance

A field of the json, the discriminator, decides which type is created. Declare it with the attributes of System.Text.Json:

```cs
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(CardParameters), "card")]
[JsonDerivedType(typeof(TransferParameters), "transfer")]
public closed record PaymentParameters
{
    public required decimal Amount { get; init; }
}

public sealed record CardParameters : PaymentParameters
{
    public required string Number { get; init; }
}

public sealed record TransferParameters : PaymentParameters
{
    public required string Iban { get; init; }
}
```

The types of the domain are normal classes:

```cs
public closed record Payment(decimal Amount);
public sealed record Card(decimal Amount, string Number) : Payment(Amount);
public sealed record Transfer(decimal Amount, string Iban) : Payment(Amount);

public sealed record CreateOrderParameters(PaymentParameters Payment);
public sealed record CreateOrder(Payment Payment);
```

Add a nested builder for every derived type:

```cs
public sealed class CreateOrderValidator : IValidator<Request<CreateOrderParameters>, CreateOrder>
{
    public ValidatedRequiredProperty<CreateOrder> Configure(
        RequiredPropertyBuilder<Request<CreateOrderParameters>, CreateOrder> builder)
    {
        var payment = builder.Property(o => o.Payment)
            .Required()
            .MapInherited(p => p.Payment, types => types
                .Add<CardParameters, Card>(card =>
                {
                    var amount = MapAmount(card);
                    var number = card.Property(c => c.Number).Required().Map(p => p.Number);
                    return card.Build(v => new Card(v.Get(amount), v.Get(number)));
                })
                .Add<TransferParameters, Transfer>(transfer =>
                {
                    var amount = MapAmount(transfer);
                    var iban = transfer.Property(t => t.Iban).Required().Map(p => p.Iban);
                    return transfer.Build(v => new Transfer(v.Get(amount), v.Get(iban)));
                }));

        return builder.Build(v => new CreateOrder(v.Get(payment)));
    }

    //Shared by all payments
    private static MappedValue<decimal> MapAmount<TParameters, TPayment>(
        RequiredPropertyBuilder<Request<TParameters>, TPayment> builder)
        where TParameters : PaymentParameters
        where TPayment : Payment =>
        builder.Property(p => p.Amount).Required().Map(p => p.Amount);
}
```

A missing discriminator results in `Orders.Create.Payment.type.Missing`, an unknown one in `Orders.Create.Payment.type.InvalidType`.

- **Forgotten types:** if a derived type has no `Add`, the first request throws an `InvalidOperationException`, regardless of its content. One test per validator is enough to notice this.
- **Inferred discriminators:** for a `closed` class you can replace the `JsonDerivedType` attributes with `InferClosedTypePolymorphism = true` in the `JsonPolymorphic` attribute. The discriminators are then the names of the classes, so renaming a class changes your API.
- **Other base types:** interfaces and abstract classes work as well, but they need the `JsonDerivedType` attributes.

## ASP.NET Core

### Setup

```cs
builder.Services.AddCleanDomainValidation();
```

This changes the json options of minimal APIs. **They also apply to responses.**

- Numbers in quotation marks are not accepted as numbers.
- Enums are represented by their names.
- OpenAPI describes your parameter object instead of `Request<T>`, with its required fields and enum values.

Controllers have their own json options, which are not changed. Set them with `AddControllers().AddJsonOptions(...)`.

### Endpoint

```cs
app.MapPut("/users/{id}", (UrlValue<int> id, Request<UpdateUserParameters> request, UserService service) =>
    Builder<UpdateUser>
        .WithName("Users.Update")
        .BindParameters(request)
        .BuildUsing(new UpdateUserValidator(id)) switch
        {
            UpdateUser command => ToHttp(service.Update(command)),
            InvalidRequest invalid => Results.BadRequest(invalid.Violations)
        });

static IResult ToHttp(UpdateUserResult result) => result switch
{
    User user => Results.Ok(user.Id),
    UserNotFound error => Results.NotFound(error),
    NameUnchanged error => Results.Conflict(error)
};
```

- `Request<T>` contains the body. ASP.NET only checks that it is valid json. If it isn't, ASP.NET responds with 400 on its own, without violations.
- `UrlValue<T>` contains a route or query parameter. A missing or wrong value is reported by the validator together with all other violations.

### Values that are not part of the body

Pass them to the constructor of the validator as `RequestValue<T>` and map them with `MapValue`. If the property is optional or has a default value, use `RequestValue<T>?`. `UrlValue<T>` and existing values, for example the id of the current user, are converted implicitly.

A request without a body uses `NoParameters`:

```cs
public sealed record SearchUsers(string? Name, int Page);

public sealed class SearchUsersValidator(RequestValue<string>? name, RequestValue<int>? page)
    : IValidator<NoParameters, SearchUsers>
{
    public ValidatedRequiredProperty<SearchUsers> Configure(
        RequiredPropertyBuilder<NoParameters, SearchUsers> builder)
    {
        var searchName = builder.Property(s => s.Name).Optional().MapValue(name);
        var searchPage = builder.Property(s => s.Page).WithDefault(1).MapValue(page);

        return builder.Build(v => new SearchUsers(v.Get(searchName), v.Get(searchPage)));
    }
}
```

```cs
app.MapGet("/users", (UrlValue<string> name, UrlValue<int> page) =>
    Builder<SearchUsers>
        .WithName("Users.Search")
        .BindParameters(new NoParameters())
        .BuildUsing(new SearchUsersValidator(name, page)) switch
        {
            SearchUsers query => Results.Ok(query),
            InvalidRequest invalid => Results.BadRequest(invalid.Violations)
        });
```

## Upgrading from version 1

Version 2 is a redesign. The structure with builders and the fluent API is still the same, but every validator has to be changed.

| Version 1 | Version 2 |
| --- | --- |
| `CanFail` | Your own union with `Success` |
| `CanFail<T>` of a value object | `Validated<T>` |
| `CanFail<T>` of an operation | Your own union with `T` |
| `CanFail<T>` of a builder | `ValidatedRequest<T>` |
| `Error.Validation(...)` | `new Violation(...)` |
| `Error.NotFound(...)`, `Error.Conflict(...)`, ... | Your own record that inherits from `DomainError` |
| `HasFailed`, `Errors`, `Type` | `switch` |
| `result.Value` | `switch` or `GetValueOrThrow()` |
| `IRequestBuilder<TParameters, TRequest>` | `IValidator<Request<TParameters>, TRequest>` |
| `IParameters`, `IRequest` | Not needed anymore |
| Nullable parameters for required fields | Not nullable |
| `ClassProperty`, `StructProperty`, `EnumProperty` | `Property` |
| `Map` with a nested builder | `MapComplex` |
| `MapParameter(p => p.Id, id)` | Constructor of the validator and `MapValue(id)` |
| `BuildUsing<TBuilder>()` | `BuildUsing(new Validator())` |
| `Build(() => new Request(name))` | `Build(v => new Request(v.Get(name)))` |

- **`result.Value` often still compiles**, but it is now an `object?` that can also be an `Invalid` or an `InvalidRequest`.
- **Violations of a request contain a path**, for example `phones[1].number`. Clients can use it to show a violation next to the right input.

## License

[MIT](https://github.com/Zwergenland27/CleanDomainValidation/blob/master/LICENSE.txt)