using BenchmarkDotNet.Running;

namespace PropertyFlex.Benchmarks;

internal static class Program
{
    public static void Main(string[] args)
    {
        //var b = new FlexBatchBenchmarks();
        //b.Setup();
        //b.ByName();
        BenchmarkSwitcher.FromTypes([typeof(FlexBenchmarks), typeof(FlexBatchBenchmarks),
            typeof(NameLookupBenchmarks), typeof(TenPropertyBenchmarks)]).Run(args);
    }
}
