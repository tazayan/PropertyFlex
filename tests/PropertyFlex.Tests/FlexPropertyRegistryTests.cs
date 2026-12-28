namespace PropertyFlex.Tests;

public class FlexPropertyRegistryTests
{
    private readonly FlexProperty<int> first = new() { Name = "First", Id = 41 };
    private readonly FlexProperty<string> second = new() { Name = "Second", Id = 5 };

    [Fact]
    public void BuilderRejectsEmptyRegistry() =>
        Assert.Throws<ArgumentException>(() => FlexPropertyRegistry.Builder.Build());

    [Fact]
    public void BuilderRejectsNullProperty() =>
        Assert.Throws<ArgumentNullException>(() => FlexPropertyRegistry.Builder.AddProperty<int>(null!).Build());

    [Fact]
    public void BuilderRejectsEmptyName() =>
        Assert.Throws<ArgumentException>(() => FlexPropertyRegistry.Builder.AddProperty(first with { Name = " " }).Build());

    [Fact]
    public void BuilderRejectsDuplicateNamesEvenWithDifferentTypes()
    {
        Assert.Throws<ArgumentException>(() => TestRegistry.Create(first, second with { Name = first.Name }));
    }

    [Fact]
    public void BuilderRejectsNamesDifferingOnlyInCase()
    {
        Assert.Throws<ArgumentException>(() =>
            TestRegistry.Create(first, second with { Name = "fIRST" }));
    }

    [Fact]
    public void SecondBuilderAlsoAllowsDuplicateIds()
    {
        var registry = TestRegistry.Create(first, second with { Id = first.Id });
        Assert.Equal(5, registry.Count);
        Assert.Contains(first, registry);
        Assert.Equal(5, registry.Select(p => p.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count());
    }

    [Fact]
    public void NameRegistryAllowsUnspecifiedIds()
    {
        var registry = TestRegistry.Create(first with { Id = 0 }, second with { Id = 0 });
        Assert.Equal(5, registry.Count);
    }
}
