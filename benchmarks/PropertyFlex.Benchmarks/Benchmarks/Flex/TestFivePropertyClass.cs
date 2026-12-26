using FlexLib;
using System;
using System.Collections.Generic;
using System.Text;

namespace PropertyFlex.Benchmarks;

public class TestFivePropertyClass<P1, P2, P3, P4, P5>(P1 property1, P2 property2, P3 property3, P4 property4, P5 property5)
{
    public P1 Property1 { get; set; } = property1;
    public P2 Property2 { get; set; } = property2;
    public P3 Property3 { get; set; } = property3;
    public P4 Property4 { get; set; } = property4;
    public P5 Property5 { get; set; } = property5;
}