using CleanDomainValidation.Application;

namespace Tests.ApplicationTests;

public class PackageTests
{
    [Fact]
    public void Package_ShouldNotReferenceAspNetCore()
    {
        var references = typeof(Request<>).Assembly.GetReferencedAssemblies().Select(assembly => assembly.Name!);
        Assert.DoesNotContain(references, name => name.StartsWith("Microsoft.AspNetCore"));
    }
}