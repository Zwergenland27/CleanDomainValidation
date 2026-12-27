using CleanDomainValidation.Domain;

namespace Tests.DomainTests;

public sealed record NameUnchanged() : DomainError("Station.NameUnchanged", "The station already has this name");
public sealed record StationNotFound(int Id) : DomainError("Station.NotFound", $"Station {Id} does not exist");
public union RenameResult(Success, NameUnchanged);
public union RenameStationResult(string, StationNotFound, NameUnchanged);

public class OperationUnionTests
{
    private static RenameResult Rename(string current, string name)
    {
        if (current == name) return new NameUnchanged();
        return new Success();
    }
    private static RenameStationResult RenameStation(int id, string name)
    {
        if (id != 1) return new StationNotFound(id);
        return Rename("Dresden Hbf", name) switch
        {
            Success => name,
            NameUnchanged error => error
        };
    }

    [Fact]
    public void RenameStation_ShouldReturnValue_WhenOperationSucceeds()
    {
        Assert.True(RenameStation(1, "Leipzig Hbf") is "Leipzig Hbf");
    }
    [Fact]
    public void RenameStation_ShouldReturnOwnError_WhenStationIsUnknown()
    {
        Assert.True(RenameStation(2, "Leipzig Hbf") is StationNotFound { Id: 2 });
    }
    [Fact]
    public void RenameStation_ShouldForwardInnerError_WhenDomainMethodFails()
    {
        Assert.True(RenameStation(1, "Dresden Hbf") is NameUnchanged);
    }
    [Fact]
    public void DomainError_ShouldMatchEveryError_WhenOnlyCodeAndMessageAreNeeded()
    {
        var code = RenameStation(2, "Leipzig Hbf") is DomainError error ? error.Code : null;
        Assert.Equal("Station.NotFound", code);
    }
}