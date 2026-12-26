using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;

using FlexLib;

namespace PropertyFlex.Benchmarks;

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[GroupBenchmarksBy(BenchmarkDotNet.Configs.BenchmarkLogicalGroupRule.ByCategory)]
public class ValueContainerBenchmarks
{
    private FlexValueContainer _valueContainer;
    private FlexValueContainer _valueContainer2;
    private AlternativeValueContainer _altContainer;
    private AlternativeValueContainer _altContainer2;

    private readonly long _longValue = 123456789L;
    private readonly double _doubleValue = 3.14159265359;
    private readonly decimal _decimalValue = 123456.789m;
    private readonly Guid _guidValue = Guid.NewGuid();
    private readonly DateTime _dateTimeValue = DateTime.Now;
    private readonly DateTimeOffset _dateTimeOffsetValue = DateTimeOffset.Now;
    private readonly string _stringValue = "Hello, World!";

    [GlobalSetup]
    public void Setup()
    {
        _valueContainer = FlexValueContainer.FromLong(_longValue);
        _valueContainer2 = FlexValueContainer.FromLong(_longValue);
        _altContainer = AlternativeValueContainer.FromLong(_longValue);
        _altContainer2 = AlternativeValueContainer.FromLong(_longValue);
    }

    #region Creation - Long

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Creation_Long")]
    public FlexValueContainer ValueContainer_Create_Long()
    {
        return FlexValueContainer.FromLong(_longValue);
    }

    [Benchmark]
    [BenchmarkCategory("Creation_Long")]
    public AlternativeValueContainer Alternative_Create_Long()
    {
        return AlternativeValueContainer.FromLong(_longValue);
    }

    #endregion

    #region Creation - Double

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Creation_Double")]
    public FlexValueContainer ValueContainer_Create_Double()
    {
        return FlexValueContainer.FromDouble(_doubleValue);
    }

    [Benchmark]
    [BenchmarkCategory("Creation_Double")]
    public AlternativeValueContainer Alternative_Create_Double()
    {
        return AlternativeValueContainer.FromDouble(_doubleValue);
    }

    #endregion

    #region Creation - Decimal

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Creation_Decimal")]
    public FlexValueContainer ValueContainer_Create_Decimal()
    {
        return FlexValueContainer.FromDecimal(_decimalValue);
    }

    [Benchmark]
    [BenchmarkCategory("Creation_Decimal")]
    public AlternativeValueContainer Alternative_Create_Decimal()
    {
        return AlternativeValueContainer.FromDecimal(_decimalValue);
    }

    #endregion

    #region Creation - Guid

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Creation_Guid")]
    public FlexValueContainer ValueContainer_Create_Guid()
    {
        return FlexValueContainer.FromGuid(_guidValue);
    }

    [Benchmark]
    [BenchmarkCategory("Creation_Guid")]
    public AlternativeValueContainer Alternative_Create_Guid()
    {
        return AlternativeValueContainer.FromGuid(_guidValue);
    }

    #endregion

    #region Creation - DateTime

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Creation_DateTime")]
    public FlexValueContainer ValueContainer_Create_DateTime()
    {
        return FlexValueContainer.FromDateTime(_dateTimeValue);
    }

    [Benchmark]
    [BenchmarkCategory("Creation_DateTime")]
    public AlternativeValueContainer Alternative_Create_DateTime()
    {
        return AlternativeValueContainer.FromDateTime(_dateTimeValue);
    }

    #endregion

    #region Creation - DateTimeOffset

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Creation_DateTimeOffset")]
    public FlexValueContainer ValueContainer_Create_DateTimeOffset()
    {
        return FlexValueContainer.FromDateTimeOffset(_dateTimeOffsetValue);
    }

    [Benchmark]
    [BenchmarkCategory("Creation_DateTimeOffset")]
    public AlternativeValueContainer Alternative_Create_DateTimeOffset()
    {
        return AlternativeValueContainer.FromDateTimeOffset(_dateTimeOffsetValue);
    }

    #endregion

    #region Creation - Reference

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Creation_Reference")]
    public FlexValueContainer ValueContainer_Create_Reference()
    {
        return FlexValueContainer.FromReference(_stringValue);
    }

    [Benchmark]
    [BenchmarkCategory("Creation_Reference")]
    public AlternativeValueContainer Alternative_Create_Reference()
    {
        return AlternativeValueContainer.FromReference(_stringValue);
    }

