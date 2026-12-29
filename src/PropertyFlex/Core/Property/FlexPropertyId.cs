namespace FlexLib;

internal readonly struct FlexPropertyId : IEquatable<FlexPropertyId>, IComparable<FlexPropertyId>
{
    public readonly uint Value;

    internal FlexPropertyId(uint id)
    {
        Value = id;
    }

    public FlexPropertyId()
    {
        Value = 0;
    }

    override public string ToString() => Value.ToString();

    override public int GetHashCode() => Value.GetHashCode();

    override public bool Equals(object? obj) => obj is FlexPropertyId other && Value == other.Value;

    public bool Equals(FlexPropertyId other)
    {
        return Value == other.Value;
    }

    public int CompareTo(FlexPropertyId other)
    {
        return Value.CompareTo(other.Value);
    }

    public static bool operator ==(FlexPropertyId left, FlexPropertyId right) => left.Equals(right);

    public static bool operator !=(FlexPropertyId left, FlexPropertyId right) => !left.Equals(right);

    public static bool operator <(FlexPropertyId left, FlexPropertyId right) => left.Value < right.Value;

    public static bool operator >(FlexPropertyId left, FlexPropertyId right) => left.Value > right.Value;

    public static bool operator <=(FlexPropertyId left, FlexPropertyId right) => left.Value <= right.Value;

    public static bool operator >=(FlexPropertyId left, FlexPropertyId right) => left.Value >= right.Value;
}
