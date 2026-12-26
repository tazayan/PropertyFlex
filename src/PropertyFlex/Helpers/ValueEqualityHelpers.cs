using System.Runtime.CompilerServices;

using static FlexLib.PrimitiveValueType;

namespace FlexLib;

internal static class ValueEqualityHelpers
{
    internal static int ValuesCompare(in PrimitiveValueStore left, in PrimitiveValueStore right)
    {
        return (left.Type, right.Type) switch
        {
            //(DoubleNumber, _) => EqualsForDouble(left.ToDouble(), right),
            //(DecimalNumber, _) => EqualsForDecimal(left.ToDecimal(), right),
            //(GuidValue, GuidValue) => left.ToGuid().CompareTo(right.ToGuid()),
            //(DateTimeOffsetValue, DateTimeOffsetValue) => left.ToDateTimeOffset() == right.ToDateTimeOffset(),
            //(LongNumber, _) => EqualsForLong(left.ToLong(), right),
            //(ULongNumber, _) => EqualsForULong(left.ToULong(), right),
            //(DateTimeValue, DateTimeValue) => left.ToDateTime().CompareTo(right.ToDateTime()),
            //(DateOnlyValue, DateOnlyValue) => left.ToDateOnly().CompareTo(right.ToDateOnly()),
            //(TimeOnlyValue, TimeOnlyValue) => left.ToTimeOnly().CompareTo(right.ToTimeOnly()),
            //(TimeSpanValue, TimeSpanValue) => left.ToTimeSpan().CompareTo(right.ToTimeSpan()),
            //(FloatNumber, _) => EqualsForDouble(left.ToFloat(), right),
            //(IntNumber, _) => EqualsForLong(left.ToInt(), right),
            //(UIntNumber, _) => EqualsForULong(left.ToUInt(), right),
            //(ShortNumber, _) => EqualsForLong(left.ToShort(), right),
            //(UShortNumber, _) => EqualsForULong(left.ToUShort(), right),
            //(ByteNumber, _) => EqualsForULong(left.ToULong(), right),
            //(SByteNumber, _) => EqualsForLong(left.ToSByte(), right),
            //(CharValue, CharValue) => left.ToChar().CompareTo(right.ToChar()),
            //(BooleanValue, BooleanValue) => left.ToBool().CompareTo(right.ToBool()),
            // For other types, use direct equality
            (_, _) => 0
        };
    }

