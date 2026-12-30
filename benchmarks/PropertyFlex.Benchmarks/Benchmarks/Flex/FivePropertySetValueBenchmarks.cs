using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using FlexRow = FlexLib.FivePropertyClass<int, double, string, System.Guid, long>;
using PlainRow = PropertyFlex.Benchmarks.TestFivePropertyClass<int, double, string, System.Guid, long>;

namespace PropertyFlex.Benchmarks;

[MemoryDiagnoser]
[CategoriesColumn]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
public class FivePropertySetValueBenchmarks : SetValueBenchmarkBase
{
    private readonly PlainRow[] plain = new PlainRow[Count];

    [GlobalSetup]
    public void Setup()
    {
        var registry = FiveProperties().Build();

        for (int i = 0; i < Count; i++)
        {
            plain[i] = new PlainRow(0, 0, string.Empty, Guid.Empty, 0);
            Expando[i] = ExpandoRows.From(plain[i]);
            Rows[i] = new FlexRow(0, 0, string.Empty, Guid.Empty, 0, registry);
        }

        Verify(CheckAll,
            (DirectSetInt, FlexSetInt, ExpandoSetInt),
            (DirectSetDouble, FlexSetDouble, ExpandoSetDouble),
            (DirectSetString, FlexSetString, ExpandoSetString),
            (DirectSetGuid, FlexSetGuid, ExpandoSetGuid),
            (DirectSetLong, FlexSetLong, ExpandoSetLong));
        Verify(CheckAll, (DirectSetAll, FlexSetAll, ExpandoSetAll));
    }

    private void CheckAll(Inputs values)
    {
        Check(values.IntValues, i => plain[i].Property1, Property1, i => (int)Expando[i].Property1);
        Check(values.DoubleValues, i => plain[i].Property2, Property2, i => (double)Expando[i].Property2);
        Check(values.StringValues, i => plain[i].Property3, Property3, i => (string)Expando[i].Property3);
        Check(values.GuidValues, i => plain[i].Property4, Property4, i => (Guid)Expando[i].Property4);
        Check(values.LongValues, i => plain[i].Property5, Property5, i => (long)Expando[i].Property5);
    }

    [Benchmark(Baseline = true, OperationsPerInvoke = Count), BenchmarkCategory("int")]
    public void DirectSetInt()
    {
        var values = NextInputs().IntValues;
        for (int i = 0; i < Count; i++) plain[i].Property1 = values[i];
    }

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("int")]
    public void FlexSetInt() => Set(Property1, NextInputs().IntValues);

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("int")]
    public void ExpandoSetInt()
    {
        var values = NextInputs().IntValues;
        for (int i = 0; i < Count; i++) Expando[i].Property1 = values[i];
    }

    [Benchmark(Baseline = true, OperationsPerInvoke = Count), BenchmarkCategory("double")]
    public void DirectSetDouble()
    {
        var values = NextInputs().DoubleValues;
        for (int i = 0; i < Count; i++) plain[i].Property2 = values[i];
    }

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("double")]
    public void FlexSetDouble() => Set(Property2, NextInputs().DoubleValues);

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("double")]
    public void ExpandoSetDouble()
    {
        var values = NextInputs().DoubleValues;
        for (int i = 0; i < Count; i++) Expando[i].Property2 = values[i];
    }

    [Benchmark(Baseline = true, OperationsPerInvoke = Count), BenchmarkCategory("string")]
    public void DirectSetString()
    {
        var values = NextInputs().StringValues;
        for (int i = 0; i < Count; i++) plain[i].Property3 = values[i];
    }

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("string")]
    public void FlexSetString() => Set(Property3, NextInputs().StringValues);

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("string")]
    public void ExpandoSetString()
    {
        var values = NextInputs().StringValues;
        for (int i = 0; i < Count; i++) Expando[i].Property3 = values[i];
    }

    [Benchmark(Baseline = true, OperationsPerInvoke = Count), BenchmarkCategory("Guid")]
    public void DirectSetGuid()
    {
        var values = NextInputs().GuidValues;
        for (int i = 0; i < Count; i++) plain[i].Property4 = values[i];
    }

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("Guid")]
    public void FlexSetGuid() => Set(Property4, NextInputs().GuidValues);

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("Guid")]
    public void ExpandoSetGuid()
    {
        var values = NextInputs().GuidValues;
        for (int i = 0; i < Count; i++) Expando[i].Property4 = values[i];
    }

    [Benchmark(Baseline = true, OperationsPerInvoke = Count), BenchmarkCategory("long")]
    public void DirectSetLong()
    {
        var values = NextInputs().LongValues;
        for (int i = 0; i < Count; i++) plain[i].Property5 = values[i];
    }

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("long")]
    public void FlexSetLong() => Set(Property5, NextInputs().LongValues);

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("long")]
    public void ExpandoSetLong()
    {
        var values = NextInputs().LongValues;
        for (int i = 0; i < Count; i++) Expando[i].Property5 = values[i];
    }

    // One operation here updates every property on one row.
    [Benchmark(Baseline = true, OperationsPerInvoke = Count), BenchmarkCategory("All")]
    public void DirectSetAll()
    {
        var values = NextInputs();
        for (int i = 0; i < Count; i++)
        {
            var row = plain[i];
            row.Property1 = values.IntValues[i];
            row.Property2 = values.DoubleValues[i];
            row.Property3 = values.StringValues[i];
            row.Property4 = values.GuidValues[i];
            row.Property5 = values.LongValues[i];
        }
    }

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("All")]
    public void FlexSetAll()
    {
        var values = NextInputs();
        for (int i = 0; i < Count; i++)
        {
            var row = Rows[i];
            row.SetValue(Property1, values.IntValues[i]);
            row.SetValue(Property2, values.DoubleValues[i]);
            row.SetValue(Property3, values.StringValues[i]);
            row.SetValue(Property4, values.GuidValues[i]);
            row.SetValue(Property5, values.LongValues[i]);
        }
    }

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("All")]
    public void ExpandoSetAll()
    {
        var values = NextInputs();
        for (int i = 0; i < Count; i++)
        {
            dynamic row = Expando[i];
            row.Property1 = values.IntValues[i];
            row.Property2 = values.DoubleValues[i];
            row.Property3 = values.StringValues[i];
            row.Property4 = values.GuidValues[i];
            row.Property5 = values.LongValues[i];
        }
    }
}
