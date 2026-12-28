using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using FlexLib;
using FlexRow = FlexLib.TenPropertyClass<int, double, string, System.Guid, long, float, bool, decimal, System.DateTime, short>;
using PlainRow = PropertyFlex.Benchmarks.TestTenPropertyClass<int, double, string, System.Guid, long, float, bool, decimal, System.DateTime, short>;

namespace PropertyFlex.Benchmarks;

[MemoryDiagnoser]
[CategoriesColumn]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
public class TenPropertyBenchmarks
{
    private const int Count = 1024;
    private readonly PlainRow[] plain = new PlainRow[Count];
    private readonly Flex[] rows = new Flex[Count];

    private readonly FlexProperty<int> property1 = new() { Name = "Property1", Id = 0 };
    private readonly FlexProperty<double> property2 = new() { Name = "Property2", Id = 1 };
    private readonly FlexProperty<string> property3 = new() { Name = "Property3", Id = 2 };
    private readonly FlexProperty<Guid> property4 = new() { Name = "Property4", Id = 3 };
    private readonly FlexProperty<long> property5 = new() { Name = "Property5", Id = 4 };
    private readonly FlexProperty<float> property6 = new() { Name = "Property6", Id = 5 };
    private readonly FlexProperty<bool> property7 = new() { Name = "Property7", Id = 6 };
    private readonly FlexProperty<decimal> property8 = new() { Name = "Property8", Id = 7 };
    private readonly FlexProperty<DateTime> property9 = new() { Name = "Property9", Id = 8 };
    private readonly FlexProperty<short> property10 = new() { Name = "Property10", Id = 9 };

    // Consume the complete value on both paths, without hashing, boxing or formatting it.
    private readonly int[] intValues = new int[Count];
    private readonly double[] doubleValues = new double[Count];
    private readonly string[] stringValues = new string[Count];
    private readonly Guid[] guidValues = new Guid[Count];
    private readonly long[] longValues = new long[Count];
    private readonly float[] floatValues = new float[Count];
    private readonly bool[] boolValues = new bool[Count];
    private readonly decimal[] decimalValues = new decimal[Count];
    private readonly DateTime[] dateTimeValues = new DateTime[Count];
    private readonly short[] shortValues = new short[Count];

    [GlobalSetup]
    public void Setup()
    {
        var registry = FlexPropertyRegistry.Builder
            .AddProperty(property1).AddProperty(property2).AddProperty(property3)
            .AddProperty(property4).AddProperty(property5).AddProperty(property6)
            .AddProperty(property7).AddProperty(property8).AddProperty(property9)
            .AddProperty(property10).Build();

        for (int i = 0; i < Count; i++)
        {
            var row = new PlainRow(i, i + 0.25, $"Row {i}", new Guid(i, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10),
                5_000_000_000L + i, i + 0.5f, (i & 1) == 0, i + 0.75m, DateTime.UnixEpoch.AddDays(i), (short)(i - 512));
            plain[i] = row;
            rows[i] = new FlexRow(row.Property1, row.Property2, row.Property3, row.Property4, row.Property5,
                row.Property6, row.Property7, row.Property8, row.Property9, row.Property10, registry);
        }

        Verify(DirectInt, FlexInt);
        Verify(DirectDouble, FlexDouble);
        Verify(DirectString, FlexString);
        Verify(DirectGuid, FlexGuid);
        Verify(DirectLong, FlexLong);
        Verify(DirectFloat, FlexFloat);
        Verify(DirectBool, FlexBool);
        Verify(DirectDecimal, FlexDecimal);
        Verify(DirectDateTime, FlexDateTime);
        Verify(DirectShort, FlexShort);
    }

    private static void Verify<T>(Func<T[]> direct, Func<T[]> flex)
    {
        // Each pair shares its output array. Take a snapshot before the second read.
        T[] expected = direct().ToArray();
        if (!expected.AsSpan().SequenceEqual(flex()))
        {
            throw new InvalidOperationException($"Incorrect {typeof(T).Name} property read.");
        }
    }

    [Benchmark(Baseline = true, OperationsPerInvoke = Count), BenchmarkCategory("int")]
    public int[] DirectInt()
    {
        var output = intValues;
        for (int i = 0; i < Count; i++) output[i] = plain[i].Property1;
        return output;
    }

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("int")]
    public int[] FlexInt()
    {
        var output = intValues;
        for (int i = 0; i < Count; i++) output[i] = rows[i].GetValue(property1);
        return output;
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
        for (int i = 0; i < Count; i++) output[i] = rows[i].GetValue(property2);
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
        for (int i = 0; i < Count; i++) output[i] = rows[i].GetValue(property3);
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
        for (int i = 0; i < Count; i++) output[i] = rows[i].GetValue(property4);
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
        for (int i = 0; i < Count; i++) output[i] = rows[i].GetValue(property5);
        return output;
    }

    [Benchmark(Baseline = true, OperationsPerInvoke = Count), BenchmarkCategory("float")]
    public float[] DirectFloat()
    {
        var output = floatValues;
        for (int i = 0; i < Count; i++) output[i] = plain[i].Property6;
        return output;
    }

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("float")]
    public float[] FlexFloat()
    {
        var output = floatValues;
        for (int i = 0; i < Count; i++) output[i] = rows[i].GetValue(property6);
        return output;
    }

    [Benchmark(Baseline = true, OperationsPerInvoke = Count), BenchmarkCategory("bool")]
    public bool[] DirectBool()
    {
        var output = boolValues;
        for (int i = 0; i < Count; i++) output[i] = plain[i].Property7;
        return output;
    }

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("bool")]
    public bool[] FlexBool()
    {
        var output = boolValues;
        for (int i = 0; i < Count; i++) output[i] = rows[i].GetValue(property7);
        return output;
    }

    [Benchmark(Baseline = true, OperationsPerInvoke = Count), BenchmarkCategory("decimal")]
    public decimal[] DirectDecimal()
    {
        var output = decimalValues;
        for (int i = 0; i < Count; i++) output[i] = plain[i].Property8;
        return output;
    }

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("decimal")]
    public decimal[] FlexDecimal()
    {
        var output = decimalValues;
        for (int i = 0; i < Count; i++) output[i] = rows[i].GetValue(property8);
        return output;
    }

    [Benchmark(Baseline = true, OperationsPerInvoke = Count), BenchmarkCategory("DateTime")]
    public DateTime[] DirectDateTime()
    {
        var output = dateTimeValues;
        for (int i = 0; i < Count; i++) output[i] = plain[i].Property9;
        return output;
    }

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("DateTime")]
    public DateTime[] FlexDateTime()
    {
        var output = dateTimeValues;
        for (int i = 0; i < Count; i++) output[i] = rows[i].GetValue(property9);
        return output;
    }

    [Benchmark(Baseline = true, OperationsPerInvoke = Count), BenchmarkCategory("short")]
    public short[] DirectShort()
    {
        var output = shortValues;
        for (int i = 0; i < Count; i++) output[i] = plain[i].Property10;
        return output;
    }

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("short")]
    public short[] FlexShort()
    {
        var output = shortValues;
        for (int i = 0; i < Count; i++) output[i] = rows[i].GetValue(property10);
        return output;
    }
}
