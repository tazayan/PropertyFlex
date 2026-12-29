using IntRow = FlexLib.FivePropertyClass<int, int, int, int, int>;

namespace PropertyFlex.Tests;

public class FlexAccessTests
{
    [Fact]
    public void WarmReadsAndWritesAllocateNothingEvenWhenSwitchingRegistries()
    {
        var property = new FlexProperty<int> { Name = "First", Id = 5 };
        var names = TestRegistry.Create(property);
        var otherRegistry = TestRegistry.Create(property);
        Flex left = new IntRow(1, 2, 3, 4, 5, names);
        Flex right = new IntRow(6, 7, 8, 9, 10, otherRegistry);
        left.SetValue(property, left.GetValue(property));
        right.SetValue(property, right.GetValue(property));

        long start = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 1024; i++)
        {
            left.SetValue(property, left.GetValue(property) + 1);
            right.SetValue(property, right.GetValue(property) + 1);
        }
        long allocated = GC.GetAllocatedBytesForCurrentThread() - start;

        Assert.Equal(0, allocated);
        Assert.Equal(1025, left.GetValue(property));
        Assert.Equal(1030, right.GetValue(property));
    }

    [Fact]
    public void GetAndSetUseTheCurrentRowAndPreserveFieldTypes()
    {
        var number = new FlexProperty<int> { Name = "Number" };
        var price = new FlexProperty<double> { Name = "Price" };
        var label = new FlexProperty<string?> { Name = "Label" };
        var id = new FlexProperty<Guid> { Name = "Id" };
        var total = new FlexProperty<long> { Name = "Total" };
        var registry = FlexPropertyRegistry.Builder.AddProperty(number).AddProperty(price)
            .AddProperty(label).AddProperty(id).AddProperty(total).Build();
        Flex row = new FivePropertyClass<int, double, string?, Guid, long>(1, 2.5, null, Guid.Empty, 5, registry);
        Flex other = new FivePropertyClass<int, double, string?, Guid, long>(2, 3.5, "other", Guid.Empty, 6, registry);

        Assert.Equal(1, row.GetValue(number));
        Assert.Equal(3.5, other.GetValue(price));
        Assert.Null(row.GetValue(label));
        Assert.Equal(Guid.Empty, other.GetValue(id));
        Assert.Equal(5, row.GetValue(total));

        var newId = Guid.NewGuid();
        Assert.Equal(42, row.SetValue(number, 42));
        row.SetValue(price, 1.25);
        row.SetValue(label, "new");
        row.SetValue(id, newId);
        row.SetValue(total, long.MaxValue);

        Assert.Equal(42, row.GetValue(number));
        Assert.Equal(1.25, row.GetValue(price));
        Assert.Equal("new", row.GetValue(label));
        Assert.Equal(newId, row.GetValue(id));
        Assert.Equal(long.MaxValue, row.GetValue(total));
        Assert.Equal(2, other.GetValue(number));
        Assert.Equal("other", other.GetValue(label));
        Assert.Equal(Guid.Empty, other.GetValue(id));
    }

    [Fact]
    public void SameDefinitionResolvesToDifferentSlotsAcrossRegistries()
    {
        var first = new FlexProperty<int> { Name = "First", Id = FlexPropertyIdGenerator.Instance().Next() };
        var second = new FlexProperty<int> { Name = "Second", Id = FlexPropertyIdGenerator.Instance().Next() };
        var names = TestRegistry.Create(first, second);
        var otherRegistry = TestRegistry.Create(second, first);
        Flex left = new IntRow(1, 2, 3, 4, 5, names);
        Flex right = new IntRow(6, 7, 8, 9, 10, otherRegistry);

        left.SetValue(first, 11);
        right.SetValue(first, 22);
        Assert.Equal(2, left.GetValue(second));
        Assert.Equal(6, right.GetValue(second));

        Parallel.For(0, 1000, i =>
        {
            if ((i & 1) == 0)
            {
                Assert.Equal(11, left.GetValue(first));
            }
            else
            {
                Assert.Equal(22, right.GetValue(first));
            }
        });
    }

    [Fact]
    public void CopiesUseTheirOwnLookupKeyAndRejectMissingOrMistypedProperties()
    {
        var first = new FlexProperty<int> { Name = "First", Id = FlexPropertyIdGenerator.Instance().Next() };
        var second = new FlexProperty<int> { Name = "Second", Id = FlexPropertyIdGenerator.Instance().Next() };
        var registry = TestRegistry.Create(first, second);
        Flex row = new IntRow(1, 2, 3, 4, 5, registry);

        Assert.Equal(1, row.GetValue(first));
        var equal = first with { Name = new string(first.Name.ToCharArray()) };
        Assert.Equal(1, row.GetValue(equal));
        row.SetValue(equal, 10);
        Assert.Equal(10, row.GetValue(first));
        row.SetValue(first, 1);
        Assert.Equal(1, row.GetValue(first with { Id = second.Id }));
        var copy = first with { Name = "sECOND" };
        Assert.Equal(2, row.GetValue(copy));
        var missing = first with { Name = "Missing", Id = 999 };
        var wrongType = new FlexProperty<long> { Name = first.Name, Id = first.Id };
        Assert.Throws<ArgumentException>(() => row.GetValue(missing));
        Assert.Throws<ArgumentException>(() => row.SetValue(missing, 10));
        Assert.Throws<ArgumentException>(() => row.GetValue(wrongType));
        Assert.Throws<ArgumentException>(() => row.SetValue(wrongType, 10L));
        Assert.Equal(1, row.GetValue(first));
    }

    [Fact]
    public void IncorrectLayoutIsRejectedBeforeAnyFieldCanBeAccessed()
    {
        var property = new FlexProperty<string> { Name = "First" };
        var registry = TestRegistry.Create(property);
        Assert.Throws<InvalidCastException>(() => new IntRow(1, 2, 3, 4, 5, registry));
        Assert.Throws<InvalidCastException>(() =>
            new FivePropertyClass<object, int, int, int, int>("first", 2, 3, 4, 5, registry));
    }

    [Fact]
    public void ACompatibleReferenceTypeCannotBeUsedToWriteTheWrongType()
    {
        var property = new FlexProperty<string> { Name = "First", Id = FlexPropertyIdGenerator.Instance().Next() };
        var registry = TestRegistry.Create(property);
        Flex row = new FivePropertyClass<string, int, int, int, int>("original", 2, 3, 4, 5, registry);
        var wrong = new FlexProperty<object> { Name = "First", Id = FlexPropertyIdGenerator.Instance().Next() };
        Assert.Throws<ArgumentException>(() => row.SetValue(wrong, new object()));
        Assert.Throws<ArgumentException>(() => row.GetValue(wrong));
        Assert.Equal("original", row.GetValue(property));
    }

    [Fact]
    public void DuplicateIdsCannotSelectAnotherField()
    {
        var first = new FlexProperty<int> { Name = "First", Id = FlexPropertyIdGenerator.Instance().Next() };
        var second = new FlexProperty<int> { Name = "Second", Id = FlexPropertyIdGenerator.Instance().Next() };
        var registry = TestRegistry.Create(first, second);
        Flex row = new IntRow(1, 2, 3, 4, 5, registry);

        row.SetValue(first, 42);
        row.SetValue(second, 13);
        Assert.Equal(42, row.GetValue(first));
        Assert.Equal(13, row.GetValue(second));
        Assert.Equal(42, row.GetValue(first with { Id = -1 }));
        Assert.Throws<ArgumentException>(() => row.SetValue(first with { Name = "Absent" }, 99));
        Assert.Equal(13, row.GetValue(second));
    }

    [Fact]
    public void NameOnlyAccessChecksCaseTypeAndMembership()
    {
        var age = new FlexProperty<int> { Name = "Age" };
        var registry = TestRegistry.Create(age);
        Flex row = new IntRow(1, 2, 3, 4, 5, registry);

        Assert.Equal(42, row.GetValue(new FlexProperty<int> { Name = "age" }));
        Assert.Equal(42, row.GetValue(age));
    }

    private readonly record struct Payload(object Tag, decimal Amount);

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void FieldsSurviveCompactionAndReferenceWrites(bool useSecondBuilder)
    {
        var small = new FlexProperty<byte> { Name = "Small", Id = 1 };
        var label = new FlexProperty<string> { Name = "Label", Id = 2 };
        var payload = new FlexProperty<Payload> { Name = "Payload", Id = 3 };
        var optional = new FlexProperty<int?> { Name = "Optional", Id = 4 };
        var amount = new FlexProperty<decimal> { Name = "Amount", Id = 5 };
        var registry = FlexPropertyRegistry.Builder.AddProperty(small).AddProperty(label).AddProperty(payload)
                .AddProperty(optional).AddProperty(amount).Build();
        Flex row = new FivePropertyClass<byte, string, Payload, int?, decimal>(
            11, "before", default, null, 17m, registry);

        GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true, compacting: true);
        var tag = new object();
        row.SetValue(payload, new Payload(tag, 123m));
        row.SetValue(label, new string('a', 12));
        row.SetValue(optional, (int?)123);
        GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true, compacting: true);

        Assert.Equal((byte)11, row.GetValue(small));
        Assert.Equal("aaaaaaaaaaaa", row.GetValue(label));
        Assert.Same(tag, row.GetValue(payload).Tag);
        Assert.Equal(123, row.GetValue(optional));
        Assert.Equal(17m, row.GetValue(amount));
    }
}
