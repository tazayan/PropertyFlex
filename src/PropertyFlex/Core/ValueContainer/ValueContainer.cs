using System.Runtime.CompilerServices;

namespace FlexLib
{
    struct Primitive;
    struct Reference;

    union FlexValueContainer2(Primitive, Reference);

    public readonly struct FlexValueContainer : IEquatable<FlexValueContainer>, IComparable<FlexValueContainer>
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FlexValueContainer From<T>(T value)
        {
            // Group by size/category for readability
            return typeof(T) switch
            {
                // Boolean
                Type t when t == typeof(bool) => FromBool(Unsafe.As<T, bool>(ref value)),

                // Integer types (signed)
                Type t when t == typeof(sbyte) => FromSByte(Unsafe.As<T, sbyte>(ref value)),
                Type t when t == typeof(short) => FromShort(Unsafe.As<T, short>(ref value)),
                Type t when t == typeof(int) => FromInt(Unsafe.As<T, int>(ref value)),
                Type t when t == typeof(long) => FromLong(Unsafe.As<T, long>(ref value)),

                // Integer types (unsigned)
                Type t when t == typeof(byte) => FromByte(Unsafe.As<T, byte>(ref value)),
                Type t when t == typeof(ushort) => FromUShort(Unsafe.As<T, ushort>(ref value)),
                Type t when t == typeof(uint) => FromUInt(Unsafe.As<T, uint>(ref value)),
                Type t when t == typeof(ulong) => FromULong(Unsafe.As<T, ulong>(ref value)),

                // Floating point
                Type t when t == typeof(float) => FromFloat(Unsafe.As<T, float>(ref value)),
                Type t when t == typeof(double) => FromDouble(Unsafe.As<T, double>(ref value)),
                Type t when t == typeof(decimal) => FromDecimal(Unsafe.As<T, decimal>(ref value)),

                // Character
                Type t when t == typeof(char) => FromChar(Unsafe.As<T, char>(ref value)),

                // Date/Time types
                Type t when t == typeof(DateTime) => FromDateTime(Unsafe.As<T, DateTime>(ref value)),
                Type t when t == typeof(DateTimeOffset) => FromDateTimeOffset(Unsafe.As<T, DateTimeOffset>(ref value)),
                Type t when t == typeof(DateOnly) => FromDateOnly(Unsafe.As<T, DateOnly>(ref value)),
                Type t when t == typeof(TimeOnly) => FromTimeOnly(Unsafe.As<T, TimeOnly>(ref value)),
                Type t when t == typeof(TimeSpan) => FromTimeSpan(Unsafe.As<T, TimeSpan>(ref value)),

                // Other value types
                Type t when t == typeof(Guid) => FromGuid(Unsafe.As<T, Guid>(ref value)),

                // Reference types (including string, custom classes, etc.)
                _ => FromReference(value),
            };
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FlexValueContainer FromReference(object? referenceValue)
        {
            return new FlexValueContainer(referenceValue, default, ValueContainerType.ReferenceValue);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FlexValueContainer FromDecimal(decimal decimalValue)
        {
            return new FlexValueContainer(null, PrimitiveValueStore.FromDecimal(decimalValue), ValueContainerType.PrimitiveValue);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FlexValueContainer FromGuid(Guid guidValue)
        {
            return new FlexValueContainer(null, PrimitiveValueStore.FromGuid(guidValue), ValueContainerType.PrimitiveValue);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FlexValueContainer FromDateTimeOffset(DateTimeOffset dateTimeOffsetValue)
        {
            return new FlexValueContainer(null, PrimitiveValueStore.FromDateTimeOffset(dateTimeOffsetValue), ValueContainerType.PrimitiveValue);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FlexValueContainer FromDouble(double doubleValue)
        {
            return new FlexValueContainer(null, PrimitiveValueStore.FromDouble(doubleValue), ValueContainerType.PrimitiveValue);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FlexValueContainer FromLong(long longValue)
        {
            return new FlexValueContainer(null, PrimitiveValueStore.FromLong(longValue), ValueContainerType.PrimitiveValue);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FlexValueContainer FromULong(ulong ulongValue)
        {
            return new FlexValueContainer(null, PrimitiveValueStore.FromUlong(ulongValue), ValueContainerType.PrimitiveValue);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FlexValueContainer FromDateTime(DateTime dateTimeValue)
        {
            return new FlexValueContainer(null, PrimitiveValueStore.FromDateTime(dateTimeValue), ValueContainerType.PrimitiveValue);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FlexValueContainer FromDateOnly(DateOnly dateOnlyValue)
        {
            return new FlexValueContainer(null, PrimitiveValueStore.FromDateOnly(dateOnlyValue), ValueContainerType.PrimitiveValue);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FlexValueContainer FromTimeOnly(TimeOnly timeOnlyValue)
        {
            return new FlexValueContainer(null, PrimitiveValueStore.FromTimeOnly(timeOnlyValue), ValueContainerType.PrimitiveValue);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FlexValueContainer FromTimeSpan(TimeSpan timeSpanValue)
        {
            return new FlexValueContainer(null, PrimitiveValueStore.FromTimeSpan(timeSpanValue), ValueContainerType.PrimitiveValue);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FlexValueContainer FromFloat(float floatValue)
        {
            return new FlexValueContainer(null, PrimitiveValueStore.FromFloat(floatValue), ValueContainerType.PrimitiveValue);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FlexValueContainer FromInt(int intValue)
        {
            return new FlexValueContainer(null, PrimitiveValueStore.FromInt(intValue), ValueContainerType.PrimitiveValue);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FlexValueContainer FromUInt(uint uintValue)
        {
            return new FlexValueContainer(null, PrimitiveValueStore.FromUInt(uintValue), ValueContainerType.PrimitiveValue);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FlexValueContainer FromShort(short shortValue)
        {
            return new FlexValueContainer(null, PrimitiveValueStore.FromShort(shortValue), ValueContainerType.PrimitiveValue);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FlexValueContainer FromUShort(ushort ushortValue)
        {
            return new FlexValueContainer(null, PrimitiveValueStore.FromUShort(ushortValue), ValueContainerType.PrimitiveValue);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FlexValueContainer FromByte(byte byteValue)
        {
            return new FlexValueContainer(null, PrimitiveValueStore.FromByte(byteValue), ValueContainerType.PrimitiveValue);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FlexValueContainer FromSByte(sbyte sbyteValue)
        {
            return new FlexValueContainer(null, PrimitiveValueStore.FromSByte(sbyteValue), ValueContainerType.PrimitiveValue);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FlexValueContainer FromChar(char charValue)
        {
            return new FlexValueContainer(null, PrimitiveValueStore.FromChar(charValue), ValueContainerType.PrimitiveValue);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static FlexValueContainer FromBool(bool boolValue)
        {
            return new FlexValueContainer(null, PrimitiveValueStore.FromBool(boolValue), ValueContainerType.PrimitiveValue);
        }

        public static bool operator ==(FlexValueContainer left, FlexValueContainer right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(FlexValueContainer left, FlexValueContainer right)
        {
            return !(left == right);
        }

        public static bool operator <(FlexValueContainer left, FlexValueContainer right)
        {
            return left.CompareTo(right) < 0;
        }

        public static bool operator <=(FlexValueContainer left, FlexValueContainer right)
        {
            return left.CompareTo(right) <= 0;
        }

        public static bool operator >(FlexValueContainer left, FlexValueContainer right)
        {
            return left.CompareTo(right) > 0;
        }

        public static bool operator >=(FlexValueContainer left, FlexValueContainer right)
        {
            return left.CompareTo(right) >= 0;
        }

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


        private readonly ValueContainerType type;
        private readonly object? ReferenceValue;
        private readonly PrimitiveValueStore PrimitiveValue;


        private FlexValueContainer(object? referenceValue, PrimitiveValueStore value, ValueContainerType type)
        {
            this.ReferenceValue = referenceValue;
            this.PrimitiveValue = value;
            this.type = type;
        }

        public bool IsValueType => this.type == ValueContainerType.PrimitiveValue;

        public bool Equals(FlexValueContainer other)
        {
            return this.type == other.type &&
                this.type switch
                {
                    ValueContainerType.PrimitiveValue => this.PrimitiveValue == other.PrimitiveValue,
                    ValueContainerType.ReferenceValue => Equals(this.ReferenceValue, other.ReferenceValue),
                    _ => false,
                };
        }

        public override bool Equals(object? obj)
        {
            return obj is FlexValueContainer other && Equals(other);
        }

        public override int GetHashCode()
        {
            return this.type switch
            {
                ValueContainerType.PrimitiveValue => HashCode.Combine(this.type, this.PrimitiveValue),
                ValueContainerType.ReferenceValue => HashCode.Combine(this.type, this.ReferenceValue?.GetHashCode() ?? 0),
                _ => 0,
            };
        }

        public override string ToString()
        {
            return this.type switch
            {
                ValueContainerType.PrimitiveValue => this.PrimitiveValue.ToString() ?? "null",
                ValueContainerType.ReferenceValue => this.ReferenceValue?.ToString() ?? "null",
                _ => "Unknown",
            };
        }

        public int CompareTo(FlexValueContainer other)
        {
            if (this.type != other.type)
            {
                throw new InvalidOperationException("Cannot compare ValueContainers of different types.");
            }

            return this.type switch
            {
                ValueContainerType.PrimitiveValue => this.PrimitiveValue.CompareTo(other.PrimitiveValue),
                ValueContainerType.ReferenceValue => CompareReferenceValues(this.ReferenceValue, other.ReferenceValue),
                _ => 1,
            };
        }
    }
}
