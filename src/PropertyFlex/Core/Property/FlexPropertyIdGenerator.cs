namespace FlexLib;

internal sealed class FlexPropertyIdGenerator
{
    private static readonly Lock lockObj = new ();

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
    private static FlexPropertyIdGenerator instance;
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

    public static FlexPropertyIdGenerator Instance(uint? maxNumberOfPropertiesIntheSystem = default)
    {
        if (instance == null)
        {
            lock (lockObj)
            {
                if (instance == null)
                {
                    instance = new FlexPropertyIdGenerator() { MaxId = maxNumberOfPropertiesIntheSystem ?? 100 };
                }
            }
        }

        return instance;
    }

    private volatile int nextId;
    private HashSet<string> propertyNames = new HashSet<string>();
    private HashSet<Type> propertyTypes = new HashSet<Type>();

    public required uint MaxId { get; init; }

    private FlexPropertyIdGenerator()
    {
        nextId = -1;
    }

    public FlexPropertyId Next(string propertyName, Type propertyType)
    {
        if(propertyName == null) 
            throw new ArgumentNullException(nameof(propertyName));
        if(propertyType == null) 
            throw new ArgumentNullException(nameof(propertyType));

        if (nextId > MaxId)
        {
            throw new InvalidOperationException("Flex property system reached maximum number of properties.");
        }

        var newId = Interlocked.Increment(ref nextId);


        if (nextId > MaxId)
        {
            throw new InvalidOperationException("Flex property system reached maximum number of properties.");
        }

        lock (lockObj)
        {
            bool isNameUnique = propertyNames.Add(propertyName);
            bool isTypeUnique = propertyTypes.Add(propertyType);

            if(!isNameUnique && !isTypeUnique)
                throw new InvalidOperationException($"Flex property with name '{propertyName}' and type '{propertyType.FullName}' already exists.");
        }

        return new FlexPropertyId((uint)newId);
    }
}
