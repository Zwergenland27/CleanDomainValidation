using CleanDomainValidation.Application;
using CleanDomainValidation.Application.Extensions;

namespace Tests.ApplicationTests;

public class MappedValueTests
{
    private sealed record Person(
        string Name, string? Nickname, int Age, int? Height, IEnumerable<int> Scores, IEnumerable<int>? Ratings);
    
    private static RequiredPropertyBuilder<NoParameters, Person> CreateBuilder() =>
        new(new NoParameters(), new NameStack("Test"));
    
    /// <summary>
    /// Nullable warnings are errors in this project, so this only compiles if every value has the right nullability
    /// </summary>
    [Fact]
    public void Get_ShouldKeepNullability_WhenValuesAreClassesStructsOrLists()
    {
        var builder = CreateBuilder();
        var name = builder.Property(p => p.Name).Required().MapValue("Florian");
        var nickname = builder.Property(p => p.Nickname).Optional().MapValue(null);
        var age = builder.Property(p => p.Age).WithDefault(30).MapValue(null);
        var height = builder.Property(p => p.Height).Optional().MapValue(null);
        var scores = builder.ListProperty(p => p.Scores).Required().MapValue(new List<int> { 1 });
        var ratings = builder.ListProperty(p => p.Ratings).Optional().MapValue(null);
        var person = builder.Build(v =>
        {
            string mappedName = v.Get(name);
            string? mappedNickname = v.Get(nickname);
            int mappedAge = v.Get(age);
            int? mappedHeight = v.Get(height);
            IEnumerable<int> mappedScores = v.Get(scores);
            IEnumerable<int>? mappedRatings = v.Get(ratings);
            return new Person(mappedName, mappedNickname, mappedAge, mappedHeight, mappedScores, mappedRatings);
        }).Build().GetValueOrThrow();
        Assert.Equal("Florian", person.Name);
        Assert.Null(person.Nickname);
        Assert.Equal(30, person.Age);
        Assert.Null(person.Height);
        Assert.Equal(1, Assert.Single(person.Scores));
        Assert.Null(person.Ratings);
    }
    
    [Fact]
    public void Get_ShouldBeUsableInNestedLambda_WhenListIsCreated()
    {
        var builder = CreateBuilder();
        var age = builder.Property(p => p.Age).Required().MapValue(2);
        var scores = builder.ListProperty(p => p.Scores).Required().MapValue(new List<int> { 5 });
        var person = builder.Build(v => new Person(
            "", null, 0, null, v.Get(scores).Select(score => score * v.Get(age)), null)).Build().GetValueOrThrow();
        Assert.Equal(10, Assert.Single(person.Scores));
    }
    
    [Fact]
    public void Get_ShouldThrowInvalidOperationException_WhenValueIsFromAnotherBuilder()
    {
        var name = CreateBuilder().Property(p => p.Name).Required().MapValue("Florian");
        var exception = Assert.Throws<InvalidOperationException>(() =>
            CreateBuilder().Build(v => new Person(v.Get(name), null, 0, null, [], null)));
        Assert.Contains("another builder", exception.Message);
    }
}