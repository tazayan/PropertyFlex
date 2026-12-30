namespace FlexLib;

public interface IFlex
{
    FlexValueView GetValue(IFlexProperty flexProperty);
    void SetValue(IFlexProperty flexProperty, FlexValueContainer value);
    string? ToStringBy(IFlexProperty flexProperty);
}
