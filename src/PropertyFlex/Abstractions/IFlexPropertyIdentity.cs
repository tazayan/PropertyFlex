namespace FlexLib;

internal interface IFlexPropertyIdentity : IFlexProperty
{
    FlexPropertyId Id { get; }

    bool Equals(IFlexPropertyIdentity other);
}
