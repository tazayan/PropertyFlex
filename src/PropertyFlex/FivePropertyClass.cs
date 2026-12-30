namespace FlexLib;

internal sealed class FivePropertyClass<P1, P2, P3, P4, P5> : Flex
{
    private P1 p1;
    private P2 p2;
    private P3 p3;
    private P4 p4;
    private P5 p5;

    public static void GetFieldOffsets(ref Span<(uint index, nint offset)> buffer, FlexPropertyRegistry registry)
    {
        if(buffer.Length != 5)
        {
            throw new ArgumentOutOfRangeException(nameof(buffer), "Buffer must have length 5.");
        }

        // Bind every slot from a single instance of the exact closed model type.
        var row = new FivePropertyClass<P1, P2, P3, P4, P5>(default!, default!, default!, default!, default!, registry);
            buffer[0] = (0, row.CalculateFieldOffset(ref row.p1));
            buffer[1] = (1, row.CalculateFieldOffset(ref row.p2));
            buffer[2] = (2, row.CalculateFieldOffset(ref row.p3));
            buffer[3] = (3, row.CalculateFieldOffset(ref row.p4));
            buffer[4] = (4, row.CalculateFieldOffset(ref row.p5));
    }

    private protected override string? ToStringBy(FlexPropertyId propertyId)
    {
        switch(propertyId.Value)
        {
            case 0: return p1?.ToString();
            case 1: return p2?.ToString();
            case 2: return p3?.ToString();
            case 3: return p4?.ToString();
            case 4: return p5?.ToString();
            default:
                throw new ArgumentOutOfRangeException(nameof(propertyId), $"Invalid property ID {propertyId.Value} for FivePropertyClass.");
        }
    }

    public FivePropertyClass(P1 p1, P2 p2, P3 p3, P4 p4, P5 p5, FlexPropertyRegistry registry) : base(registry)
    {
        this.p1 = p1;
        this.p2 = p2;
        this.p3 = p3;
        this.p4 = p4;
        this.p5 = p5;
    }
}
