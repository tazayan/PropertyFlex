namespace PropertyFlex.Benchmarks;

internal sealed class TestTenPropertyClass<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10>(
    P1 property1, P2 property2, P3 property3, P4 property4, P5 property5,
    P6 property6, P7 property7, P8 property8, P9 property9, P10 property10)
{
    public P1 Property1 { get; set; } = property1;
    public P2 Property2 { get; set; } = property2;
    public P3 Property3 { get; set; } = property3;
    public P4 Property4 { get; set; } = property4;
    public P5 Property5 { get; set; } = property5;
    public P6 Property6 { get; set; } = property6;
    public P7 Property7 { get; set; } = property7;
    public P8 Property8 { get; set; } = property8;
    public P9 Property9 { get; set; } = property9;
    public P10 Property10 { get; set; } = property10;
}
