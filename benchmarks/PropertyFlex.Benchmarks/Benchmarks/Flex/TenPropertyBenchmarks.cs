using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using FlexLib;
using FlexRow = FlexLib.TenPropertyClass<int, double, string, System.Guid, long, float, bool, decimal, System.DateTime, short>;
using Snapshot = (int, double, string, System.Guid, long, float, bool, decimal, System.DateTime, short);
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
    private readonly dynamic[] expando = new dynamic[Count];
    private readonly Snapshot[] snapshots = new Snapshot[Count];

    private readonly FlexProperty<int> property1 = new("Property1");
    private readonly FlexProperty<double> property2 = new("Property2");
    private readonly FlexProperty<string> property3 = new("Property3");
    private readonly FlexProperty<Guid> property4 = new("Property4");
    private readonly FlexProperty<long> property5 = new("Property5");
    private readonly FlexProperty<float> property6 = new("Property6");
    private readonly FlexProperty<bool> property7 = new("Property7");
    private readonly FlexProperty<decimal> property8 = new("Property8");
    private readonly FlexProperty<DateTime> property9 = new("Property9");
    private readonly FlexProperty<short> property10 = new("Property10");

    // Use the same typed output buffers for all three implementations.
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
            expando[i] = ExpandoRows.From(row);
            rows[i] = new FlexRow(row.Property1, row.Property2, row.Property3, row.Property4, row.Property5,
                row.Property6, row.Property7, row.Property8, row.Property9, row.Property10, registry);
        }

        ExpandoRows.VerifyReads(DirectInt, FlexInt, ExpandoInt);
        ExpandoRows.VerifyReads(DirectDouble, FlexDouble, ExpandoDouble);
        ExpandoRows.VerifyReads(DirectString, FlexString, ExpandoString);
        ExpandoRows.VerifyReads(DirectGuid, FlexGuid, ExpandoGuid);
        ExpandoRows.VerifyReads(DirectLong, FlexLong, ExpandoLong);
        ExpandoRows.VerifyReads(DirectFloat, FlexFloat, ExpandoFloat);
        ExpandoRows.VerifyReads(DirectBool, FlexBool, ExpandoBool);
        ExpandoRows.VerifyReads(DirectDecimal, FlexDecimal, ExpandoDecimal);
        ExpandoRows.VerifyReads(DirectDateTime, FlexDateTime, ExpandoDateTime);
        ExpandoRows.VerifyReads(DirectShort, FlexShort, ExpandoShort);
        ExpandoRows.VerifyReads(DirectGetAll, FlexGetAll, ExpandoGetAll);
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

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("int")]
    public int[] ExpandoInt()
    {
        var output = intValues;
        for (int i = 0; i < Count; i++) output[i] = (int)expando[i].Property1;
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
        for (int i = 0; i < Count; i++) output[i] = rows[i].GetValue(property3);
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
        for (int i = 0; i < Count; i++) output[i] = rows[i].GetValue(property4);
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
        for (int i = 0; i < Count; i++) output[i] = rows[i].GetValue(property5);
        return output;
    }

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("long")]
    public long[] ExpandoLong()
    {
        var output = longValues;
        for (int i = 0; i < Count; i++) output[i] = (long)expando[i].Property5;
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

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("float")]
    public float[] ExpandoFloat()
    {
        var output = floatValues;
        for (int i = 0; i < Count; i++) output[i] = (float)expando[i].Property6;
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

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("bool")]
    public bool[] ExpandoBool()
    {
        var output = boolValues;
        for (int i = 0; i < Count; i++) output[i] = (bool)expando[i].Property7;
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

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("decimal")]
    public decimal[] ExpandoDecimal()
    {
        var output = decimalValues;
        for (int i = 0; i < Count; i++) output[i] = (decimal)expando[i].Property8;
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

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("DateTime")]
    public DateTime[] ExpandoDateTime()
    {
        var output = dateTimeValues;
        for (int i = 0; i < Count; i++) output[i] = (DateTime)expando[i].Property9;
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

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("short")]
    public short[] ExpandoShort()
    {
        var output = shortValues;
        for (int i = 0; i < Count; i++) output[i] = (short)expando[i].Property10;
        return output;
    }

    [Benchmark(Baseline = true, OperationsPerInvoke = Count), BenchmarkCategory("All")]
    public Snapshot[] DirectGetAll()
    {
        for (int i = 0; i < Count; i++)
        {
            var row = plain[i];
            snapshots[i] = (row.Property1, row.Property2, row.Property3,
                row.Property4, row.Property5, row.Property6,
                row.Property7, row.Property8, row.Property9,
                row.Property10);
        }
        return snapshots;
    }

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("All")]
    public Snapshot[] FlexGetAll()
    {
        for (int i = 0; i < Count; i++)
        {
            var row = rows[i];
            snapshots[i] = (row.GetValue(property1), row.GetValue(property2), row.GetValue(property3),
                row.GetValue(property4), row.GetValue(property5), row.GetValue(property6),
                row.GetValue(property7), row.GetValue(property8), row.GetValue(property9),
                row.GetValue(property10));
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
                (Guid)row.Property4, (long)row.Property5, (float)row.Property6,
                (bool)row.Property7, (decimal)row.Property8, (DateTime)row.Property9,
                (short)row.Property10);
        }
        return snapshots;
    }
}
