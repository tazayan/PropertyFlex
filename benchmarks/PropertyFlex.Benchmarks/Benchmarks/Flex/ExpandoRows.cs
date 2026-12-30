using System.Dynamic;
using Five = PropertyFlex.Benchmarks.TestFivePropertyClass<int, double, string, System.Guid, long>;
using Ten = PropertyFlex.Benchmarks.TestTenPropertyClass<int, double, string, System.Guid, long, float, bool, decimal, System.DateTime, short>;

namespace PropertyFlex.Benchmarks;

// Create all members in the same order during setup so the timed setters only update existing members.
internal static class ExpandoRows
{
    public static ExpandoObject From(Five source) =>
        Create(source.Property1, source.Property2, source.Property3, source.Property4, source.Property5);

    public static ExpandoObject From(Ten source)
    {
        var result = Create(source.Property1, source.Property2, source.Property3, source.Property4, source.Property5);
        dynamic row = result;
        row.Property6 = source.Property6;
        row.Property7 = source.Property7;
        row.Property8 = source.Property8;
        row.Property9 = source.Property9;
        row.Property10 = source.Property10;
        return result;
    }

    // Call each getter during setup so the dynamic call sites see the intended row shape.
    public static void VerifyReads<T>(Func<T[]> direct, Func<T[]> flex, Func<T[]> expando)
    {
        // Clear the shared result buffer before each method so a skipped write cannot pass.
        var output = direct();
        var expected = output.ToArray();
        Array.Clear(output);
        if (!expected.AsSpan().SequenceEqual(flex()))
            throw new InvalidOperationException($"Incorrect Flex read for {typeof(T).Name}.");
        Array.Clear(output);
        if (!expected.AsSpan().SequenceEqual(expando()))
            throw new InvalidOperationException($"Incorrect ExpandoObject read for {typeof(T).Name}.");
    }

    private static ExpandoObject Create(int p1, double p2, string p3, Guid p4, long p5)
    {
        var result = new ExpandoObject();
        dynamic row = result;
        row.Property1 = p1;
        row.Property2 = p2;
        row.Property3 = p3;
        row.Property4 = p4;
        row.Property5 = p5;
        return result;
    }
}