    internal static bool ValuesEqual(in PrimitiveValueStore left, in PrimitiveValueStore right)
    {
        return (left.Type, right.Type) switch
        {
            (DoubleNumber, _) => EqualsForDouble(left.ToDouble(), right),
            (DecimalNumber, _) => EqualsForDecimal(left.ToDecimal(), right),
            (GuidValue, GuidValue) => left.ToGuid() == right.ToGuid(),
            (DateTimeOffsetValue, DateTimeOffsetValue) => left.ToDateTimeOffset() == right.ToDateTimeOffset(),
            (LongNumber, _) => EqualsForLong(left.ToLong(), right),
            (ULongNumber, _) => EqualsForULong(left.ToULong(), right),
            (DateTimeValue, DateTimeValue) => left.ToDateTime() == right.ToDateTime(),
            (DateOnlyValue, DateOnlyValue) => left.ToDateOnly() == right.ToDateOnly(),
            (TimeOnlyValue, TimeOnlyValue) => left.ToTimeOnly() == right.ToTimeOnly(),
            (TimeSpanValue, TimeSpanValue) => left.ToTimeSpan() == right.ToTimeSpan(),
            (FloatNumber, _) => EqualsForDouble(left.ToFloat(), right),
            (IntNumber, _) => EqualsForLong(left.ToInt(), right),
            (UIntNumber, _) => EqualsForULong(left.ToUInt(), right),
            (ShortNumber, _) => EqualsForLong(left.ToShort(), right),
            (UShortNumber, _) => EqualsForULong(left.ToUShort(), right),
            (ByteNumber, _) => EqualsForULong(left.ToULong(), right),
            (SByteNumber, _) => EqualsForLong(left.ToSByte(), right),
            (CharValue, CharValue) => left.ToChar() == right.ToChar(),
            (BooleanValue, BooleanValue) => left.ToBool() == right.ToBool(),
            // For other types, use direct equality
            (_, _) => false
        };
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool EqualsForLong(long left, PrimitiveValueStore right)
    {
        return right.Type switch
        {
            DecimalNumber => left == right.ToDecimal(),

            DoubleNumber => DoubleEqualsDecimal(right.ToDouble(), left),

            FloatNumber => DoubleEqualsDecimal(right.ToFloat(), left),

            LongNumber => left == right.ToLong(),

            ULongNumber => left == (long)right.ToULong(),

            IntNumber => left == right.ToInt(),

            UIntNumber => left == right.ToUInt(),

            ShortNumber => left == right.ToShort(),

            UShortNumber => left == right.ToUShort(),

            ByteNumber => left == right.ToByte(),

            SByteNumber => left == right.ToSByte(),

            // Non-numeric types cannot be equal to a double
            GuidValue or
            DateTimeOffsetValue or
            DateTimeValue or
            DateOnlyValue or
            TimeOnlyValue or
            TimeSpanValue or
            CharValue or
            BooleanValue => false,
            _ => false
        };
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool EqualsForULong(ulong left, PrimitiveValueStore right)
    {
        return right.Type switch
        {
            DecimalNumber => left == right.ToDecimal(),

            DoubleNumber => DoubleEqualsDecimal(right.ToDouble(), left),

            FloatNumber => DoubleEqualsDecimal(right.ToFloat(), left),

            LongNumber => left == (ulong)right.ToLong(),

            ULongNumber => left == right.ToULong(),

            IntNumber => left == (ulong)right.ToInt(),

            UIntNumber => left == right.ToUInt(),

            ShortNumber => left == (ulong)right.ToShort(),

            UShortNumber => left == right.ToUShort(),

            ByteNumber => left == right.ToByte(),

            SByteNumber => left == (ulong)right.ToSByte(),

            // Non-numeric types cannot be equal to a double
            GuidValue or
            DateTimeOffsetValue or
            DateTimeValue or
            DateOnlyValue or
            TimeOnlyValue or
            TimeSpanValue or
            CharValue or
            BooleanValue => false,
            _ => false
        };
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool EqualsForDouble(double left, PrimitiveValueStore right)
    {
        // For cross-type comparison, NaN and Infinity can't equal other types
        if (right.Type is not (DoubleNumber or FloatNumber))
        {
            if (double.IsNaN(left) || double.IsInfinity(left))
            {
                return false;
            }
        }

        return right.Type switch
        {
            DecimalNumber => DoubleEqualsDecimal(left, right.ToDecimal()),

            DoubleNumber => left == right.ToDouble(),

            FloatNumber => left == right.ToFloat(),

            LongNumber => DoubleEqualsLong(left, right.ToLong()),

            ULongNumber => DoubleEqualsUlong(left, right.ToULong()),

            IntNumber => left == right.ToInt(),

            UIntNumber => left == right.ToUInt(),

            ShortNumber => left == right.ToShort(),

            UShortNumber => left == right.ToUShort(),

            ByteNumber => left == right.ToByte(),

            SByteNumber => left == right.ToSByte(),

            // Non-numeric types cannot be equal to a double
            GuidValue or
            DateTimeOffsetValue or
            DateTimeValue or
            DateOnlyValue or
            TimeOnlyValue or
            TimeSpanValue or
            CharValue or
            BooleanValue => false,
            _ => false
        };
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool EqualsForDecimal(decimal left, PrimitiveValueStore right)
    {
        return right.Type switch
        {
            DecimalNumber => left == right.ToDecimal(),

            DoubleNumber => DoubleEqualsDecimal(right.ToDouble(), left),

            FloatNumber => DoubleEqualsDecimal(right.ToFloat(), left),

            LongNumber => left == right.ToLong(),

            ULongNumber => left == right.ToULong(),

            IntNumber => left == right.ToInt(),

            UIntNumber => left == right.ToUInt(),

            ShortNumber => left == right.ToShort(),

            UShortNumber => left == right.ToUShort(),

            ByteNumber => left == right.ToByte(),

            SByteNumber => left == right.ToSByte(),

            // Non-numeric types cannot be equal to a double
            GuidValue or
            DateTimeOffsetValue or
            DateTimeValue or
            DateOnlyValue or
            TimeOnlyValue or
            TimeSpanValue or
            CharValue or
            BooleanValue => false,
            _ => false
        };
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool DoubleEqualsDecimal(double d, decimal m)
    {
        if (double.IsNaN(d) || double.IsInfinity(d))
        {
            return false;
        }

        const double decimalMin = (double)decimal.MinValue;
        const double decimalMax = (double)decimal.MaxValue;
        return d >= decimalMin && d <= decimalMax && ((decimal)d).Equals(m);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool DoubleEqualsLong(double d, long l)
    {
        if (double.IsNaN(d) || double.IsInfinity(d))
        {
            return false;
        }

        if (d != Math.Truncate(d))
        {
            return false;                 // fractional
        }

        if (d is < long.MinValue or > long.MaxValue)
        {
            return false;
        }

        if (!IsExactlyRepresentableAsDouble(l))
        {
            return false;    // key
        }

        return d == l;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool DoubleEqualsUlong(double d, ulong u)
    {
        if (double.IsNaN(d) || double.IsInfinity(d))
        {
            return false;
        }

        if (d != Math.Truncate(d))
        {
            return false;
        }

#pragma warning disable IDE0046 // Convert to conditional expression
        if (d is < 0 or > ulong.MaxValue)
        {
            return false;
        }
#pragma warning restore IDE0046 // Convert to conditional expression

        return IsExactlyRepresentableAsDouble(u) && d == u;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool IsExactlyRepresentableAsDouble(ulong x)
    {
        if (x == 0)
        {
            return true;
        }

        // bit length
        int n = 64 - System.Numerics.BitOperations.LeadingZeroCount(x);

        if (n <= 53)
        {
            return true; // all <= 2^53 are exact
        }

        int k = n - 53;           // need at least k trailing zeros
        ulong mask = (1UL << k) - 1UL;
        return (x & mask) == 0;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool IsExactlyRepresentableAsDouble(long x)
    {
        // safe abs as ulong (handles long.MinValue)
        ulong ax = x < 0 ? (ulong)-(x + 1) + 1UL : (ulong)x;
        return IsExactlyRepresentableAsDouble(ax);
    }
}
