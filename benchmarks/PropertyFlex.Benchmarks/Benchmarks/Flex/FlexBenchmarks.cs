using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using FlexLib;

namespace PropertyFlex.Benchmarks;

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[GroupBenchmarksBy(BenchmarkDotNet.Configs.BenchmarkLogicalGroupRule.ByCategory)]
public class FlexBenchmarks
{
    private TestFivePropertyClass<int, double, string, Guid, long> testClass = null!;
    private Flex flexClass = null!;
    private dynamic expando = null!;
    private FlexPropertyRegistry setup = null!;
    private FlexProperty<int> property1 = null!;
    private FlexProperty<double> property2 = null!;
    private FlexProperty<string> property3 = null!;
    private FlexProperty<Guid> property4 = null!;
    private FlexProperty<long> property5 = null!;

    [GlobalSetup]
    public void Setup()
    {
        testClass = new(1, 2.0, "3", Guid.NewGuid(), 5L);
        property1 = new FlexProperty<int>("Property1");
        property2 = new FlexProperty<double>("Property2");
        property3 = new FlexProperty<string>("Property3");
        property4 = new FlexProperty<Guid>("Property4");
        property5 = new FlexProperty<long>("Property5");

        var builder = FlexPropertyRegistry.Builder;
        builder.AddProperty(property1)
        .AddProperty(property2)
        .AddProperty(property3)
        .AddProperty(property4)
        .AddProperty(property5);
        setup = builder.Build();

        flexClass = new FivePropertyClass<int, double, string, Guid, long>(testClass.Property1,
            testClass.Property2, testClass.Property3, testClass.Property4, testClass.Property5, setup);
        expando = ExpandoRows.From(testClass);

        if (Expando_GetProperty1() != testClass.Property1 || Expando_GetProperty2() != testClass.Property2 ||
            Expando_GetProperty3() != testClass.Property3 || Expando_GetProperty4() != testClass.Property4 ||
            Expando_GetProperty5() != testClass.Property5)
        {
            throw new InvalidOperationException("Incorrect ExpandoObject read.");
        }
    }

    // Property1 (int)
    [Benchmark(Baseline = true)]
    [BenchmarkCategory("GetInt")]
    public int Class_GetProperty1() => testClass.Property1;

    [Benchmark]
    [BenchmarkCategory("GetInt")]
    public int Flex_GetProperty1() => flexClass.GetValue(property1);

    [Benchmark]
    [BenchmarkCategory("GetInt")]
    public int Expando_GetProperty1() => (int)expando.Property1;

    // Property2 (double)
    [Benchmark(Baseline = true)]
    [BenchmarkCategory("GetDouble")]
    public double Class_GetProperty2() => testClass.Property2;

    [Benchmark]
    [BenchmarkCategory("GetDouble")]
    public double Flex_GetProperty2() => flexClass.GetValue(property2);

    [Benchmark]
    [BenchmarkCategory("GetDouble")]
    public double Expando_GetProperty2() => (double)expando.Property2;

    // Property3 (string)
    [Benchmark(Baseline = true)]
    [BenchmarkCategory("GetString")]
    public string Class_GetProperty3() => testClass.Property3;

    [Benchmark]
    [BenchmarkCategory("GetString")]
    public string Flex_GetProperty3() => flexClass.GetValue(property3);

    [Benchmark]
    [BenchmarkCategory("GetString")]
    public string Expando_GetProperty3() => (string)expando.Property3;

    // Property4 (Guid)
    [Benchmark(Baseline = true)]
    [BenchmarkCategory("GetGuid")]
    public Guid Test_GetProperty4() => testClass.Property4;

    [Benchmark]
    [BenchmarkCategory("GetGuid")]
    public Guid Flex_GetProperty4() => flexClass.GetValue(property4);

    [Benchmark]
    [BenchmarkCategory("GetGuid")]
    public Guid Expando_GetProperty4() => (Guid)expando.Property4;

    // Property5 (long)
    [Benchmark(Baseline = true)]
    [BenchmarkCategory("GetLong")]
    public long Test_GetProperty5() => testClass.Property5;

    [Benchmark]
    [BenchmarkCategory("GetLong")]
    public long Flex_GetProperty5() => flexClass.GetValue(property5);

    [Benchmark]
    [BenchmarkCategory("GetLong")]
    public long Expando_GetProperty5() => (long)expando.Property5;
}
