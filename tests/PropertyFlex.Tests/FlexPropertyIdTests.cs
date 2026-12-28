namespace PropertyFlex.Tests;

public class FlexPropertyIdTests
{
    [Fact]
    public void IdDefaultsToZero()
    {
        var property = new FlexProperty<int> { Name = "First" };
        Assert.Equal(0, property.Id);
    }

    [Fact]
    public void NameLookupIgnoresSparseAndChangedIds()
    {
        var low = new FlexProperty<int> { Name = "First", Id = 0 };
        var high = new FlexProperty<int> { Name = "Second", Id = int.MaxValue };
        var registry = TestRegistry.Create(low, high);
        Flex row = new FivePropertyClass<int, int, int, int, int>(1, 2, 3, 4, 5, registry);

        Assert.Equal(2, row.GetValue(high));
        Assert.Equal(1, row.GetValue(low));
        Assert.Equal(2, row.GetValue(high with { Id = 300 }));
    }

    [Fact]
    public void AccessLeavesRecordEqualityAndHashingUnchanged()
    {
        var property = new FlexProperty<int> { Name = "First", Id = 10 };
        var equal = property with { };
        var hash = property.GetHashCode();
        var registry = TestRegistry.Create(property);
        Flex row = new FivePropertyClass<int, int, int, int, int>(1, 2, 3, 4, 5, registry);

        Assert.Equal(1, row.GetValue(property));
        Assert.Equal(hash, property.GetHashCode());
        Assert.Equal(equal, property);
        Assert.NotEqual(property with { Id = 11 }, property);
    }
}
