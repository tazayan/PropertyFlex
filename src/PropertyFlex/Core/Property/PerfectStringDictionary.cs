using System.Buffers;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;

namespace FlexLib;

/// <summary>Immutable ordinal-ignore-case map for a fixed set of names.</summary>
internal readonly struct PerfectStringDictionary<T>
{
    private const int ProjectionSeed = -1;
    private const int MaxHashAttempts = 16;
    private const int MaxBucketAttempts = 2048;
    private const int GoldenRatio = unchecked((int)0x9E3779B9u);

    private readonly record struct Entry(string? Name, T Value);

    private const int InlineCapacity = 8;

    [InlineArray(InlineCapacity)]
    private struct InlineTable
    {
        private Entry first;
    }

    private readonly InlineTable inline;
    private readonly bool useInline;
    private readonly Entry[] slots;
    private readonly int mask;
    // For array-backed tables zero selects the two-level hash.
    private readonly int positionPlusOne;
    private readonly int[] multipliers = [];
    private readonly (int First, int Second, int Third) distances;
    private readonly int seed;
    private readonly int shift;

    internal int Count { get; }

    internal PerfectStringDictionary(ReadOnlySpan<KeyValuePair<string, T>> items)
    {
        Count = items.Length;
        int shortest = int.MaxValue;
        var names = new HashSet<string>(Count, StringComparer.OrdinalIgnoreCase);
        foreach (var item in items)
        {
            ArgumentNullException.ThrowIfNull(item.Key);
            if (!names.Add(item.Key))
            {
                throw new ArgumentException($"Duplicate name '{item.Key}'.", nameof(items));
            }
            shortest = Math.Min(shortest, item.Key.Length);
        }

        // A fixed mask lets the CPU select the slot while it loads the registry.
        // The low three bits are identical for upper- and lower-case ASCII letters.
        if (Count is > 0 and <= InlineCapacity && shortest > 0)
        {
            InlineTable table = default;
            if (TryPlaceByCharacter(items, table, ^1, InlineCapacity - 1))
            {
                inline = table;
                useInline = true;
                slots = [];
                return;
            }
        }

        int capacity = (int)BitOperations.RoundUpToPowerOf2((uint)Math.Max(1, checked(Count * 2)));
        slots = new Entry[capacity];
        mask = capacity - 1;
        if (Count == 0) return;

        // A single distinguishing ASCII character is itself a perfect hash.
        // Clearing bit 5 makes upper- and lower-case ASCII letters select the same slot.
        int characterMask = mask & ~0x20;
        for (int i = shortest - 1; i >= Math.Max(0, shortest - 32); i--)
        {
            if (TryPlaceByCharacter(items, slots, i, characterMask))
            {
                positionPlusOne = i + 1;
                mask = characterMask;
                return;
            }
            Array.Clear(slots);
        }

        // A two-level perfect hash for sets without a distinguishing character.
        multipliers = new int[capacity / 2];
        shift = 32 - BitOperations.Log2((uint)capacity);
        // Use a short fingerprint only if every registered key can be placed.
        distances = SelectCharacters(items, shortest);
        int firstAttempt = distances.First == 0 ? 0 : ProjectionSeed;
        for (int attempt = firstAttempt; attempt < MaxHashAttempts; attempt++)
        {
            if (TryPlaceBuckets(items, attempt))
            {
                seed = attempt;
                return;
            }
            Array.Clear(slots);
        }
        throw new InvalidOperationException("Could not construct a collision-free name table.");
    }

    private static bool TryPlaceByCharacter(ReadOnlySpan<KeyValuePair<string, T>> items,
        Span<Entry> table, Index position, int characterMask)
    {
        foreach (var (name, value) in items)
        {
            char c = name[position];
            ref var slot = ref table[c & characterMask];
            if (!char.IsAscii(c) || slot.Name != null) return false;
            slot = new Entry(name, value);
        }
        return true;
    }

    // Skip shared suffixes and select up to three varying ASCII positions from the end.
    private static (int, int, int) SelectCharacters(ReadOnlySpan<KeyValuePair<string, T>> items, int shortest)
    {
        Span<int> positions = stackalloc int[3];
        int count = 0;
        for (int d = 1; d <= Math.Min(shortest, 32); d++)
        {
            char first = items[0].Key[^d];
            bool varies = false;
            bool ascii = true;
            foreach (var item in items)
            {
                char c = item.Key[^d];
                if (!char.IsAscii(c))
                {
                    ascii = false;
                    break;
                }
                varies |= ((first ^ c) & ~0x20) != 0;
            }
            if (!ascii || !varies) continue;
            positions[count++] = d;
            if (count == 3) break;
        }
        if (count == 0) return default;
        // Repeat the most distant position when fewer than three are available.
        int farthest = positions[count - 1];
        return (farthest, count >= 2 ? positions[1] : farthest, positions[0]);
    }

    private bool TryPlaceBuckets(ReadOnlySpan<KeyValuePair<string, T>> items, int attempt)
    {
        var hashes = new int[Count];
        var buckets = new List<int>?[multipliers.Length];
        var distinct = new HashSet<int>(Count);
        for (int i = 0; i < items.Length; i++)
        {
            string name = items[i].Key;
            int hash = hashes[i] = Hash(name, attempt);
            if (!distinct.Add(hash)) return false;
            int bucket = hash & (buckets.Length - 1);
            (buckets[bucket] ??= []).Add(i);
        }

        // Place the hardest buckets first. Trials only mutate the temporary marks.
        var marks = new int[slots.Length];
        int trial = 0;
        foreach (var bucket in buckets.OfType<List<int>>().OrderByDescending(b => b.Count))
        {
            int multiplier;
            int displacement = 0;
            while (true)
            {
                if (++displacement > MaxBucketAttempts) return false;
                multiplier = unchecked(displacement * GoldenRatio);
                trial++;
                bool fits = true;
                foreach (int item in bucket)
                {
                    int index = BucketSlot(hashes[item], multiplier);
                    if (slots[index].Name != null || marks[index] == trial)
                    {
                        fits = false;
                        break;
                    }
                    marks[index] = trial;
                }
                if (fits) break;
            }

            multipliers[hashes[bucket[0]] & (buckets.Length - 1)] = multiplier;
            foreach (int item in bucket)
            {
                var pair = items[item];
                int index = BucketSlot(hashes[item], multiplier);
                slots[index] = new Entry(pair.Key, pair.Value);
            }
        }
        return true;
    }

    // Multiplication followed by taking the high bits maps to a power-of-two table.
    private int BucketSlot(int hash, int multiplier) => unchecked(hash * multiplier) >>> shift;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private int Hash(string key, int seed)
    {
        if (seed != ProjectionSeed)
        {
            return seed == 0 ? key.GetHashCode(StringComparison.OrdinalIgnoreCase) : HashWithPrefix(key, seed);
        }

        // Three ASCII characters occupy 21 bits. Ignore the ASCII case bit in each.
        int selected = (key[^distances.First] << 14) | (key[^distances.Second] << 7) | key[^distances.Third];
        const int caseBits = (32 << 14) | (32 << 7) | 32;
        int hash = unchecked(((key.Length << 21) | (selected & ~caseBits)) * GoldenRatio);
        return hash ^ (hash >>> 16);
    }

    // A collision of the complete 32-bit hashes cannot be fixed by mixing the
    // same two integers again. Rehash the actual strings with a different prefix.
    private static int HashWithPrefix(string key, int seed)
    {
        char[]? rented = null;
        Span<char> buffer = key.Length < 256
            ? stackalloc char[key.Length + 1]
            : (rented = ArrayPool<char>.Shared.Rent(key.Length + 1)).AsSpan(0, key.Length + 1);
        try
        {
            buffer[0] = (char)seed;
            key.CopyTo(buffer[1..]);
            return string.GetHashCode(buffer, StringComparison.OrdinalIgnoreCase);
        }
        finally
        {
            if (rented != null) ArrayPool<char>.Shared.Return(rented);
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal bool TryGetValue(string key, out T value)
    {
        ArgumentNullException.ThrowIfNull(key);
        if (useInline)
        {
            if (key.Length != 0)
            {
                return TryMatch(key, in inline[key[^1] & (InlineCapacity - 1)], out value);
            }
        }
        else
        {
            int i = positionPlusOne - 1;
            if ((uint)i < (uint)key.Length)
            {
                return TryMatch(key, in slots[key[i] & mask], out value);
            }
            if (i < 0 && Count != 0 && (seed != ProjectionSeed || key.Length >= distances.First))
            {
                return TryMatch(key, in slots[GetDisplacedIndex(key)], out value);
            }
        }
        value = default!;
        return false;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool TryMatch(string key, in Entry slot, out T value)
    {
        // Perfect placement only guarantees uniqueness for keys in the set.
        if (ReferenceEquals(slot.Name, key) || Matches(key, slot.Name))
        {
            value = slot.Value;
            return true;
        }
        value = default!;
        return false;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool Matches(string key, string? stored)
    {
        if (stored == null || stored.Length != key.Length) return false;
        // For lengths 8..16, the first and last eight UTF-16 code units cover
        // both strings. The loads can overlap, but stay within the checked lengths.
        int tail = key.Length - Vector128<ushort>.Count;
        if (Vector128.IsHardwareAccelerated && (uint)tail <= Vector128<ushort>.Count)
        {
            var a = MemoryMarshal.Cast<char, ushort>(key.AsSpan());
            var b = MemoryMarshal.Cast<char, ushort>(stored.AsSpan());
            if ((Differences(a, b, 0) | Differences(a, b, (nuint)tail)) == Vector128<ushort>.Zero)
                return true;
        }
        // Non-ASCII case pairs and other lengths use the runtime's ordinal rules.
        return string.Equals(key, stored, StringComparison.OrdinalIgnoreCase);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Vector128<ushort> Differences(ReadOnlySpan<ushort> a, ReadOnlySpan<ushort> b, nuint offset)
    {
        var x = Vector128.LoadUnsafe(ref MemoryMarshal.GetReference(a), offset);
        var y = Vector128.LoadUnsafe(ref MemoryMarshal.GetReference(b), offset);
        // Only ASCII letters may differ by bit 5. For example, '[' and '{' must differ.
        var caseBit = Vector128.Create((ushort)32);
        var isLetter = Vector128.LessThan((x | caseBit) - Vector128.Create((ushort)'a'), Vector128.Create((ushort)26));
        return (x ^ y) & ~(isLetter & caseBit);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private int GetDisplacedIndex(string key)
    {
        int hash = Hash(key, seed);
        int multiplier = multipliers[hash & (multipliers.Length - 1)];
        return BucketSlot(hash, multiplier);
    }
}
