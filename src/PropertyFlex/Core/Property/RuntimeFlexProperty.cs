namespace FlexLib;

internal struct RuntimeFlexProperty : IFlexProperty
{
    IFlexProperty flexProperty;

    public RuntimeFlexProperty(IFlexProperty flexProperty, FlexPropertyRegistry owner, uint index)
    {
        this.flexProperty = flexProperty;
        this.owner = owner;
        this.index = index;
    }

    public Type Type => flexProperty.Type;

    public int Id => flexProperty.Id;

    public string Name => flexProperty.Name;

    public bool Equals(IFlexProperty other)
    {
        throw new NotImplementedException();
    }

    internal readonly FlexPropertyRegistry owner;
    internal readonly uint index;
    internal Func<Flex, FlexValueView>? valueGetter;
    internal Delegate? typedValueGetter;
    internal Delegate? typedValueSetter;
}