using System.Collections.Frozen;
using BenchmarkDotNet.Attributes;
using FlexLib;

namespace PropertyFlex.Benchmarks;

// Compare only name resolution, including when the supplied strings are different instances.
[MemoryDiagnoser]
public class NameLookupBenchmarks
{
    private const int Count = 1024;
    private readonly string[] queries = new string[Count];
    private FrozenDictionary<string, (Type Type, nint Offset)> frozen = null!;
    private PerfectStringDictionary<(Type Type, nint Offset)> perfect;

    [Params(5, 20, 100, 300)]
    public int Size { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        string[] names = Size switch
        {
            20 => ["FirstName", "LastName", "Email", "City", "Country", "Address", "Age", "Title",
                   "EmployeeId", "Department", "ManagerId", "Role", "Salary", "Currency", "Active",
                   "StartDate", "EndDate", "Office", "Phone", "Team"],
            // All names have the same length and suffix, with differences in two positions.
            100 => Enumerable.Range(0, Size).Select(i => $"Region{i / 10}Product{i % 10}Amount").ToArray(),
            _ => Enumerable.Range(1, Size).Select(i => $"Property{i}").ToArray()
        };
        var entries = names.Select((name, index) =>
            KeyValuePair.Create(name, (typeof(int), (nint)(8 * index)))).ToArray();
        frozen = entries.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);
        perfect = new(entries);

        var random = new Random(3737);
        int expected = 0;
        for (int i = 0; i < queries.Length; i++)
        {
            int index = random.Next(names.Length);
            queries[i] = names[index].ToLowerInvariant();
            expected += index * 8;
        }
        if (Frozen() != expected || Perfect() != expected)
        {
            throw new InvalidOperationException("Incorrect name lookup.");
        }
    }

    [Benchmark(Baseline = true, OperationsPerInvoke = Count)]
    public int Frozen()
    {
        int sum = 0;
        foreach (var key in queries)
        {
            if (!frozen.TryGetValue(key, out var entry)) throw new KeyNotFoundException();
            sum += (int)entry.Offset;
        }
        return sum;
    }

    [Benchmark(OperationsPerInvoke = Count)]
    public int Perfect()
    {
        int sum = 0;
        foreach (var key in queries)
        {
            if (!perfect.TryGetValue(key, out var entry)) throw new KeyNotFoundException();
            sum += (int)entry.Offset;
        }
        return sum;
    }
}
