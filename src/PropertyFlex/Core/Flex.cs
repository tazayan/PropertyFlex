using System.Runtime.CompilerServices;

namespace FlexLib;

public abstract class Flex : IFlex, IFlexPropertyComparable, IFlexPropertyEquatable, IFlexPropertyMatchable
{
    private readonly FlexPropertyRegistry registry;

    public Flex(FlexPropertyRegistry registry)
    {
        this.registry = registry;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public T GetValue<T>(FlexProperty<T> flexProperty)
    {
        if (!registry.TryGetProperty(flexProperty, out RuntimeFlexProperty? runtimeFlexProperty))
        {
            throw new InvalidOperationException("Property is not definde on the type");
        }

        RuntimeFlexProperty property = runtimeFlexProperty!.Value;

        if (property.typedValueGetter != null)
        {
#pragma warning disable CS8602 // Dereference of a possibly null reference.
            return (property.typedValueGetter as Func<Flex, T>).Invoke(this);
#pragma warning restore CS8602 // Dereference of a possibly null reference.
        }

        return GetValueOverride<T>(property);
    }

    public T SetValue<T>(FlexProperty<T> flexProperty, T value)
    {

        if (!registry.TryGetProperty(flexProperty, out RuntimeFlexProperty? runtimeFlexProperty))
        {
            throw new InvalidOperationException("Property is not definde on the type");
        }

        RuntimeFlexProperty property = runtimeFlexProperty!.Value;

        SetValueOverride(property, value);

        return value;
    }

    public bool MatchesBy<T>(FlexProperty<T> flexProperty, T value)
    {
        return false;
    }

    private protected abstract T GetValueOverride<T>(RuntimeFlexProperty flexProperty);
    private protected abstract void SetValueOverride<T>(RuntimeFlexProperty flexProperty, T value);
    //private protected abstract FlexValueView GetValueRef(IFlexProperty flexProperty);
    //private protected abstract void SetValueFromValueContainer(IFlexProperty flexProperty, FlexValueContainer value);

    FlexValueView IFlex.GetValue(IFlexProperty flexProperty)
    {
        //if (!ReferenceEquals(flexProperty.TypeConfiguration, this.registry))
        //{
        //    throw new InvalidOperationException("Property is not definde on the type");
        //}

        //if (flexProperty.ValueGetter != null)
        //{
        //    return flexProperty.ValueGetter(this);
        //}

        //return GetValueRef(flexProperty);

        return default;
    }

    void IFlex.SetValue(IFlexProperty flexProperty, FlexValueContainer value)
    {
        //SetValueFromValueContainer(flexProperty, value);
    }

    public int CompareBy(IFlexProperty flexProperty, IFlex other)
    {
        if(ReferenceEquals(this, other))
        {
            return 0;
        }

        return 1;
    }

    public bool EqualsBy(IFlexProperty flexProperty, IFlex other)
    {
        throw new NotImplementedException();
    }

    public bool MatchesBy(IFlexProperty flexProperty, FlexValueContainer value)
    {
        throw new NotImplementedException();
    }

    public int HashCodeBy(IFlexProperty flexProperty)
    {
        throw new NotImplementedException();
    }

    public string ToStringBy(IFlexProperty flexProperty)
    {
        throw new NotImplementedException();
    }
}
