using BenchmarkDotNet.Running;

namespace PropertyFlex.Benchmarks;

internal static class Program
{
    public static void Main(string[] args)
    {
        BenchmarkSwitcher.FromTypes([
            //typeof(FlexBenchmarks),
            typeof(FlexBatchBenchmarks),
            typeof(TenPropertyBenchmarks),
            typeof(FivePropertySetValueBenchmarks),
            typeof(TenPropertySetValueBenchmarks)
        ]).Run(args);
    }
}
