using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using FlexLib;
using Snapshot = (int, double, string, System.Guid, long);
using PlainRow = PropertyFlex.Benchmarks.TestFivePropertyClass<int, double, string, System.Guid, long>;
using FlexRow = FlexLib.FivePropertyClass<int, double, string, System.Guid, long>;

namespace PropertyFlex.Benchmarks;

// Read different objects so the direct getter has measurable work after harness overhead.
[MemoryDiagnoser]
[CategoriesColumn]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
public class FlexBatchBenchmarks
{
    private const int Count = 1024;
    private readonly PlainRow[] plain = new PlainRow[Count];
    private readonly Flex[] byName = new Flex[Count];
    private readonly dynamic[] expando = new dynamic[Count];
    private readonly Snapshot[] snapshots = new Snapshot[Count];
    private readonly FlexProperty<int> property1 = new("Property1");
    private readonly FlexProperty<double> property2 = new("Property2");
    private readonly FlexProperty<string> property3 = new("Property3");
    private readonly FlexProperty<Guid> property4 = new("Property4");
    private readonly FlexProperty<long> property5 = new("Property5");

    private readonly double[] doubleValues = new double[Count];
    private readonly string[] stringValues = new string[Count];
    private readonly Guid[] guidValues = new Guid[Count];
    private readonly long[] longValues = new long[Count];

    [GlobalSetup]
    public void Setup()
    {
        var names = FlexPropertyRegistry.Builder
            .AddProperty(property1)
            .AddProperty(property2)
            .AddProperty(property3)
            .AddProperty(property4)
            .AddProperty(property5)
            .Build();

        for (int i = 0; i < Count; i++)
        {
            var row = new PlainRow(i, i + 0.25, $"Row {i}", new Guid(i, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10),
                5_000_000_000L + i);
            plain[i] = row;
            byName[i] = new FlexRow(row.Property1, row.Property2, row.Property3, row.Property4, row.Property5, names);
            expando[i] = ExpandoRows.From(row);
        }

        const int expected = Count * (Count - 1) / 2;
        if (Direct() != expected || ByName() != expected || Expando() != expected)
            throw new InvalidOperationException("Incorrect integer sum.");

        ExpandoRows.VerifyReads(DirectDouble, FlexDouble, ExpandoDouble);
        ExpandoRows.VerifyReads(DirectString, FlexString, ExpandoString);
        ExpandoRows.VerifyReads(DirectGuid, FlexGuid, ExpandoGuid);
        ExpandoRows.VerifyReads(DirectLong, FlexLong, ExpandoLong);
        ExpandoRows.VerifyReads(DirectGetAll, FlexGetAll, ExpandoGetAll);
    }

    [Benchmark(Baseline = true, OperationsPerInvoke = Count), BenchmarkCategory("int")]
    public int Direct()
    {
        int sum = 0;
        foreach (var row in plain)
        {
            sum += row.Property1;
        }
        return sum;
    }

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("int")]
    public int ByName()
    {
        int sum = 0;
        foreach (var row in byName)
        {
            sum += row.GetValue(property1);
        }
        return sum;
    }

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("int")]
    public int Expando()
    {
        int sum = 0;
        foreach (dynamic row in expando)
        {
            sum += (int)row.Property1;
        }
        return sum;
    }

    [Benchmark(Baseline = true, OperationsPerInvoke = Count), BenchmarkCategory("double")]
    public double[] DirectDouble()
    {
        var output = doubleValues;
        for (int i = 0; i < Count; i++) output[i] = plain[i].Property2;
        return output;
    }

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("double")]
    public double[] FlexDouble()
    {
        var output = doubleValues;
        for (int i = 0; i < Count; i++) output[i] = byName[i].GetValue(property2);
        return output;
    }

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("double")]
    public double[] ExpandoDouble()
    {
        var output = doubleValues;
        for (int i = 0; i < Count; i++) output[i] = (double)expando[i].Property2;
        return output;
    }

    [Benchmark(Baseline = true, OperationsPerInvoke = Count), BenchmarkCategory("string")]
    public string[] DirectString()
    {
        var output = stringValues;
        for (int i = 0; i < Count; i++) output[i] = plain[i].Property3;
        return output;
    }

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("string")]
    public string[] FlexString()
    {
        var output = stringValues;
        for (int i = 0; i < Count; i++) output[i] = byName[i].GetValue(property3);
        return output;
    }

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("string")]
    public string[] ExpandoString()
    {
        var output = stringValues;
        for (int i = 0; i < Count; i++) output[i] = (string)expando[i].Property3;
        return output;
    }

    [Benchmark(Baseline = true, OperationsPerInvoke = Count), BenchmarkCategory("Guid")]
    public Guid[] DirectGuid()
    {
        var output = guidValues;
        for (int i = 0; i < Count; i++) output[i] = plain[i].Property4;
        return output;
    }

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("Guid")]
    public Guid[] FlexGuid()
    {
        var output = guidValues;
        for (int i = 0; i < Count; i++) output[i] = byName[i].GetValue(property4);
        return output;
    }

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("Guid")]
    public Guid[] ExpandoGuid()
    {
        var output = guidValues;
        for (int i = 0; i < Count; i++) output[i] = (Guid)expando[i].Property4;
        return output;
    }

    [Benchmark(Baseline = true, OperationsPerInvoke = Count), BenchmarkCategory("long")]
    public long[] DirectLong()
    {
        var output = longValues;
        for (int i = 0; i < Count; i++) output[i] = plain[i].Property5;
        return output;
    }

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("long")]
    public long[] FlexLong()
    {
        var output = longValues;
        for (int i = 0; i < Count; i++) output[i] = byName[i].GetValue(property5);
        return output;
    }

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("long")]
    public long[] ExpandoLong()
    {
        var output = longValues;
        for (int i = 0; i < Count; i++) output[i] = (long)expando[i].Property5;
        return output;
    }

    [Benchmark(Baseline = true, OperationsPerInvoke = Count), BenchmarkCategory("All")]
    public Snapshot[] DirectGetAll()
    {
        for (int i = 0; i < Count; i++)
        {
            var row = plain[i];
            snapshots[i] = (row.Property1, row.Property2, row.Property3,
                row.Property4, row.Property5);
        }
        return snapshots;
    }

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("All")]
    public Snapshot[] FlexGetAll()
    {
        for (int i = 0; i < Count; i++)
        {
            var row = byName[i];
            snapshots[i] = (row.GetValue(property1), row.GetValue(property2), row.GetValue(property3),
                row.GetValue(property4), row.GetValue(property5));
        }
        return snapshots;
    }

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("All")]
    public Snapshot[] ExpandoGetAll()
    {
        for (int i = 0; i < Count; i++)
        {
            dynamic row = expando[i];
            snapshots[i] = ((int)row.Property1, (double)row.Property2, (string)row.Property3,
                (Guid)row.Property4, (long)row.Property5);
        }
        return snapshots;
    }
}
