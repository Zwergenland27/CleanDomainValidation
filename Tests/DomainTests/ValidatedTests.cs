using CleanDomainValidation.Domain;

namespace Tests.DomainTests;

public class ValidatedTests
{
    private static Violation TooShort => new("Name.TooShort", "The name is too short");
    
    private static string Describe(Validated<string> result) => result switch
    {
        string value => value,
        Invalid invalid => invalid.Violations[0].Code
    };
    
    [Fact]
    public void Switch_ShouldMatchValue_WhenValueReturned()
    {
        Assert.Equal("Dresden", Describe("Dresden"));
    }
    
    [Fact]
    public void Switch_ShouldMatchInvalid_WhenInvalidReturned()
    {
        Assert.Equal(TooShort.Code, Describe(new Invalid(TooShort)));
    }
    
    [Fact]
    public void Switch_ShouldMatchInvalid_WhenViolationReturned()
    {
        Assert.Equal(TooShort.Code, Describe(TooShort));
    }
    
    private static Validated<string> CreateName(string value)
    {
        var invalid = new Invalid();
        if (value.Length < 3) invalid.Add(TooShort);
        if (value.Contains('!')) invalid.Add(new Violation("Name.InvalidCharacter", "The name contains an invalid character"));
        if (invalid.HasViolations) return invalid;
        return value;
    }
    
    [Fact]
    public void Conversion_ShouldContainAllViolations_WhenMultipleRulesAreViolated()
    {
        var invalid = Assert.IsType<Invalid>(CreateName("!").Value);
        Assert.Equal(2, invalid.Violations.Count);
    }
    
    [Fact]
    public void Conversion_ShouldKeepValue_WhenNoRuleIsViolated()
    {
        Assert.Equal("Dresden", CreateName("Dresden").GetValueOrThrow());
    }
    
    [Fact]
    public void Conversion_ShouldThrowInvalidOperationException_WhenInvalidContainsNoViolations()
    {
        Assert.Throws<InvalidOperationException>(() =>
        {
            Validated<string> result = new Invalid();
            return result;
        });
    }
    
    [Fact]
    public void Conversion_ShouldKeepValue_WhenValueIsAnInterface()
    {
        IReadOnlyList<int> values = [1, 2];
        Validated<IReadOnlyList<int>> result = values;
        Assert.Same(values, result.GetValueOrThrow());
    }
    
    [Fact]
    public void GetValueOrThrow_ShouldReturnValue_WhenValid()
    {
        Validated<int> result = 5;
        Assert.Equal(5, result.GetValueOrThrow());
    }
    
    [Fact]
    public void GetValueOrThrow_ShouldThrowWithCodes_WhenInvalid()
    {
        Validated<int> result = TooShort;
        var exception = Assert.Throws<InvalidOperationException>(() => result.GetValueOrThrow());
        Assert.Contains(TooShort.Code, exception.Message);
    }
    
    [Fact]
    public void GetValueOrThrow_ShouldThrow_WhenNotInitialized()
    {
        Validated<int> result = default;
        Assert.Throws<InvalidOperationException>(() => result.GetValueOrThrow());
    }
}