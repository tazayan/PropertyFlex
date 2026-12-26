namespace FlexLib;

public interface IFlexProperty
{
    int Id { get; }

    Type Type { get; }

    string Name { get; }

    bool Equals(IFlexProperty other);
}
