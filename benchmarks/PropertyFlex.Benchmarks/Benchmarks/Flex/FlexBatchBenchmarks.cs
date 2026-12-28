using BenchmarkDotNet.Attributes;
using FlexLib;
using PlainRow = PropertyFlex.Benchmarks.TestFivePropertyClass<int, double, string, System.Guid, long>;
using FlexRow = FlexLib.FivePropertyClass<int, double, string, System.Guid, long>;

namespace PropertyFlex.Benchmarks;

// Read different objects so the direct getter has measurable work after harness overhead.
[MemoryDiagnoser]
public class FlexBatchBenchmarks
{
    private const int Count = 1024;
    private readonly PlainRow[] plain = new PlainRow[Count];
    private readonly Flex[] byName = new Flex[Count];
    private readonly FlexProperty<int> property1 = new() { Name = "Property1", Id = 0 };
    private readonly FlexProperty<double> property2 = new() { Name = "Property2", Id = 1 };
    private readonly FlexProperty<string> property3 = new() { Name = "Property3", Id = 2 };
    private readonly FlexProperty<Guid> property4 = new() { Name = "Property4", Id = 3 };
    private readonly FlexProperty<long> property5 = new() { Name = "Property5", Id = 4 };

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
            plain[i] = new PlainRow(i, 2, "3", Guid.Empty, 5);
            byName[i] = new FlexRow(i, 2, "3", Guid.Empty, 5, names);
        }
    }

    [Benchmark(Baseline = true, OperationsPerInvoke = Count)]
    public int Direct()
    {
        int sum = 0;
        foreach (var row in plain)
        {
            sum += row.Property1;
        }
        return sum;
    }

    [Benchmark(OperationsPerInvoke = Count)]
    public int ByName()
    {
        int sum = 0;
        foreach (var row in byName)
        {
            sum += row.GetValue(property1);
        }
        return sum;
    }
}
