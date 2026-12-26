namespace FlexLib;

public sealed record class FlexProperty<T> : IFlexProperty
{
    public Type Type { get; } = typeof(T);

    public int Id { get; init; }

    public required string Name { get; init; }

    public ValueComparer? ValueComparer { get; init; }

    public bool IsReadOnly { get; init; }

    public bool Equals(IFlexProperty other)
    {
        throw new NotImplementedException();
    }
}
