namespace FlexLib;

public sealed class FlexProperty<T> : IFlexPropertyIdentity
{
    /// <summary>
    /// Internal used for fast array access
    /// </summary>
    internal readonly FlexPropertyId Id;

    public FlexProperty(string name)
    {
        // Generate a unique incremental ID for this property based on its name and type
        Id = FlexPropertyIdGenerator.Instance().Next(name, typeof(T));
        Name = name;
    }

    public Type Type { get; } = typeof(T);

    public string Name { get; }

    public ValueComparer? ValueComparer { get; init; }

    public bool IsReadOnly { get; init; }

    FlexPropertyId IFlexPropertyIdentity.Id => Id;

    public override int GetHashCode() => HashCode.Combine(Name, Type);

    bool IFlexPropertyIdentity.Equals(IFlexPropertyIdentity other)
    {
        return ReferenceEquals(this, other) ||
        (other is not null && Id == other.Id);
    }
}
