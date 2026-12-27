using CleanDomainValidation.Domain;

namespace Tests.DomainTests;

public class InvalidTests
{
    private static Violation TooShort => new("Name.TooShort", "The name is too short");
    private static Violation Forbidden => new("Name.Forbidden", "The name is forbidden");
    
    [Fact]
    public void Constructor_ShouldContainAllViolations_WhenMultipleViolationsPassed()
    {
        List<Violation> expected = [TooShort, Forbidden];
        var invalid = new Invalid(TooShort, Forbidden);
        Assert.Equal(expected, invalid.Violations);
    }
    
    [Fact]
    public void Constructor_ShouldCreateViolation_WhenCodeAndMessagePassed()
    {
        var invalid = new Invalid(TooShort.Code, TooShort.Message);
        Assert.Equal(TooShort, Assert.Single(invalid.Violations));
    }
    
    [Fact]
    public void Constructor_ShouldCopyViolations_WhenSourceIsModifiedAfterwards()
    {
        List<Violation> violations = [TooShort];
        var invalid = new Invalid(violations);
        violations.Add(Forbidden);
        Assert.Equal(TooShort, Assert.Single(invalid.Violations));
    }
    
    [Fact]
    public void HasViolations_ShouldReturnTrue_WhenErrorPassed()
    {
        var invalid = new Invalid(TooShort.Code, TooShort.Message);
        Assert.True(invalid.HasViolations);
    }
    
    [Fact]
    public void HasViolations_ShouldReturnFalse_WhenNothingAdded()
    {
        Assert.False(new Invalid().HasViolations);
    }
    
    [Fact]
    public void Add_ShouldKeepExistingViolations_WhenViolationAdded()
    {
        List<Violation> expected = [TooShort, Forbidden];
        var invalid = new Invalid(TooShort);
        invalid.Add(Forbidden);
        Assert.True(invalid.HasViolations);
        Assert.Equal(expected, invalid.Violations);
    }
    
    [Fact]
    public void Add_ShouldAppendAllViolations_WhenOtherInvalidAdded()
    {
        List<Violation> expected = [TooShort, Forbidden];
        var invalid = new Invalid(TooShort);
        invalid.Add(new Invalid(Forbidden));
        Assert.Equal(expected, invalid.Violations);
    }
    
    [Fact]
    public void Add_ShouldNotLinkInstances_WhenOtherInvalidIsModifiedAfterwards()
    {
        var other = new Invalid(TooShort);
        var invalid = new Invalid();
        invalid.Add(other);
        other.Add(Forbidden);
        Assert.Equal(TooShort, Assert.Single(invalid.Violations));
    }
}