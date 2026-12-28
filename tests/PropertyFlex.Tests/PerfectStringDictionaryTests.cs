namespace PropertyFlex.Tests;

public class PerfectStringDictionaryTests
{
    [Fact]
    public void AMatchingCharacterAloneNeverProvesMembership()
    {
        var map = new PerfectStringDictionary<int>([new("Property1", 1), new("Property2", 2)]);
        Assert.True(map.TryGetValue("pRoPeRtY1", out int value));
        Assert.Equal(1, value);
        foreach (var missing in new[] { "", "1", "Property3", "Property11", "Whatever1", "PropertyA" })
        {
            Assert.False(map.TryGetValue(missing, out _));
        }
    }

    [Fact]
    public void DistinctFinalCharactersWorkAcrossLengthsAndRejectAliases()
    {
        var map = new PerfectStringDictionary<int>([new("Id", 1), new("Name", 2), new("BirthMonth", 3)]);
        Assert.True(map.TryGetValue("ID", out int id));
        Assert.True(map.TryGetValue("name", out int name));
        Assert.True(map.TryGetValue("birthmonth", out int month));
        Assert.Equal((1, 2, 3), (id, name, month));
        Assert.False(map.TryGetValue("Il", out _)); // 'l' and 'd' have the same low three bits.
        Assert.False(map.TryGetValue("", out _));
    }

    [Fact]
    public void ShortNameComparisonChecksAllCharactersAgainstOrdinalIgnoreCase()
    {
        // Keep the trailing character fixed so every query probes the occupied slot.
        foreach (int length in Enumerable.Range(7, 11))
        {
            foreach (var (from, to) in new[] { ('a', 'A'), ('Z', 'z'), ('[', '{'), ('@', '`'),
                         ('1', '\u0011'), ('Å', 'å'), ('Σ', 'ς'), ('\u0100', '\u0120'), ('x', 'y') })
            {
                for (int i = 0; i < length - 1; i++)
                {
                    var chars = new string('q', length).ToCharArray();
                    chars[i] = from;
                    var stored = new string(chars);
                    var map = new PerfectStringDictionary<int>([new(stored, 17)]);
                    chars[i] = to;
                    var query = new string(chars);
                    bool expected = StringComparer.OrdinalIgnoreCase.Equals(stored, query);
                    Assert.Equal(expected, map.TryGetValue(query, out int actual));
                    Assert.Equal(expected ? 17 : 0, actual);
                }
            }
        }
    }

    [Fact]
    public void DisplacedKeysWithSharedPrefixesAndSuffixesStayDistinct()
    {
        // Every character position is shared by at least two names.
        string[] names = ["aa", "ab", "ba", "bb", "aA0", "bB0", "aB0", "bA0"];
        CheckNames(names);
    }

    [Fact]
    public void SharedEndingsAndShortQueriesResolveUsingTheFullName()
    {
        string[] names = Enumerable.Range(0, 100)
            .Select(i => $"Region{i / 10}Product{i % 10}Amount").ToArray();
        CheckNames(names);
        var map = new PerfectStringDictionary<int>(
            names.Select((name, i) => KeyValuePair.Create(name, i)).ToArray());
        Assert.True(map.TryGetValue("rEGION4pRODUCT2aMOUNT", out var value));
        Assert.Equal(42, value);
        foreach (var query in new[] { "", "Amount", "Product2Amount", "Region4Product2Number" })
            Assert.False(map.TryGetValue(query, out _));
    }

    [Fact]
    public void AmbiguousThreeCharacterProjectionsUseTheWholeName()
    {
        CheckNames(Enumerable.Range(0, 16).Select(i => Convert.ToString(i, 2).PadLeft(4, '0')).ToArray());
    }

    [Fact]
    public void SuffixHashVerifiesTheEntireNameAndHandlesShortQueries()
    {
        var entries = Enumerable.Range(0, 300)
            .Select(i => KeyValuePair.Create($"Field{i:D3}", i)).ToArray();
        var map = new PerfectStringDictionary<int>(entries);
        Assert.True(map.TryGetValue("fIELD123", out int value));
        Assert.Equal(123, value);
        foreach (var query in new[] { "", "a", "ab", "Other123", "Field999", "FIELD1234" })
            Assert.False(map.TryGetValue(query, out _));
    }

    [Fact]
    public void MatchingFollowsOrdinalIgnoreCaseForUnicodeAndPunctuation()
    {
        CheckNames(["ÅGE", "café", "Σ", "i", "İ", "ı", "s", "ſ", "漢字", "𐐀", "@", "`", "[", "{", "A\0B", ""]);
        CheckNames(["åäö", "äöå", "öåä", "aäö", "xöå", "xåä"]);
        Assert.Throws<ArgumentException>(() =>
            new PerfectStringDictionary<int>([new("Café", 1), new("CAFÉ", 2)]));
    }

    [Fact]
    public void EmptyAndNullKeysAreHandledExplicitly()
    {
        var empty = new PerfectStringDictionary<int>([]);
        Assert.Equal(0, empty.Count);
        Assert.False(empty.TryGetValue("test", out _));
        Assert.False(default(PerfectStringDictionary<int>).TryGetValue("test", out _));
        Assert.Throws<ArgumentNullException>(() => empty.TryGetValue(null!, out _));
        Assert.Throws<ArgumentNullException>(() => new PerfectStringDictionary<int>([new(null!, 1)]));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(5)]
    [InlineData(20)]
    [InlineData(64)]
    [InlineData(127)]
    [InlineData(256)]
    [InlineData(300)]
    public void NumberedSchemasResolveEveryName(int count) =>
        CheckNames(Enumerable.Range(0, count).Select(i => $"Property{i:D3}").ToArray());

    [Fact]
    public void ManyLayoutsMatchTheOrdinalIgnoreCaseReference()
    {
        var random = new Random(971);
        for (int repeat = 0; repeat < 50; repeat++)
        {
            string[] names = Enumerable.Range(0, random.Next(1, 301))
                .Select(i => $"CommonPrefix_{random.Next(32):X2}_{i:D3}_CommonSuffix").ToArray();
            random.Shuffle(names);
            CheckNames(names);
        }
    }

    private static void CheckNames(string[] names)
    {
        var reference = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (string name in names) reference.TryAdd(name, reference.Count);
        var map = new PerfectStringDictionary<int>(reference.ToArray());
        Assert.Equal(reference.Count, map.Count);
        foreach (string name in names)
        {
            foreach (string query in new[] { name, name.ToLowerInvariant(), name.ToUpperInvariant(), name + "!" })
            {
                Assert.Equal(reference.TryGetValue(query, out var expected), map.TryGetValue(query, out var actual));
                Assert.Equal(expected, actual);
            }
        }
    }
}
