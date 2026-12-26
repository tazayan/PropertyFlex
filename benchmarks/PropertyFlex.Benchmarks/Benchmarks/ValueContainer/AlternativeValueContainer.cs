using System.Runtime.CompilerServices;

using FlexLib;

namespace PropertyFlex.Benchmarks;

public readonly struct AlternativeValueContainer
{
    private readonly ValueContainerType type;

    private readonly object? ReferenceValue;
    private readonly (long Low, long High, PrimitiveValueType Type) PrimitiveValue;

    public static AlternativeValueContainer FromReference(object? referenceValue)
    {
        return new AlternativeValueContainer(referenceValue, default, ValueContainerType.ReferenceValue);
    }

    public static AlternativeValueContainer FromDecimal(decimal decimalValue)
    {
        (var Low, var High) = Unsafe.As<decimal, (long Low, long High)>(ref decimalValue);
        return new AlternativeValueContainer(null, (Low, High, PrimitiveValueType.DecimalNumber), ValueContainerType.PrimitiveValue);
    }

    public static AlternativeValueContainer FromGuid(Guid guidValue)
    {
        (var Low, var High) = Unsafe.As<Guid, (long Low, long High)>(ref guidValue);
        return new AlternativeValueContainer(null, (Low, High, PrimitiveValueType.GuidValue), ValueContainerType.PrimitiveValue);
    }

    public static AlternativeValueContainer FromDateTimeOffset(DateTimeOffset dateTimeOffsetValue)
    {
        return new AlternativeValueContainer(null, (dateTimeOffsetValue.UtcTicks, dateTimeOffsetValue.Offset.Ticks, PrimitiveValueType.DateTimeOffsetValue), ValueContainerType.PrimitiveValue);
    }

    public static AlternativeValueContainer FromDouble(double doubleValue)
    {
        var Low = Unsafe.As<double, long>(ref doubleValue);
        return new AlternativeValueContainer(null, (Low, 0L, PrimitiveValueType.DoubleNumber), ValueContainerType.PrimitiveValue);
    }

    public static AlternativeValueContainer FromLong(long longValue)
    {
        return new AlternativeValueContainer(null, (longValue, 0L, PrimitiveValueType.LongNumber), ValueContainerType.PrimitiveValue);
    }

    public static AlternativeValueContainer FromULong(ulong ulongValue)
    {
        return new AlternativeValueContainer(null, ((long)ulongValue, 0L, PrimitiveValueType.ULongNumber), ValueContainerType.PrimitiveValue);
    }

    public static AlternativeValueContainer FromDateTime(DateTime dateTimeValue)
    {
        return new AlternativeValueContainer(null, (dateTimeValue.Ticks, 0L, PrimitiveValueType.DateTimeValue), ValueContainerType.PrimitiveValue);
    }

    public static AlternativeValueContainer FromDateOnly(DateOnly dateOnlyValue)
    {
        return new AlternativeValueContainer(null, (dateOnlyValue.DayNumber, 0L, PrimitiveValueType.DateOnlyValue), ValueContainerType.PrimitiveValue);
    }

    public static AlternativeValueContainer FromTimeOnly(TimeOnly timeOnlyValue)
    {
        return new AlternativeValueContainer(null, (timeOnlyValue.Ticks, 0L, PrimitiveValueType.TimeOnlyValue), ValueContainerType.PrimitiveValue);
    }

    public static AlternativeValueContainer FromTimeSpan(TimeSpan timeSpanValue)
    {
        return new AlternativeValueContainer(null, (timeSpanValue.Ticks, 0L, PrimitiveValueType.TimeSpanValue), ValueContainerType.PrimitiveValue);
    }

    public static AlternativeValueContainer FromFloat(float floatValue)
    {
        var value = Unsafe.As<float, int>(ref floatValue);
        return new AlternativeValueContainer(null, (value, 0L, PrimitiveValueType.FloatNumber), ValueContainerType.PrimitiveValue);
    }

    public static AlternativeValueContainer FromInt(int intValue)
    {
        return new AlternativeValueContainer(null, (intValue, 0L, PrimitiveValueType.IntNumber), ValueContainerType.PrimitiveValue);
    }

    public static AlternativeValueContainer FromUInt(uint uintValue)
    {
        return new AlternativeValueContainer(null, (uintValue, 0L, PrimitiveValueType.UIntNumber), ValueContainerType.PrimitiveValue);
    }

    public static AlternativeValueContainer FromShort(short shortValue)
    {
        return new AlternativeValueContainer(null, (shortValue, 0L, PrimitiveValueType.ShortNumber), ValueContainerType.PrimitiveValue);
    }

    public static AlternativeValueContainer FromUShort(ushort ushortValue)
    {
        return new AlternativeValueContainer(null, (ushortValue, 0L, PrimitiveValueType.UShortNumber), ValueContainerType.PrimitiveValue);
    }

    public static AlternativeValueContainer FromByte(byte byteValue)
    {
        return new AlternativeValueContainer(null, (byteValue, 0L, PrimitiveValueType.ByteNumber), ValueContainerType.PrimitiveValue);
    }

    public static AlternativeValueContainer FromSByte(sbyte sbyteValue)
    {
        return new AlternativeValueContainer(null, (sbyteValue, 0L, PrimitiveValueType.SByteNumber), ValueContainerType.PrimitiveValue);
    }

    public static AlternativeValueContainer FromChar(char charValue)
    {
        return new AlternativeValueContainer(null, (charValue, 0L, PrimitiveValueType.CharValue), ValueContainerType.PrimitiveValue);
    }

    public static AlternativeValueContainer FromBool(bool boolValue)
    {
        return new AlternativeValueContainer(null, (boolValue ? 1L : 0L, 0L, PrimitiveValueType.BooleanValue), ValueContainerType.PrimitiveValue);
    }

    private AlternativeValueContainer(object? referenceValue, (long Low, long High, PrimitiveValueType Type) value, ValueContainerType type)
    {
        this.ReferenceValue = referenceValue;
        this.PrimitiveValue = value;
        this.type = type;
    }

    public bool IsValueType => this.type == ValueContainerType.PrimitiveValue;

    public readonly bool Equals(AlternativeValueContainer other)
    {
        return this.type == other.type &&
            this.type switch
            {
                ValueContainerType.PrimitiveValue => this.PrimitiveValue.Equals(other.PrimitiveValue),
                ValueContainerType.ReferenceValue => Equals(this.ReferenceValue, other.ReferenceValue),
                _ => false,
            };
    }

    public override bool Equals(object? obj)
    {
        return obj is AlternativeValueContainer other && Equals(other);
    }

    public override int GetHashCode()
    {
        return this.type switch
        {
            ValueContainerType.PrimitiveValue => HashCode.Combine(this.type, this.PrimitiveValue.GetHashCode()),
            ValueContainerType.ReferenceValue => HashCode.Combine(this.type, this.ReferenceValue?.GetHashCode() ?? 0),
            _ => 0,
        };
    }

    public override string ToString()
    {
        return this.type switch
        {
            ValueContainerType.PrimitiveValue => ToStringPrimitiveValue(this.PrimitiveValue),
            ValueContainerType.ReferenceValue => this.ReferenceValue?.ToString() ?? "null",
            _ => "Unknown",
        };
    }

    public int CompareTo(AlternativeValueContainer other)
    {
        // First compare by type
        return this.type != other.type
            ? this.type.CompareTo(other.type)
            : this.type switch
            {
                ValueContainerType.PrimitiveValue => ComparePrimitiveValues(this.PrimitiveValue, other.PrimitiveValue),
                ValueContainerType.ReferenceValue => CompareReferenceValues(this.ReferenceValue, other.ReferenceValue),
                _ => 0,
            };
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool PrimitiveValuesEqual((long Low, long High, PrimitiveValueType Type) left, (long Low, long High, PrimitiveValueType Type) right)
    {
        // Different primitive types - compare by type ordinal
        if (left.Type != right.Type)
        {
            return false;
        }

        return left.Type switch
        {
            PrimitiveValueType.DecimalNumber => ReinterpretAsDecimal(left).Equals(ReinterpretAsDecimal(right)),
            PrimitiveValueType.GuidValue => ReinterpretAsGuid(left).Equals(ReinterpretAsGuid(right)),
            PrimitiveValueType.DateTimeOffsetValue => ReinterpretAsDateTimeOffset(left).Equals(ReinterpretAsDateTimeOffset(right)),
            PrimitiveValueType.DoubleNumber => ReinterpretAsDouble(left.Low).Equals(ReinterpretAsDouble(right.Low)),
            PrimitiveValueType.LongNumber => left.Low.Equals(right.Low),
            PrimitiveValueType.ULongNumber => ((ulong)left.Low).Equals((ulong)right.Low),
            PrimitiveValueType.DateTimeValue => new DateTime(left.Low).Equals(new DateTime(right.Low)),
            PrimitiveValueType.DateOnlyValue => DateOnly.FromDayNumber((int)left.Low).Equals(DateOnly.FromDayNumber((int)right.Low)),
            PrimitiveValueType.TimeOnlyValue => new TimeOnly(left.Low).Equals(new TimeOnly(right.Low)),
            PrimitiveValueType.TimeSpanValue => new TimeSpan(left.Low).Equals(new TimeSpan(right.Low)),
            PrimitiveValueType.FloatNumber => ReinterpretAsFloat((int)left.Low).Equals(ReinterpretAsFloat((int)right.Low)),
            PrimitiveValueType.IntNumber => ((int)left.Low).Equals((int)right.Low),
            PrimitiveValueType.UIntNumber => ((uint)left.Low).Equals((uint)right.Low),
            PrimitiveValueType.ShortNumber => ((short)left.Low).Equals((short)right.Low),
            PrimitiveValueType.UShortNumber => ((ushort)left.Low).Equals((ushort)right.Low),
            PrimitiveValueType.ByteNumber => ((byte)left.Low).Equals((byte)right.Low),
            PrimitiveValueType.SByteNumber => ((sbyte)left.Low).Equals((sbyte)right.Low),
            PrimitiveValueType.CharValue => ((char)left.Low).Equals((char)right.Low),
            PrimitiveValueType.BooleanValue => (left.Low != 0).Equals(right.Low != 0),
            _ => throw new NotImplementedException()
        };
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static int ComparePrimitiveValues((long Low, long High, PrimitiveValueType Type) left, (long Low, long High, PrimitiveValueType Type) right)
    {
        // Different primitive types - compare by type ordinal
        if (left.Type != right.Type)
        {
            return left.Type.CompareTo(right.Type);
        }

        return left.Type switch
        {
            PrimitiveValueType.DecimalNumber => ReinterpretAsDecimal(left).CompareTo(ReinterpretAsDecimal(right)),
            PrimitiveValueType.GuidValue => ReinterpretAsGuid(left).CompareTo(ReinterpretAsGuid(right)),
            PrimitiveValueType.DateTimeOffsetValue => ReinterpretAsDateTimeOffset(left).CompareTo(ReinterpretAsDateTimeOffset(right)),
            PrimitiveValueType.DoubleNumber => ReinterpretAsDouble(left.Low).CompareTo(ReinterpretAsDouble(right.Low)),
            PrimitiveValueType.LongNumber => left.Low.CompareTo(right.Low),
            PrimitiveValueType.ULongNumber => ((ulong)left.Low).CompareTo((ulong)right.Low),
            PrimitiveValueType.DateTimeValue => new DateTime(left.Low).CompareTo(new DateTime(right.Low)),
            PrimitiveValueType.DateOnlyValue => DateOnly.FromDayNumber((int)left.Low).CompareTo(DateOnly.FromDayNumber((int)right.Low)),
            PrimitiveValueType.TimeOnlyValue => new TimeOnly(left.Low).CompareTo(new TimeOnly(right.Low)),
            PrimitiveValueType.TimeSpanValue => new TimeSpan(left.Low).CompareTo(new TimeSpan(right.Low)),
            PrimitiveValueType.FloatNumber => ReinterpretAsFloat((int)left.Low).CompareTo(ReinterpretAsFloat((int)right.Low)),
            PrimitiveValueType.IntNumber => ((int)left.Low).CompareTo((int)right.Low),
            PrimitiveValueType.UIntNumber => ((uint)left.Low).CompareTo((uint)right.Low),
            PrimitiveValueType.ShortNumber => ((short)left.Low).CompareTo((short)right.Low),
            PrimitiveValueType.UShortNumber => ((ushort)left.Low).CompareTo((ushort)right.Low),
            PrimitiveValueType.ByteNumber => ((byte)left.Low).CompareTo((byte)right.Low),
            PrimitiveValueType.SByteNumber => ((sbyte)left.Low).CompareTo((sbyte)right.Low),
            PrimitiveValueType.CharValue => ((char)left.Low).CompareTo((char)right.Low),
            PrimitiveValueType.BooleanValue => (left.Low != 0).CompareTo(right.Low != 0),
            _ => throw new NotImplementedException()
        };
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static string ToStringPrimitiveValue((long Low, long High, PrimitiveValueType Type) primitiveValue)
    {
        return primitiveValue.Type switch
        {
            PrimitiveValueType.DecimalNumber => ReinterpretAsDecimal(primitiveValue).ToString(),
            PrimitiveValueType.GuidValue => ReinterpretAsGuid(primitiveValue).ToString(),
            PrimitiveValueType.DateTimeOffsetValue => ReinterpretAsDateTimeOffset(primitiveValue).ToString(),
            PrimitiveValueType.DoubleNumber => ReinterpretAsDouble(primitiveValue.Low).ToString(),
            PrimitiveValueType.LongNumber => primitiveValue.Low.ToString(),
            PrimitiveValueType.ULongNumber => ((ulong)primitiveValue.Low).ToString(),
            PrimitiveValueType.DateTimeValue => new DateTime(primitiveValue.Low).ToString(),
            PrimitiveValueType.DateOnlyValue => DateOnly.FromDayNumber((int)primitiveValue.Low).ToString(),
            PrimitiveValueType.TimeOnlyValue => new TimeOnly(primitiveValue.Low).ToString(),
            PrimitiveValueType.TimeSpanValue => new TimeSpan(primitiveValue.Low).ToString(),
            PrimitiveValueType.FloatNumber => ReinterpretAsFloat((int)primitiveValue.Low).ToString(),
            PrimitiveValueType.IntNumber => ((int)primitiveValue.Low).ToString(),
            PrimitiveValueType.UIntNumber => ((uint)primitiveValue.Low).ToString(),
            PrimitiveValueType.ShortNumber => ((short)primitiveValue.Low).ToString(),
            PrimitiveValueType.UShortNumber => ((ushort)primitiveValue.Low).ToString(),
            PrimitiveValueType.ByteNumber => ((byte)primitiveValue.Low).ToString(),
            PrimitiveValueType.SByteNumber => ((sbyte)primitiveValue.Low).ToString(),
            PrimitiveValueType.CharValue => ((char)primitiveValue.Low).ToString(),
            PrimitiveValueType.BooleanValue => (primitiveValue.Low != 0).ToString(),
            _ => throw new NotImplementedException()
        };
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static decimal ReinterpretAsDecimal((long Low, long High, PrimitiveValueType Type) value)
    {
        (long Low, long High) tuple = (value.Low, value.High);
        return Unsafe.As<(long, long), decimal>(ref tuple);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Guid ReinterpretAsGuid((long Low, long High, PrimitiveValueType Type) value)
    {
        (long Low, long High) tuple = (value.Low, value.High);
        return Unsafe.As<(long, long), Guid>(ref tuple);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static DateTimeOffset ReinterpretAsDateTimeOffset((long Low, long High, PrimitiveValueType Type) value)
    {
        return new DateTimeOffset(value.Low, new TimeSpan(value.High));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static double ReinterpretAsDouble(long value)
    {
        return Unsafe.As<long, double>(ref value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static float ReinterpretAsFloat(int value)
    {
        return Unsafe.As<int, float>(ref value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]

    private static int CompareReferenceValues(object? left, object? right)
    {
        // Handle nulls
        if (left is null && right is null)
        {
            return 0;
        }

        if (left is null)
        {
            return -1;
        }

        if (right is null)
        {
            return 1;
        }

        // Try IComparable<T> first (more type-safe)
        if (left is IComparable comparable)
        {
            return comparable.CompareTo(right);
        }

        // Fallback: compare by hash code (stable but not meaningful ordering)
        return left.GetHashCode().CompareTo(right.GetHashCode());
    }

    public static bool operator ==(AlternativeValueContainer left, AlternativeValueContainer right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(AlternativeValueContainer left, AlternativeValueContainer right)
    {
        return !(left == right);
    }

    public static bool operator <(AlternativeValueContainer left, AlternativeValueContainer right)
    {
        return left.CompareTo(right) < 0;
    }

    public static bool operator <=(AlternativeValueContainer left, AlternativeValueContainer right)
    {
        return left.CompareTo(right) <= 0;
    }

    public static bool operator >(AlternativeValueContainer left, AlternativeValueContainer right)
    {
        return left.CompareTo(right) > 0;
    }

    public static bool operator >=(AlternativeValueContainer left, AlternativeValueContainer right)
    {
        return left.CompareTo(right) >= 0;
    }
}
