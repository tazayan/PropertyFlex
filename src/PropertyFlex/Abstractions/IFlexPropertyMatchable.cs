namespace FlexLib;

public interface IFlexPropertyMatchable
{
    bool MatchesBy(IFlexProperty flexProperty, FlexValueContainer value);
}
