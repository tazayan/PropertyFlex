namespace FlexLib;

/// <summary>
/// The view that represent unmaterialized vale of <see cref="Flex"/> property
/// </summary>
public readonly struct FlexValueView : IEquatable<FlexValueView>, IComparable<FlexValueView>
{
    private readonly Flex flex;
    private readonly IFlexProperty property;

    public FlexValueView(Flex flex, IFlexProperty property)
    {
        this.flex = flex;
        this.property = property;
    }

    public readonly int CompareTo(FlexValueView other)
    {
        if (!this.property.Equals(other.property))
        {
            //The properties are different, so we cannot compare the values.
            //But we can change this behaviour later for example if properties have some common base type or something like that.
            throw new InvalidOperationException("Cannot compare values of different flex properties.");
        }

        return this.flex.CompareBy(this.property, other.flex);
    }

    public readonly bool Equals(FlexValueView other)
    {
        if (!ReferenceEquals(this.property, other.property))
        {
            return false;
        }

        if (ReferenceEquals(this.flex, other.flex))
        {
            return true;
        }

        return this.flex.EqualsBy(this.property, other.flex);
    }

    public override readonly int GetHashCode()
    {
        return this.flex.HashCodeBy(this.property);
    }

    public override readonly string ToString()
    {
        return this.flex.ToStringBy(this.property) ?? string.Empty;
    }

    public override bool Equals(object? obj)
    {
        if (obj is FlexValueView other)
        {
            return this.flex.EqualsBy(this.property, other.flex);
        }

        return false;
    }

    public static bool operator ==(FlexValueView left, FlexValueView right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(FlexValueView left, FlexValueView right)
    {
        return !left.Equals(right);
    }

    public static bool operator <(FlexValueView left, FlexValueView right)
    {
        return left.CompareTo(right) < 0;
    }

    public static bool operator <=(FlexValueView left, FlexValueView right)
    {
        return left.CompareTo(right) <= 0;
    }

    public static bool operator >(FlexValueView left, FlexValueView right)
    {
        return left.CompareTo(right) > 0;
    }

    public static bool operator >=(FlexValueView left, FlexValueView right)
    {
        return left.CompareTo(right) >= 0;
    }
}
