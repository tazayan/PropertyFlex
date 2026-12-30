using System.Runtime.CompilerServices;

namespace FlexLib;

public delegate void GetFieldOffsetHandler(in Span<(uint index, nint offset)> buffer, FlexPropertyRegistry registry);

public abstract class Flex : IFlex, IFlexPropertyComparable, IFlexPropertyEquatable, IFlexPropertyMatchable
{
    private readonly nint[] registryPropertiesMap;

    public Flex(FlexPropertyRegistry registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        // The closed generic type fixes the concrete layout and the GC map for every field.
        if (GetType() != registry.ModelType)
        {
            throw new InvalidCastException("The registry and the row have different storage layouts.");
        }
        //From this point on we don't need the registry, this array is all what we need and even registry can be GCed.
        this.registryPropertiesMap = registry.propertiesMap;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public T GetValue<T>(FlexProperty<T> flexProperty)
    {
        return FieldAt<T>(GetOffset<T>(flexProperty.Id.Value));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public T SetValue<T>(FlexProperty<T> flexProperty, T value)
    {
        FieldAt<T>(GetOffset<T>(flexProperty.Id.Value)) = value;
        return value;
    }

    public bool MatchesBy<T>(FlexProperty<T> flexProperty, T value)
    {
        return false;
    }

    FlexValueView IFlex.GetValue(IFlexProperty flexProperty)
    {
        return default;
    }

    void IFlex.SetValue(IFlexProperty flexProperty, FlexValueContainer value)
    {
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

    public string? ToStringBy(IFlexProperty flexProperty)
    {
        IFlexPropertyIdentity? pId = flexProperty as IFlexPropertyIdentity;
        if(pId != null)
        {
            return this.ToStringBy(pId.Id);
        }

        return null;
    }

    private protected abstract string? ToStringBy(FlexPropertyId propertyId);

    // Generated models pass a field of this same instance, with T inferred from that field.
    private protected nint CalculateFieldOffset<T>(ref T field)
    {
        ref byte origin = ref Unsafe.As<nint[], byte>(ref Unsafe.AsRef(in registryPropertiesMap));
        return Unsafe.ByteOffset(ref origin, ref Unsafe.As<T, byte>(ref field));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private nint GetOffset<T>(uint propertyId)
    {
        nint offset = registryPropertiesMap[propertyId];

        if (offset != 0)
            return offset;

        throw new ArgumentException("Property not found.");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private ref T FieldAt<T>(nint offset)
    {
        ref byte origin = ref Unsafe.As<nint[], byte>(ref Unsafe.AsRef(in registryPropertiesMap));
        return ref Unsafe.As<byte, T>(ref Unsafe.AddByteOffset(ref origin, offset));
    }
}
