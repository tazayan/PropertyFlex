using System.Collections;

namespace FlexLib;

public class FlexPropertyRegistry : IEnumerable<IFlexProperty>
{
    public static FlexPropertyRegistryBuilder Builder  => new FlexPropertyRegistryBuilder();

    private readonly FrozenDictionary<string, RuntimeFlexProperty> propertiesMap;

    public int Count => this.propertiesMap.Count;

    private protected FlexPropertyRegistry(in Span<IFlexProperty> properties)
    {
        if (properties.IsEmpty)
        {
            throw new ArgumentException("Properties collection cannot be empty. please provide at least one property");
        }

        ValidateArg(properties);

        uint index = 1;

        Dictionary<string, RuntimeFlexProperty> tempPropertiesMap = new(properties.Length);

        foreach (IFlexProperty propertyMetadata in properties)
        {
            RuntimeFlexProperty property = CreateProperty(propertyMetadata, index, this);
            tempPropertiesMap[propertyMetadata.Name] = property;
            index++;
        }

        this.propertiesMap = tempPropertiesMap.ToFrozenDictionary();
    }

    internal virtual bool TryGetProperty<T>(FlexProperty<T> property, out RuntimeFlexProperty? foundProperty)
    {
        if (this.propertiesMap.TryGetValue(property.Name, out RuntimeFlexProperty runtimeFlexProperty))
        {
            foundProperty = runtimeFlexProperty;
            return true;
        }

        foundProperty = null;
        return false;
    }

    private static void ValidateArg(in Span<IFlexProperty> properties)
    {
        HashSet<string> seenNameTypes = new(properties.Length);

        foreach (IFlexProperty property in properties)
        {
            if (string.IsNullOrWhiteSpace(property.Name) || property.Type is null)
            {
                throw new ArgumentException("Property Name and Type can not be null");
            }

            if (!seenNameTypes.Add(property.Name))
            {
                throw new ArgumentException($"Duplicate property name found: {property.Name}", nameof(properties));
            }
        }
    }

    private protected static RuntimeFlexProperty CreateProperty(IFlexProperty metadata, uint index, FlexPropertyRegistry parent)
    {
        return new RuntimeFlexProperty(metadata, parent, index);
    }

    public IEnumerator<IFlexProperty> GetEnumerator()
    {
        return this.propertiesMap.Values.Select(x => (IFlexProperty)x).GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public class FlexPropertyRegistryBuilder
    {
        List<IFlexProperty> properties = new List<IFlexProperty>();

        internal FlexPropertyRegistryBuilder()
        {
        }

        public FlexPropertyRegistryBuilder AddProperty<T>(FlexProperty<T> flexProperty)
        {
            properties.Add(flexProperty);
            return this;
        }

        public FlexPropertyRegistry Build()
        {
            return new FlexPropertyRegistry(properties.ToArray());
        }

    }
}
