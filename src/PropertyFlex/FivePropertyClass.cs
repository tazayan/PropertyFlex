#pragma warning disable CA1822 // Mark members as static

using System.Runtime.CompilerServices;

namespace FlexLib;

internal class FivePropertyClass<P1, P2, P3, P4, P5> : Flex
{
    private P1 p1;
    private P2 p2;
    private P3 p3;
    private P4 p4;
    private P5 p5;

    public FivePropertyClass(P1 p1, P2 p2, P3 p3, P4 p4, P5 p5, FlexPropertyRegistry registry) : base(registry)
    {
        this.p1 = p1;
        this.p2 = p2;
        this.p3 = p3;
        this.p4 = p4;
        this.p5 = p5;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private protected sealed override T GetValueOverride<T>(RuntimeFlexProperty flexProperty)
    {
#pragma warning disable IDE0074 // Use compound assignment

        switch (flexProperty.index)
        {
            case 1:
                {
                    if (flexProperty.typedValueGetter == null)
                    {
                        flexProperty.typedValueGetter = GetP1Value<T>;
                    }

                    return GetP1Value<T>(this);
                }
            case 2:
                {
                    if (flexProperty.typedValueGetter == null)
                    {
                        flexProperty.typedValueGetter = GetP2Value<T>;
                    }

                    return GetP2Value<T>(this);
                }
            case 3:
                {
                    if (flexProperty.typedValueGetter == null)
                    {
                        flexProperty.typedValueGetter = GetP3Value<T>;
                    }

                    return GetP3Value<T>(this);
                }
            case 4:
                {
                    if (flexProperty.typedValueGetter == null)
                    {
                        flexProperty.typedValueGetter = GetP4Value<T>;
                    }

                    return GetP4Value<T>(this);
                }
            case 5:
                {
                    if (flexProperty.typedValueGetter == null)
                    {
                        flexProperty.typedValueGetter = GetP5Value<T>;
                    }

                    return GetP5Value<T>(this);
                }
            default:
                {
                    throw new ArgumentException($"Invalid property: {flexProperty.Name}");
                }
        }

#pragma warning restore IDE0074 // Use compound assignment

    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private T GetP1Value<T>(Flex self)
    {
        return ((FivePropertyClass<T, P2, P3, P4, P5>)self).p1;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private T GetP2Value<T>(Flex self)
    {
        return ((FivePropertyClass<P1, T, P3, P4, P5>)self).p2;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private T GetP3Value<T>(Flex self)
    {
        return ((FivePropertyClass<P1, P2, T, P4, P5>)self).p3;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private T GetP4Value<T>(Flex self)
    {
        return ((FivePropertyClass<P1, P2, P3, T, P5>)self).p4;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private T GetP5Value<T>(Flex self)
    {
        return ((FivePropertyClass<P1, P2, P3, P4, T>)self).p5;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void SetP1Value<T>(Flex self, T value)
    {
        ((FivePropertyClass<T, P2, P3, P4, P5>)self).p1 = value;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void SetP2Value<T>(Flex self, T value)
    {
        ((FivePropertyClass<P1, T, P3, P4, P5>)self).p2 = value;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void SetP3Value<T>(Flex self, T value)
    {
        ((FivePropertyClass<P1, P2, T, P4, P5>)self).p3 = value;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void SetP4Value<T>(Flex self, T value)
    {
        ((FivePropertyClass<P1, P2, P3, T, P5>)self).p4 = value;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void SetP5Value<T>(Flex self, T value)
    {
        ((FivePropertyClass<P1, P2, P3, P4, T>)self).p5 = value;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private protected sealed override void SetValueOverride<T>(RuntimeFlexProperty flexProperty, T value)
    {
        switch (flexProperty.index)
        {
            case 1: SetP1Value<T>(this, value); return;
            case 2: SetP2Value<T>(this, value); return;
            case 3: SetP3Value<T>(this, value); return;
            case 4: SetP4Value<T>(this, value); return;
            case 5: SetP5Value<T>(this, value); return;
            default: throw new ArgumentException($"Invalid property: {flexProperty.Name}");
        }
    }
}

#pragma warning restore CA1822 // Mark members as static
