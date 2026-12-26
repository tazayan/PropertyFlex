using FlexLib;

namespace PropertyFlex.Benchmarks;

internal sealed class Program
{
    public static void Main(string[] args)
    {
        //var setup = FlexPropertyRegistry.From(typeof(TestFivePropertyClass<int, double, string, Guid, long>));
        //var flexClass = new FivePropertyClass<int, double, string, Guid, long>(1, 2.0, "3", Guid.NewGuid(), 5L, setup);
        //var property1 = (FlexProperty<int>)setup.GetProperty(new FlexPropertyId { Value = 1 });
        //var property2 = (FlexProperty<double>)setup.GetProperty(new FlexPropertyId { Value = 2 });
        //var property3 = (FlexProperty<string>)setup.GetProperty(new FlexPropertyId { Value = 3 });
        //var property4 = (FlexProperty<Guid>)setup.GetProperty(new FlexPropertyId { Value = 4 });
        //var property5 = (FlexProperty<long>)setup.GetProperty(new FlexPropertyId { Value = 5 });

        //var s1 = flexClass.GetValue(property1);
        //var s2 = flexClass.GetValue(property2);

        //Console.WriteLine(s1);
        //Console.WriteLine(s2);

        //s1 = flexClass.GetValue(property1);
        //s2 = flexClass.GetValue(property2);

        //Console.WriteLine(s1);
        //Console.WriteLine(s2);

        //BenchmarkDotNet.Running.BenchmarkRunner.Run<ValueContainerBenchmarks>();
        BenchmarkDotNet.Running.BenchmarkRunner.Run<FlexBenchmarks>();
    }

    public async Task RunBenchmarks()
    {
        //var summary = await BenchmarkDotNet.Running.BenchmarkRunner.RunAsync<ValueContainerBenchmarks>();
        //Console.WriteLine(summary);
    }
}
