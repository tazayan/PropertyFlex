using System.Runtime.CompilerServices;

namespace FlexLib;

public readonly struct PrimitiveValueStore : IEquatable<PrimitiveValueStore>, IComparable<PrimitiveValueStore>
{
    private readonly long Lower64Bits;
    private readonly long Higher64Bits;
    private readonly PrimitiveValueType type;

    public PrimitiveValueType Type => this.type;

    public PrimitiveValueStore(long lower64Bits, long higher64Bits, PrimitiveValueType type)
    {
        this.Lower64Bits = lower64Bits;
        this.Higher64Bits = higher64Bits;
        this.type = type;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PrimitiveValueStore FromDecimal(decimal value)
    {
        (long low, long high) = Unsafe.As<decimal, (long, long)>(ref value);

        return new PrimitiveValueStore(low, high, PrimitiveValueType.DecimalNumber);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PrimitiveValueStore FromGuid(Guid value)
    {
        (long low, long high) = Unsafe.As<Guid, (long, long)>(ref value);
        return new PrimitiveValueStore(low, high, PrimitiveValueType.GuidValue);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PrimitiveValueStore FromDateTimeOffset(DateTimeOffset value)
    {
        return new PrimitiveValueStore(value.UtcTicks, value.Offset.Ticks, PrimitiveValueType.DateTimeOffsetValue);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PrimitiveValueStore FromDouble(double value)
    {
        long low = Unsafe.As<double, long>(ref value);
        return new PrimitiveValueStore(low, 0L, PrimitiveValueType.DoubleNumber);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PrimitiveValueStore FromLong(long value)
    {
        return new PrimitiveValueStore(value, 0L, PrimitiveValueType.LongNumber);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PrimitiveValueStore FromUlong(ulong value)
    {
        return new PrimitiveValueStore((long)value, 0L, PrimitiveValueType.ULongNumber);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PrimitiveValueStore FromDateTime(DateTime value)
    {
        return new PrimitiveValueStore(value.Ticks, 0L, PrimitiveValueType.DateTimeValue);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PrimitiveValueStore FromDateOnly(DateOnly value)
    {
        return new PrimitiveValueStore(value.DayNumber, 0L, PrimitiveValueType.DateOnlyValue);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PrimitiveValueStore FromTimeOnly(TimeOnly value)
    {
        return new PrimitiveValueStore(value.Ticks, 0L, PrimitiveValueType.TimeOnlyValue);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PrimitiveValueStore FromTimeSpan(TimeSpan value)
    {
        return new PrimitiveValueStore(value.Ticks, 0L, PrimitiveValueType.TimeSpanValue);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PrimitiveValueStore FromFloat(float value)
    {
        return new PrimitiveValueStore(Unsafe.As<float, int>(ref value), 0L, PrimitiveValueType.FloatNumber);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PrimitiveValueStore FromInt(int value)
    {
        return new PrimitiveValueStore(value, 0L, PrimitiveValueType.IntNumber);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PrimitiveValueStore FromUInt(uint value)
    {
        return new PrimitiveValueStore(value, 0L, PrimitiveValueType.UIntNumber);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PrimitiveValueStore FromShort(short value)
    {
        return new PrimitiveValueStore(value, 0L, PrimitiveValueType.ShortNumber);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PrimitiveValueStore FromUShort(ushort value)
    {
        return new PrimitiveValueStore(value, 0L, PrimitiveValueType.UShortNumber);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PrimitiveValueStore FromByte(byte value)
    {
        return new PrimitiveValueStore(value, 0L, PrimitiveValueType.ByteNumber);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PrimitiveValueStore FromSByte(sbyte value)
    {
        return new PrimitiveValueStore(value, 0L, PrimitiveValueType.SByteNumber);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PrimitiveValueStore FromChar(char value)
    {
        return new PrimitiveValueStore(value, 0L, PrimitiveValueType.CharValue);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static PrimitiveValueStore FromBool(bool value)
    {
        return new PrimitiveValueStore(value ? 1L : 0L, 0L, PrimitiveValueType.BooleanValue);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public decimal ToDecimal()
    {
        (long low, long high) tuple = (this.Lower64Bits, this.Higher64Bits);
        return Unsafe.As<(long, long), decimal>(ref tuple);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Guid ToGuid()
    {
        (long low, long high) tuple = (this.Lower64Bits, this.Higher64Bits);
        return Unsafe.As<(long, long), Guid>(ref tuple);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public DateTimeOffset ToDateTimeOffset()
    {
        return new DateTimeOffset(this.Lower64Bits, new TimeSpan(this.Higher64Bits));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public double ToDouble()
    {
        long low = this.Lower64Bits;
        return Unsafe.As<long, double>(ref low);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public long ToLong()
    {
        return this.Lower64Bits;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ulong ToULong()
    {
        return (ulong)this.Lower64Bits;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public DateTime ToDateTime()
    {
        return new DateTime(this.Lower64Bits);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public DateOnly ToDateOnly()
    {
        return DateOnly.FromDayNumber((int)this.Lower64Bits);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public TimeOnly ToTimeOnly()
    {
        return new TimeOnly(this.Lower64Bits);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public TimeSpan ToTimeSpan()
    {
        return new TimeSpan(this.Lower64Bits);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public float ToFloat()
    {
        int low = (int)this.Lower64Bits;
        return Unsafe.As<int, float>(ref low);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int ToInt()
    {
        return (int)this.Lower64Bits;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public uint ToUInt()
    {
        return (uint)this.Lower64Bits;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public short ToShort()
    {
        return (short)this.Lower64Bits;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ushort ToUShort()
    {
        return (ushort)this.Lower64Bits;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public byte ToByte()
    {
        return (byte)this.Lower64Bits;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public sbyte ToSByte()
    {
        return (sbyte)this.Lower64Bits;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public char ToChar()
    {
        return (char)this.Lower64Bits;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool ToBool()
    {
        return this.Lower64Bits != 0;
    }

    public override int GetHashCode()
    {
        return this.type switch
        {
            PrimitiveValueType.DecimalNumber => ToDecimal().GetHashCode(),
            PrimitiveValueType.GuidValue => ToGuid().GetHashCode(),
            PrimitiveValueType.DateTimeOffsetValue => ToDateTimeOffset().GetHashCode(),
            PrimitiveValueType.DoubleNumber => ToDouble().GetHashCode(),
            PrimitiveValueType.LongNumber => ToLong().GetHashCode(),
            PrimitiveValueType.ULongNumber => ToULong().GetHashCode(),
            PrimitiveValueType.DateTimeValue => ToDateTime().GetHashCode(),
            PrimitiveValueType.DateOnlyValue => ToDateOnly().GetHashCode(),
            PrimitiveValueType.TimeOnlyValue => ToTimeOnly().GetHashCode(),
            PrimitiveValueType.TimeSpanValue => ToTimeSpan().GetHashCode(),
            PrimitiveValueType.FloatNumber => ToFloat().GetHashCode(),
            PrimitiveValueType.IntNumber => ToInt().GetHashCode(),
            PrimitiveValueType.UIntNumber => ToUInt().GetHashCode(),
            PrimitiveValueType.ShortNumber => ToShort().GetHashCode(),
            PrimitiveValueType.UShortNumber => ToUShort().GetHashCode(),
            PrimitiveValueType.ByteNumber => ToByte().GetHashCode(),
            PrimitiveValueType.SByteNumber => ToSByte().GetHashCode(),
            PrimitiveValueType.CharValue => ToChar().GetHashCode(),
            PrimitiveValueType.BooleanValue => ToBool().GetHashCode(),
            _ => throw new NotImplementedException()
        };
    }

    public override bool Equals(object? obj)
    {
        return obj is PrimitiveValueStore other && Equals(other);
    }

    public override string ToString()
    {
        return this.type switch
        {
            PrimitiveValueType.DecimalNumber => ToDecimal().ToString(),
            PrimitiveValueType.GuidValue => ToGuid().ToString(),
            PrimitiveValueType.DateTimeOffsetValue => ToDateTimeOffset().ToString(),
            PrimitiveValueType.DoubleNumber => ToDouble().ToString(),
            PrimitiveValueType.LongNumber => ToLong().ToString(),
            PrimitiveValueType.ULongNumber => ToULong().ToString(),
            PrimitiveValueType.DateTimeValue => ToDateTime().ToString(),
            PrimitiveValueType.DateOnlyValue => ToDateOnly().ToString(),
            PrimitiveValueType.TimeOnlyValue => ToTimeOnly().ToString(),
            PrimitiveValueType.TimeSpanValue => ToTimeSpan().ToString(),
            PrimitiveValueType.FloatNumber => ToFloat().ToString(),
            PrimitiveValueType.IntNumber => ToInt().ToString(),
            PrimitiveValueType.UIntNumber => ToUInt().ToString(),
            PrimitiveValueType.ShortNumber => ToShort().ToString(),
            PrimitiveValueType.UShortNumber => ToUShort().ToString(),
            PrimitiveValueType.ByteNumber => ToByte().ToString(),
            PrimitiveValueType.SByteNumber => ToSByte().ToString(),
            PrimitiveValueType.CharValue => ToChar().ToString(),
            PrimitiveValueType.BooleanValue => ToBool().ToString(),
            _ => throw new NotImplementedException()
        };
    }

    public bool Equals(PrimitiveValueStore other)
    {
        return this == other;
    }

    public bool ValuesEqual(PrimitiveValueStore other)
    {
        return ValueEqualityHelpers.ValuesEqual(in this, in other);
    }

    public int ValuesCompare(PrimitiveValueStore other)
    {
        return ValueEqualityHelpers.ValuesCompare(in this, in other);
    }

    public int CompareTo(PrimitiveValueStore other)
    {
#pragma warning disable IDE0046 // Convert to conditional expression
        if (this.type != other.type)
        {
            /// Different types have the same order if you need a reperesented value comparison please use <see cref="ValuesCompare(PrimitiveValueStore)"/>
            return 0;
        }
#pragma warning restore IDE0046 // Convert to conditional expression

        return this.type switch
        {
            PrimitiveValueType.DecimalNumber => ToDecimal().CompareTo(other.ToDecimal()),
            PrimitiveValueType.GuidValue => ToGuid().CompareTo(other.ToGuid()),
            PrimitiveValueType.DateTimeOffsetValue => ToDateTimeOffset().CompareTo(other.ToDateTimeOffset()),
            PrimitiveValueType.DoubleNumber => ToDouble().CompareTo(other.ToDouble()),
            PrimitiveValueType.LongNumber => ToLong().CompareTo(other.ToLong()),
            PrimitiveValueType.ULongNumber => ToULong().CompareTo(other.ToULong()),
            PrimitiveValueType.DateTimeValue => ToDateTime().CompareTo(other.ToDateTime()),
            PrimitiveValueType.DateOnlyValue => ToDateOnly().CompareTo(other.ToDateOnly()),
            PrimitiveValueType.TimeOnlyValue => ToTimeOnly().CompareTo(other.ToTimeOnly()),
            PrimitiveValueType.TimeSpanValue => ToTimeSpan().CompareTo(other.ToTimeSpan()),
            PrimitiveValueType.FloatNumber => ToFloat().CompareTo(other.ToFloat()),
            PrimitiveValueType.IntNumber => ToInt().CompareTo(other.ToInt()),
            PrimitiveValueType.UIntNumber => ToUInt().CompareTo(other.ToUInt()),
            PrimitiveValueType.ShortNumber => ToShort().CompareTo(other.ToShort()),
            PrimitiveValueType.UShortNumber => ToUShort().CompareTo(other.ToUShort()),
            PrimitiveValueType.ByteNumber => ToByte().CompareTo(other.ToByte()),
            PrimitiveValueType.SByteNumber => ToSByte().CompareTo(other.ToSByte()),
            PrimitiveValueType.CharValue => ToChar().CompareTo(other.ToChar()),
            PrimitiveValueType.BooleanValue => ToBool().CompareTo(other.ToBool()),
            _ => throw new NotImplementedException()
        };
    }

    public string ToString(IFormatProvider formatProvider)
    {
        return this.type switch
        {
            PrimitiveValueType.DecimalNumber => ToDecimal().ToString(formatProvider),
            PrimitiveValueType.GuidValue => ToGuid().ToString(),
            PrimitiveValueType.DateTimeOffsetValue => ToDateTimeOffset().ToString(formatProvider),
            PrimitiveValueType.DoubleNumber => ToDouble().ToString(formatProvider),
            PrimitiveValueType.LongNumber => ToLong().ToString(formatProvider),
            PrimitiveValueType.ULongNumber => ToULong().ToString(formatProvider),
            PrimitiveValueType.DateTimeValue => ToDateTime().ToString(formatProvider),
            PrimitiveValueType.DateOnlyValue => ToDateOnly().ToString(formatProvider),
            PrimitiveValueType.TimeOnlyValue => ToTimeOnly().ToString(formatProvider),
            PrimitiveValueType.TimeSpanValue => ToTimeSpan().ToString(),
            PrimitiveValueType.FloatNumber => ToFloat().ToString(formatProvider),
            PrimitiveValueType.IntNumber => ToInt().ToString(formatProvider),
            PrimitiveValueType.UIntNumber => ToUInt().ToString(formatProvider),
            PrimitiveValueType.ShortNumber => ToShort().ToString(formatProvider),
            PrimitiveValueType.UShortNumber => ToUShort().ToString(formatProvider),
            PrimitiveValueType.ByteNumber => ToByte().ToString(formatProvider),
            PrimitiveValueType.SByteNumber => ToSByte().ToString(formatProvider),
            PrimitiveValueType.CharValue => ToChar().ToString(formatProvider),
            PrimitiveValueType.BooleanValue => ToBool().ToString(formatProvider),
            _ => throw new NotImplementedException()
        };
    }

    public static bool operator ==(PrimitiveValueStore left, PrimitiveValueStore right)
    {
        return left.type == right.type
            && left.Lower64Bits == right.Lower64Bits
            && left.Higher64Bits == right.Higher64Bits;
    }

    public static bool operator !=(PrimitiveValueStore left, PrimitiveValueStore right)
    {
        return !(left == right);
    }

    public static bool operator <(PrimitiveValueStore left, PrimitiveValueStore right)
    {
        return left.CompareTo(right) < 0;
    }

    public static bool operator <=(PrimitiveValueStore left, PrimitiveValueStore right)
    {
        return left.CompareTo(right) <= 0;
    }

    public static bool operator >(PrimitiveValueStore left, PrimitiveValueStore right)
    {
        return left.CompareTo(right) > 0;
    }

    public static bool operator >=(PrimitiveValueStore left, PrimitiveValueStore right)
    {
        return left.CompareTo(right) >= 0;
    }
}
