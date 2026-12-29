using System.Runtime.CompilerServices;

namespace FlexLib;

public delegate void GetFieldOffsetHandler(in Span<(uint index, nint offset)> buffer, FlexPropertyRegistry registry);

public abstract class Flex : IFlex, IFlexPropertyComparable, IFlexPropertyEquatable, IFlexPropertyMatchable
{
    private readonly FlexPropertyRegistry registry;

    public Flex(FlexPropertyRegistry registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        // The closed generic type fixes the concrete layout and the GC map for every field.
        if (GetType() != registry.ModelType)
        {
            throw new InvalidCastException("The registry and the row have different storage layouts.");
        }
        this.registry = registry;
    }

    // The registry reference is a stable origin within each row. Only store
    // relative distances, never a pointer or a reference into a sample row.
    private ref byte Origin => ref Unsafe.As<FlexPropertyRegistry, byte>(ref Unsafe.AsRef(in registry));

    // Generated models pass a field of this same instance, with T inferred from that field.
    private protected nint CalculateFieldOffset<T>(ref T field) => Unsafe.ByteOffset(ref Origin, ref Unsafe.As<T, byte>(ref field));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private ref T FieldAt<T>(nint offset) =>
        ref Unsafe.As<byte, T>(ref Unsafe.AddByteOffset(ref Origin, offset));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public T GetValue<T>(FlexProperty<T> flexProperty)
    {
        return FieldAt<T>(registry.GetOffset<T>(flexProperty.Id.Value));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public T SetValue<T>(FlexProperty<T> flexProperty, T value)
    {
        FieldAt<T>(registry.GetOffset<T>(flexProperty.Id.Value)) = value;
        return value;
    }

    public bool MatchesBy<T>(FlexProperty<T> flexProperty, T value)
    {
        return false;
    }

    FlexValueView IFlex.GetValue(IFlexProperty flexProperty)
    {
        //if (!ReferenceEquals(flexProperty.TypeConfiguration, this.registry))
        //{
        //    throw new InvalidOperationException("Property is not definde on the type");
        //}

        //if (flexProperty.ValueGetter != null)
        //{
        //    return flexProperty.ValueGetter(this);
        //}

        //return GetValueRef(flexProperty);

        return default;
    }

    void IFlex.SetValue(IFlexProperty flexProperty, FlexValueContainer value)
    {
        //SetValueFromValueContainer(flexProperty, value);
    }

    public int CompareBy(IFlexProperty flexProperty, IFlex other)
    {
        if(ReferenceEquals(this, other))
        {
            return 0;
        }

        return 1;
    }

    public bool EqualsBy(IFlexProperty flexProperty, IFlex other)
    {
        throw new NotImplementedException();
    }

    public bool MatchesBy(IFlexProperty flexProperty, FlexValueContainer value)
    {
        throw new NotImplementedException();
    }

    public int HashCodeBy(IFlexProperty flexProperty)
    {
        throw new NotImplementedException();
    }

    public string ToStringBy(IFlexProperty flexProperty)
    {
        throw new NotImplementedException();
    }
}
