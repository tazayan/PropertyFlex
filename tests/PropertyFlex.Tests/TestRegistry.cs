namespace PropertyFlex.Tests;

// The current model builder has one five-field layout.
internal static class TestRegistry
{
    internal static FlexPropertyRegistry Create<T>(FlexProperty<T> first) =>
        Create(first, new FlexProperty<int> { Name = "Second", Id = 12 });

    internal static FlexPropertyRegistry Create<T1, T2>(FlexProperty<T1> first, FlexProperty<T2> second)
    {
        var third = new FlexProperty<int> { Name = "Third", Id = 13 };
        var fourth = new FlexProperty<int> { Name = "Fourth", Id = 14 };
        var fifth = new FlexProperty<int> { Name = "Fifth", Id = 15 };
        return FlexPropertyRegistry.Builder.AddProperty(first).AddProperty(second)
                .AddProperty(third).AddProperty(fourth).AddProperty(fifth).Build();
    }
}