    #endregion

    #region Equality

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Equality")]
    public bool ValueContainer_Equals()
    {
        return _valueContainer.Equals(_valueContainer2);
    }

    [Benchmark]
    [BenchmarkCategory("Equality")]
    public bool Alternative_Equals()
    {
        return _altContainer.Equals(_altContainer2);
    }

    #endregion

    #region Equality Operator

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Equality_Operator")]
    public bool ValueContainer_EqualityOperator()
    {
        return _valueContainer == _valueContainer2;
    }

    [Benchmark]
    [BenchmarkCategory("Equality_Operator")]
    public bool Alternative_EqualityOperator()
    {
        return _altContainer == _altContainer2;
    }

    #endregion

    #region GetHashCode

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("GetHashCode")]
    public int ValueContainer_GetHashCode()
    {
        return _valueContainer.GetHashCode();
    }

    [Benchmark]
    [BenchmarkCategory("GetHashCode")]
    public int Alternative_GetHashCode()
    {
        return _altContainer.GetHashCode();
    }

    #endregion

    #region CompareTo

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("CompareTo")]
    public int ValueContainer_CompareTo()
    {
        return _valueContainer.CompareTo(_valueContainer2);
    }

    [Benchmark]
    [BenchmarkCategory("CompareTo")]
    public int Alternative_CompareTo()
    {
        return _altContainer.CompareTo(_altContainer2);
    }

    #endregion

    #region ToString

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("ToString")]
    public string ValueContainer_ToString()
    {
        return _valueContainer.ToString();
    }

    [Benchmark]
    [BenchmarkCategory("ToString")]
    public string Alternative_ToString()
    {
        return _altContainer.ToString();
    }

    #endregion

    #region IsValueType

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("IsValueType")]
    public bool ValueContainer_IsValueType()
    {
        return _valueContainer.IsValueType;
    }

    [Benchmark]
    [BenchmarkCategory("IsValueType")]
    public bool Alternative_IsValueType()
    {
        return _altContainer.IsValueType;
    }

    #endregion

    #region Full Workflow - Create and Compare

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Workflow_CreateAndCompare")]
    public int ValueContainer_CreateAndCompare()
    {
        var c1 = FlexValueContainer.FromLong(100L);
        var c2 = FlexValueContainer.FromLong(200L);
        return c1.CompareTo(c2);
    }

    [Benchmark]
    [BenchmarkCategory("Workflow_CreateAndCompare")]
    public int Alternative_CreateAndCompare()
    {
        var c1 = AlternativeValueContainer.FromLong(100L);
        var c2 = AlternativeValueContainer.FromLong(200L);
        return c1.CompareTo(c2);
    }

    #endregion

    #region Full Workflow - Create, Hash, Compare

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Workflow_Full")]
    public int ValueContainer_FullWorkflow()
    {
        var c1 = FlexValueContainer.FromDecimal(123.45m);
        var c2 = FlexValueContainer.FromDecimal(123.45m);
        var hash1 = c1.GetHashCode();
        var hash2 = c2.GetHashCode();
        var equals = c1.Equals(c2);
        return hash1 + hash2 + (equals ? 1 : 0);
    }

    [Benchmark]
    [BenchmarkCategory("Workflow_Full")]
    public int Alternative_FullWorkflow()
    {
        var c1 = AlternativeValueContainer.FromDecimal(123.45m);
        var c2 = AlternativeValueContainer.FromDecimal(123.45m);
        var hash1 = c1.GetHashCode();
        var hash2 = c2.GetHashCode();
        var equals = c1.Equals(c2);
        return hash1 + hash2 + (equals ? 1 : 0);
    }

    #endregion

    #region Batch Creation

    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Batch_Creation")]
    public FlexValueContainer[] ValueContainer_BatchCreate()
    {
        var result = new FlexValueContainer[100];
        for (int i = 0; i < 100; i++)
        {
            result[i] = FlexValueContainer.FromInt(i);
        }
        return result;
    }

    [Benchmark]
    [BenchmarkCategory("Batch_Creation")]
    public AlternativeValueContainer[] Alternative_BatchCreate()
    {
        var result = new AlternativeValueContainer[100];
        for (int i = 0; i < 100; i++)
        {
            result[i] = AlternativeValueContainer.FromInt(i);
        }
        return result;
    }

    #endregion
}
