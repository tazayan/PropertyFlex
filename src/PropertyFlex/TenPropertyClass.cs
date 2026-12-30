namespace FlexLib;

internal sealed class TenPropertyClass<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10> : Flex
{
    private P1 p1;
    private P2 p2;
    private P3 p3;
    private P4 p4;
    private P5 p5;
    private P6 p6;
    private P7 p7;
    private P8 p8;
    private P9 p9;
    private P10 p10;

    public static void GetFieldOffsets(in Span<(uint index, nint offset)> buffer, FlexPropertyRegistry registry)
    {
        if (buffer.Length != 10)
        {
            throw new ArgumentOutOfRangeException(nameof(buffer), "Buffer must have length 10.");
        }

        // Measure the actual layout of this closed generic type, including padding and reference fields.
        var row = new TenPropertyClass<P1, P2, P3, P4, P5, P6, P7, P8, P9, P10>(
            default!, default!, default!, default!, default!, default!, default!, default!, default!, default!, registry);
        buffer[0] = (0, row.CalculateFieldOffset(ref row.p1));
        buffer[1] = (1, row.CalculateFieldOffset(ref row.p2));
        buffer[2] = (2, row.CalculateFieldOffset(ref row.p3));
        buffer[3] = (3, row.CalculateFieldOffset(ref row.p4));
        buffer[4] = (4, row.CalculateFieldOffset(ref row.p5));
        buffer[5] = (5, row.CalculateFieldOffset(ref row.p6));
        buffer[6] = (6, row.CalculateFieldOffset(ref row.p7));
        buffer[7] = (7, row.CalculateFieldOffset(ref row.p8));
        buffer[8] = (8, row.CalculateFieldOffset(ref row.p9));
        buffer[9] = (9, row.CalculateFieldOffset(ref row.p10));
    }

    private protected override string? ToStringBy(FlexPropertyId propertyId)
    {
        switch (propertyId.Value)
        {
            case 0: return p1?.ToString();
            case 1: return p2?.ToString();
            case 2: return p3?.ToString();
            case 3: return p4?.ToString();
            case 4: return p5?.ToString();
            case 5: return p6?.ToString();
            case 6: return p7?.ToString();
            case 7: return p8?.ToString();
            case 8: return p9?.ToString();
            case 9: return p10?.ToString();
            default:
                throw new ArgumentOutOfRangeException(nameof(propertyId), $"Invalid property ID {propertyId.Value} for TenPropertyClass.");
        }
    }

    public TenPropertyClass(P1 p1, P2 p2, P3 p3, P4 p4, P5 p5,
        P6 p6, P7 p7, P8 p8, P9 p9, P10 p10, FlexPropertyRegistry registry) : base(registry)
    {
        this.p1 = p1;
        this.p2 = p2;
        this.p3 = p3;
        this.p4 = p4;
        this.p5 = p5;
        this.p6 = p6;
        this.p7 = p7;
        this.p8 = p8;
        this.p9 = p9;
        this.p10 = p10;
    }
}
