namespace FlexLib;

public interface IFlexPropertyEquatable
{
    bool EqualsBy(IFlexProperty flexProperty, IFlex other);

    int HashCodeBy(IFlexProperty flexProperty);
}
