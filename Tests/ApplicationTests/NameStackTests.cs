using CleanDomainValidation.Application;

namespace Tests.ApplicationTests;

public class NameStackTests
{
    private static NameStack Create(string prefix, params string[] names)
    {
        var nameStack = new NameStack(prefix);
        foreach (var name in names) nameStack.PushProperty(name);
        return nameStack;
    }
    
    [Fact]
    public void Pop_ShouldReturnAndRemoveLastName_WhenMultipleNamesPushed()
    {
        var nameStack = Create("", "One", "Two");
        Assert.Equal(new PropertyNameEntry("Two"), nameStack.Pop());
        Assert.Equal("One", nameStack.CurrentName);
        Assert.Equal(1, nameStack.Depth);
    }
    
    [Fact]
    public void MissingErrorCode_ShouldThrowInvalidOperationException_WhenStackIsEmpty()
    {
        Assert.Throws<InvalidOperationException>(() => Create("Prefix").MissingErrorCode);
    }
    
    [Fact]
    public void MissingErrorMessage_ShouldThrowInvalidOperationException_WhenStackIsEmpty()
    {
        Assert.Throws<InvalidOperationException>(() => Create("Prefix").MissingErrorMessage);
    }
    
    [Theory]
    [InlineData("", "Main", null, "Main.Missing")]
    [InlineData("", "Main", "Second", "Main.Second.Missing")]
    [InlineData("Prefix", "Main", null, "Prefix.Main.Missing")]
    [InlineData("Prefix.Method", "Main", "Second", "Prefix.Method.Main.Second.Missing")]
    public void MissingErrorCode_ShouldContainWholePath_WhenNamesPushed(string prefix, string first, string? second, string expected)
    {
        var nameStack = second is null ? Create(prefix, first) : Create(prefix, first, second);
        Assert.Equal(expected, nameStack.MissingErrorCode);
    }
    
    [Fact]
    public void MissingErrorCode_ShouldContainIndex_WhenPropertyIsInsideList()
    {
        var nameStack = Create("Users", "Phones");
        nameStack.PushIndex(2);
        nameStack.PushProperty("Number");
        Assert.Equal("Users.Phones[2].Number.Missing", nameStack.MissingErrorCode);
    }
    
    [Fact]
    public void MissingErrorMessage_ShouldOnlyContainLastName_WhenPropertyIsNested()
    {
        Assert.Equal(
            "Property \"Second\" is required but missing or null in the request.",
            Create("Prefix", "Main", "Second").MissingErrorMessage);
    }
    
    [Fact]
    public void CreateInvalidTypeError_ShouldContainListName_WhenListElementIsWrong()
    {
        var nameStack = Create("Users", "Ratings");
        nameStack.PushIndex(1);
        var violation = nameStack.CreateInvalidTypeError("is wrong.");
        Assert.Equal("Users.Ratings[1].InvalidType", violation.Code);
        Assert.Equal("Property \"Ratings[1]\" is wrong.", violation.Message);
    }
}