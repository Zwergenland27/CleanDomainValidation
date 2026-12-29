using CleanDomainValidation;
using CleanDomainValidation.Application;
using CleanDomainValidation.Application.Extensions;
using CleanDomainValidation.Domain;

namespace Tests.ApplicationTests;

public class ValidatedRequestTests
{
    private sealed record Rename(string Name);
    private static readonly Violation TooShort = new("Name.TooShort", "The name is too short");
    
    private sealed class RenameValidator(RequestValue<string> name) : IValidator<NoParameters, Rename>
    {
        public ValidatedRequiredProperty<Rename> Configure(RequiredPropertyBuilder<NoParameters, Rename> builder)
        {
            var newName = builder.Property(r => r.Name)
                .Required()
                .MapValue(name, value => value.Length < 3 ? TooShort : (Validated<string>)value);
            return builder.Build(v => new Rename(v.Get(newName)));
        }
    }
    
    private static ValidatedRequest<Rename> Build(string name) => Builder<Rename>
        .WithName("Rename")
        .BindParameters(new NoParameters())
        .BuildUsing(new RenameValidator(name));
    
    private static string Describe(ValidatedRequest<Rename> result) => result switch
    {
        Rename request => request.Name,
        InvalidRequest invalid => $"{invalid.Violations[0].Path}: {invalid.Violations[0].Code}"
    };
    
    [Fact]
    public void Switch_ShouldCoverBothCasesWithoutDefault_WhenRequestIsBuilt()
    {
        Assert.Equal("Florian", Describe(Build("Florian")));
        Assert.Equal("name: Name.TooShort", Describe(Build("F")));
    }
    
    [Fact]
    public void GetValueOrThrow_ShouldReturnRequest_WhenRequestIsValid()
    {
        Assert.Equal(new Rename("Florian"), Build("Florian").GetValueOrThrow());
    }
    
    [Fact]
    public void GetValueOrThrow_ShouldThrowWithCodes_WhenRequestIsInvalid()
    {
        var exception = Assert.Throws<InvalidOperationException>(() => Build("F").GetValueOrThrow());
        Assert.Contains("Name.TooShort", exception.Message);
    }
    
    [Fact]
    public void GetValueOrThrow_ShouldThrow_WhenResultIsNotInitialized()
    {
        Assert.Throws<InvalidOperationException>(() => default(ValidatedRequest<Rename>).GetValueOrThrow());
    }
}