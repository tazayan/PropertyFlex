namespace FlexLib;

public class FlexPropertySystem
{
    public static void SetupSystemMaxNumberOfProperties(uint maxNumberOfProperties)
    {
        FlexPropertyIdGenerator.Instance(maxNumberOfProperties);
    }
}
