using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using FlexRow = FlexLib.TenPropertyClass<int, double, string, System.Guid, long, float, bool, decimal, System.DateTime, short>;
using PlainRow = PropertyFlex.Benchmarks.TestTenPropertyClass<int, double, string, System.Guid, long, float, bool, decimal, System.DateTime, short>;

namespace PropertyFlex.Benchmarks;

[MemoryDiagnoser]
[CategoriesColumn]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
public class TenPropertySetValueBenchmarks : SetValueBenchmarkBase
{
    private readonly PlainRow[] plain = new PlainRow[Count];

    [GlobalSetup]
    public void Setup()
    {
        var registry = FiveProperties()
            .AddProperty(Property6).AddProperty(Property7).AddProperty(Property8)
            .AddProperty(Property9).AddProperty(Property10).Build();

        for (int i = 0; i < Count; i++)
        {
            plain[i] = new PlainRow(0, 0, string.Empty, Guid.Empty, 0, 0, false, 0, default, 0);
            Expando[i] = ExpandoRows.From(plain[i]);
            Rows[i] = new FlexRow(0, 0, string.Empty, Guid.Empty, 0, 0, false, 0, default, 0, registry);
        }

        Verify(CheckAll,
            (DirectSetInt, FlexSetInt, ExpandoSetInt),
            (DirectSetDouble, FlexSetDouble, ExpandoSetDouble),
            (DirectSetString, FlexSetString, ExpandoSetString),
            (DirectSetGuid, FlexSetGuid, ExpandoSetGuid),
            (DirectSetLong, FlexSetLong, ExpandoSetLong),
            (DirectSetFloat, FlexSetFloat, ExpandoSetFloat),
            (DirectSetBool, FlexSetBool, ExpandoSetBool),
            (DirectSetDecimal, FlexSetDecimal, ExpandoSetDecimal),
            (DirectSetDateTime, FlexSetDateTime, ExpandoSetDateTime),
            (DirectSetShort, FlexSetShort, ExpandoSetShort));
        Verify(CheckAll, (DirectSetAll, FlexSetAll, ExpandoSetAll));
    }

    private void CheckAll(Inputs values)
    {
        Check(values.IntValues, i => plain[i].Property1, Property1, i => (int)Expando[i].Property1);
        Check(values.DoubleValues, i => plain[i].Property2, Property2, i => (double)Expando[i].Property2);
        Check(values.StringValues, i => plain[i].Property3, Property3, i => (string)Expando[i].Property3);
        Check(values.GuidValues, i => plain[i].Property4, Property4, i => (Guid)Expando[i].Property4);
        Check(values.LongValues, i => plain[i].Property5, Property5, i => (long)Expando[i].Property5);
        Check(values.FloatValues, i => plain[i].Property6, Property6, i => (float)Expando[i].Property6);
        Check(values.BoolValues, i => plain[i].Property7, Property7, i => (bool)Expando[i].Property7);
        Check(values.DecimalValues, i => plain[i].Property8, Property8, i => (decimal)Expando[i].Property8);
        Check(values.DateTimeValues, i => plain[i].Property9, Property9, i => (DateTime)Expando[i].Property9);
        Check(values.ShortValues, i => plain[i].Property10, Property10, i => (short)Expando[i].Property10);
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

    [Benchmark(Baseline = true, OperationsPerInvoke = Count), BenchmarkCategory("float")]
    public void DirectSetFloat()
    {
        var values = NextInputs().FloatValues;
        for (int i = 0; i < Count; i++) plain[i].Property6 = values[i];
    }

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("float")]
    public void FlexSetFloat() => Set(Property6, NextInputs().FloatValues);

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("float")]
    public void ExpandoSetFloat()
    {
        var values = NextInputs().FloatValues;
        for (int i = 0; i < Count; i++) Expando[i].Property6 = values[i];
    }

    [Benchmark(Baseline = true, OperationsPerInvoke = Count), BenchmarkCategory("bool")]
    public void DirectSetBool()
    {
        var values = NextInputs().BoolValues;
        for (int i = 0; i < Count; i++) plain[i].Property7 = values[i];
    }

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("bool")]
    public void FlexSetBool() => Set(Property7, NextInputs().BoolValues);

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("bool")]
    public void ExpandoSetBool()
    {
        var values = NextInputs().BoolValues;
        for (int i = 0; i < Count; i++) Expando[i].Property7 = values[i];
    }

    [Benchmark(Baseline = true, OperationsPerInvoke = Count), BenchmarkCategory("decimal")]
    public void DirectSetDecimal()
    {
        var values = NextInputs().DecimalValues;
        for (int i = 0; i < Count; i++) plain[i].Property8 = values[i];
    }

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("decimal")]
    public void FlexSetDecimal() => Set(Property8, NextInputs().DecimalValues);

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("decimal")]
    public void ExpandoSetDecimal()
    {
        var values = NextInputs().DecimalValues;
        for (int i = 0; i < Count; i++) Expando[i].Property8 = values[i];
    }

    [Benchmark(Baseline = true, OperationsPerInvoke = Count), BenchmarkCategory("DateTime")]
    public void DirectSetDateTime()
    {
        var values = NextInputs().DateTimeValues;
        for (int i = 0; i < Count; i++) plain[i].Property9 = values[i];
    }

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("DateTime")]
    public void FlexSetDateTime() => Set(Property9, NextInputs().DateTimeValues);

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("DateTime")]
    public void ExpandoSetDateTime()
    {
        var values = NextInputs().DateTimeValues;
        for (int i = 0; i < Count; i++) Expando[i].Property9 = values[i];
    }

    [Benchmark(Baseline = true, OperationsPerInvoke = Count), BenchmarkCategory("short")]
    public void DirectSetShort()
    {
        var values = NextInputs().ShortValues;
        for (int i = 0; i < Count; i++) plain[i].Property10 = values[i];
    }

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("short")]
    public void FlexSetShort() => Set(Property10, NextInputs().ShortValues);

    [Benchmark(OperationsPerInvoke = Count), BenchmarkCategory("short")]
    public void ExpandoSetShort()
    {
        var values = NextInputs().ShortValues;
        for (int i = 0; i < Count; i++) Expando[i].Property10 = values[i];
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
            row.Property6 = values.FloatValues[i];
            row.Property7 = values.BoolValues[i];
            row.Property8 = values.DecimalValues[i];
            row.Property9 = values.DateTimeValues[i];
            row.Property10 = values.ShortValues[i];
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
            row.SetValue(Property6, values.FloatValues[i]);
            row.SetValue(Property7, values.BoolValues[i]);
            row.SetValue(Property8, values.DecimalValues[i]);
            row.SetValue(Property9, values.DateTimeValues[i]);
            row.SetValue(Property10, values.ShortValues[i]);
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
            row.Property6 = values.FloatValues[i];
            row.Property7 = values.BoolValues[i];
            row.Property8 = values.DecimalValues[i];
            row.Property9 = values.DateTimeValues[i];
            row.Property10 = values.ShortValues[i];
        }
    }
}
