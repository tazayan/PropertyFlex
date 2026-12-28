namespace FlexLib;

public sealed record class FlexProperty<T> : IFlexProperty
{
    public FlexProperty() { }

    // A 'with' expression can change the name or ID and must resolve again.
    private FlexProperty(FlexProperty<T> other)
    {
        Id = other.Id;
        Name = other.Name;
        ValueComparer = other.ValueComparer;
        IsReadOnly = other.IsReadOnly;
    }

    public Type Type => typeof(T);

    public int Id { get; init; }

    public required string Name { get; init; }

    public ValueComparer? ValueComparer { get; init; }

    public bool IsReadOnly { get; init; }

    public bool Equals(FlexProperty<T>? other) =>
        ReferenceEquals(this, other) ||
        (other is not null && Id == other.Id && Name == other.Name &&
         ValueComparer == other.ValueComparer && IsReadOnly == other.IsReadOnly);

    public override int GetHashCode() => HashCode.Combine(Id, Name, ValueComparer, IsReadOnly);

    public bool Equals(IFlexProperty other) => Equals(other as FlexProperty<T>);
}
