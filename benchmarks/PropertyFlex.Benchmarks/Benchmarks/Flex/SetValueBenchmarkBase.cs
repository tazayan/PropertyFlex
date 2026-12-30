using FlexLib;

namespace PropertyFlex.Benchmarks;

public abstract class SetValueBenchmarkBase
{
    protected const int Count = 1024;
    protected readonly Flex[] Rows = new Flex[Count];
    protected readonly dynamic[] Expando = new dynamic[Count];

    // The property system assigns IDs globally. Share the common descriptors across layouts.
    protected static readonly FlexProperty<int> Property1 = new("SetProperty1");
    protected static readonly FlexProperty<double> Property2 = new("SetProperty2");
    protected static readonly FlexProperty<string> Property3 = new("SetProperty3");
    protected static readonly FlexProperty<Guid> Property4 = new("SetProperty4");
    protected static readonly FlexProperty<long> Property5 = new("SetProperty5");
    protected static readonly FlexProperty<float> Property6 = new("SetProperty6");
    protected static readonly FlexProperty<bool> Property7 = new("SetProperty7");
    protected static readonly FlexProperty<decimal> Property8 = new("SetProperty8");
    protected static readonly FlexProperty<DateTime> Property9 = new("SetProperty9");
    protected static readonly FlexProperty<short> Property10 = new("SetProperty10");

    protected static FlexPropertyRegistry.FlexPropertyRegistryBuilder FiveProperties() =>
        FlexPropertyRegistry.Builder
            .AddProperty(Property1).AddProperty(Property2).AddProperty(Property3)
            .AddProperty(Property4).AddProperty(Property5);

    protected sealed class Inputs
    {
        public readonly int[] IntValues = new int[Count];
        public readonly double[] DoubleValues = new double[Count];
        public readonly string[] StringValues = new string[Count];
        public readonly Guid[] GuidValues = new Guid[Count];
        public readonly long[] LongValues = new long[Count];
        public readonly float[] FloatValues = new float[Count];
        public readonly bool[] BoolValues = new bool[Count];
        public readonly decimal[] DecimalValues = new decimal[Count];
        public readonly DateTime[] DateTimeValues = new DateTime[Count];
        public readonly short[] ShortValues = new short[Count];

        public Inputs(int first)
        {
            for (int i = 0; i < Count; i++)
            {
                int n = first + i;
                IntValues[i] = n;
                DoubleValues[i] = n + 0.25;
                StringValues[i] = $"Row {n}";
                GuidValues[i] = new Guid(n, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10);
                LongValues[i] = 5_000_000_000L + n;
                FloatValues[i] = n + 0.5f;
                BoolValues[i] = (n & 1) == 0;
                DecimalValues[i] = n + 0.75m;
                DateTimeValues[i] = DateTime.UnixEpoch.AddDays(n);
                ShortValues[i] = (short)(-n);
            }
        }
    }

    // An odd difference changes even the bool value on every invocation.
    private readonly Inputs[] inputs = [new(1), new(Count + 2)];
    private int next;

    protected Inputs NextInputs() => inputs[next ^= 1];

    protected void Set<T>(FlexProperty<T> property, T[] values)
    {
        for (int i = 0; i < Count; i++)
        {
            Rows[i].SetValue(property, values[i]);
        }
    }

    // Run both input sets through the actual benchmark methods before timing them.
    protected void Verify(Action<Inputs> check, params (Action Direct, Action Flex, Action Expando)[] cases)
    {
        for (int batch = 0; batch < inputs.Length; batch++)
        {
            foreach (var methods in cases)
            {
                next = batch ^ 1;
                methods.Direct();
                next = batch ^ 1;
                methods.Flex();
                next = batch ^ 1;
                methods.Expando();
            }
            check(inputs[batch]);
        }
    }

    protected void Check<T>(T[] expected, Func<int, T> readDirect, FlexProperty<T> property, Func<int, T> readExpando)
    {
        var comparer = EqualityComparer<T>.Default;
        for (int i = 0; i < Count; i++)
        {
            if (!comparer.Equals(expected[i], readDirect(i)) ||
                !comparer.Equals(expected[i], Rows[i].GetValue(property)) ||
                !comparer.Equals(expected[i], readExpando(i)))
            {
                throw new InvalidOperationException($"Incorrect write to {property.Name} at row {i}.");
            }
        }
    }
}
