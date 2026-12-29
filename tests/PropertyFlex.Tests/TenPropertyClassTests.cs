using Row = FlexLib.TenPropertyClass<int, double, string, System.Guid, long, float, bool, decimal, System.DateTime, string?>;

namespace PropertyFlex.Tests;

public class TenPropertyClassTests
{
    // Registration order determines field layout. IDs deliberately have a different order.
    private readonly FlexProperty<int> number = new() { Name = "Number", Id = FlexPropertyIdGenerator.Instance().Next() };
    private readonly FlexProperty<double> price = new() { Name = "Price", Id = FlexPropertyIdGenerator.Instance().Next() };
    private readonly FlexProperty<string> label = new() { Name = "Label", Id = FlexPropertyIdGenerator.Instance().Next() };
    private readonly FlexProperty<Guid> id = new() { Name = "Id", Id = FlexPropertyIdGenerator.Instance().Next() };
    private readonly FlexProperty<long> total = new() { Name = "Total", Id = FlexPropertyIdGenerator.Instance().Next() };
    private readonly FlexProperty<float> rating = new() { Name = "Rating", Id = FlexPropertyIdGenerator.Instance().Next() };
    private readonly FlexProperty<bool> active = new() { Name = "Active", Id = FlexPropertyIdGenerator.Instance().Next() };
    private readonly FlexProperty<decimal> amount = new() { Name = "Amount", Id = FlexPropertyIdGenerator.Instance().Next() };
    private readonly FlexProperty<DateTime> date = new() { Name = "Date", Id = FlexPropertyIdGenerator.Instance().Next() };
    private readonly FlexProperty<string?> note = new() { Name = "Note", Id = FlexPropertyIdGenerator.Instance().Next() };

    private FlexPropertyRegistry BuildRegistry() =>
        FlexPropertyRegistry.Builder.AddProperty(number).AddProperty(price).AddProperty(label)
            .AddProperty(id).AddProperty(total).AddProperty(rating).AddProperty(active)
            .AddProperty(amount).AddProperty(date).AddProperty(note).Build();

    [Fact]
    public void AllTenFieldsRoundTripIndependently()
    {
        var registry = BuildRegistry();
        Assert.Equal(typeof(Row), registry.ModelType);
        Assert.Equal(10, registry.Count);

        var originalId = Guid.NewGuid();
        Flex row = new Row(11, 2.5, "third", originalId, long.MaxValue, 6.25f, true,
            8.50m, DateTime.UnixEpoch, null, registry);
        Flex other = new Row(22, 0, "other", Guid.Empty, 0, 0, false, 0, default, "last", registry);

        Assert.Equal(11, row.GetValue(number));
        Assert.Equal(2.5, row.GetValue(price));
        Assert.Equal("third", row.GetValue(label));
        Assert.Equal(originalId, row.GetValue(id));
        Assert.Equal(long.MaxValue, row.GetValue(total));
        Assert.Equal(6.25f, row.GetValue(rating));
        Assert.True(row.GetValue(active));
        Assert.Equal(8.50m, row.GetValue(amount));
        Assert.Equal(DateTime.UnixEpoch, row.GetValue(date));
        Assert.Null(row.GetValue(note));

        var newId = Guid.NewGuid();
        row.SetValue(number, 42);
        row.SetValue(price, -1.25);
        row.SetValue(label, "updated");
        row.SetValue(id, newId);
        row.SetValue(total, long.MinValue);
        row.SetValue(rating, 1.5f);
        row.SetValue(active, false);
        row.SetValue(amount, decimal.MaxValue);
        row.SetValue(date, DateTime.MaxValue);
        row.SetValue(note, "tenth");

        Assert.Equal(42, row.GetValue(number));
        Assert.Equal(-1.25, row.GetValue(price));
        Assert.Equal("updated", row.GetValue(label));
        Assert.Equal(newId, row.GetValue(id));
        Assert.Equal(long.MinValue, row.GetValue(total));
        Assert.Equal(1.5f, row.GetValue(rating));
        Assert.False(row.GetValue(active));
        Assert.Equal(decimal.MaxValue, row.GetValue(amount));
        Assert.Equal(DateTime.MaxValue, row.GetValue(date));
        Assert.Equal("tenth", row.GetValue(note));
        Assert.Equal(22, other.GetValue(number));
        Assert.Equal("other", other.GetValue(label));
        Assert.Equal("last", other.GetValue(note));
    }

    [Theory]
    [InlineData(9)]
    [InlineData(11)]
    public void FieldOffsetBufferMustHaveTenEntries(int length)
    {
        var registry = BuildRegistry();
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            Row.GetFieldOffsets(new (uint, nint)[length].AsSpan(), registry));
    }
}
