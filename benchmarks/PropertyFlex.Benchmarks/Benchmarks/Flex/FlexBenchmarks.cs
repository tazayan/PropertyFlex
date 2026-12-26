using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using BenchmarkDotNet.Toolchains.Roslyn;
using FlexLib;

namespace PropertyFlex.Benchmarks;

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[GroupBenchmarksBy(BenchmarkDotNet.Configs.BenchmarkLogicalGroupRule.ByCategory)]
public class FlexBenchmarks
{
    private TestFivePropertyClass<int, double, string, Guid, long> testClass = null!;
    private Flex flexClass = null!;
    private Flex flexClass2 = null!;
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
        property1 = new FlexProperty<int>() { Name = "Property1", Id = 1 };
        property2 = new FlexProperty<double>() { Name = "Property2", Id = 2 };
        property3 = new FlexProperty<string>() { Name = "Property3", Id = 35 };
        property4 = new FlexProperty<Guid>() { Name = "Property4", Id = 41 };
        property5 = new FlexProperty<long>() { Name = "Property5", Id = 5 };

        var builder = FlexPropertyRegistry.Builder;
        builder.AddProperty(property1)
        .AddProperty(property2)
        .AddProperty(property3)
        .AddProperty(property4)
        .AddProperty(property5);
        setup = builder.Build();

        var builder2 = FlexPropertyRegistry2.Builder;
        builder2.AddProperty(property1)
        .AddProperty(property2)
        .AddProperty(property3)
        .AddProperty(property4)
        .AddProperty(property5);
        var setup2 = builder2.Build();

        flexClass = new FivePropertyClass<int, double, string, Guid, long>(1, 2.0, "3", Guid.NewGuid(), 5L, setup);
        flexClass2 = new FivePropertyClass<int, double, string, Guid, long>(1, 2.0, "3", Guid.NewGuid(), 5L, setup2);
    }

    // Property1 (int)
    [Benchmark(Baseline = true)]
    [BenchmarkCategory("GetInt")]
    public int TestClass_GetProperty1() => testClass.Property1;

    [Benchmark]
    [BenchmarkCategory("GetInt")]
    public int FlexClass_GetProperty1() => flexClass.GetValue(property1);

    [Benchmark]
    [BenchmarkCategory("GetInt")]
    public int FlexClassArray_GetProperty1() => flexClass2.GetValue(property1);

    // Property2 (double)
    [Benchmark(Baseline = true)]
    [BenchmarkCategory("GetDouble")]
    public double TestClass_GetProperty2() => testClass.Property2;

    [Benchmark]
    [BenchmarkCategory("GetDouble")]
    public double FlexClass_GetProperty2() => flexClass.GetValue(property2);


    [Benchmark]
    [BenchmarkCategory("GetDouble")]
    public double FlexClassArray_GetProperty2() => flexClass2.GetValue(property2);


    // Property3 (string)
    [Benchmark(Baseline = true)]
    [BenchmarkCategory("GetString")]
    public string TestClass_GetProperty3() => testClass.Property3;

    [Benchmark]
    [BenchmarkCategory("GetString")]
    public string FlexClass_GetProperty3() => flexClass.GetValue(property3);

    [Benchmark]
    [BenchmarkCategory("GetString")]
    public string FlexClassArray_GetProperty3() => flexClass2.GetValue(property3);

    // Property4 (Guid)
    [Benchmark(Baseline = true)]
    [BenchmarkCategory("GetGuid")]
    public Guid TestClass_GetProperty4() => testClass.Property4;

    [Benchmark]
    [BenchmarkCategory("GetGuid")]
    public Guid FlexClass_GetProperty4() => flexClass.GetValue(property4);

    [Benchmark]
    [BenchmarkCategory("GetGuid")]
    public Guid FlexClassArray_GetProperty4() => flexClass2.GetValue(property4);

    // Property5 (long)
    [Benchmark(Baseline = true)]
    [BenchmarkCategory("GetLong")]
    public long TestClass_GetProperty5() => testClass.Property5;

    [Benchmark]
    [BenchmarkCategory("GetLong")]
    public long FlexClass_GetProperty5() => flexClass.GetValue(property5);

    [Benchmark]
    [BenchmarkCategory("GetLong")]
    public long FlexClassArray_GetProperty5() => flexClass2.GetValue(property5);
}