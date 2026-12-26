using System.Collections;
using System.Reflection;

namespace FlexLib;

public class FlexPropertyRegistry2 : FlexPropertyRegistry
{
    public new static FlexPropertyRegistryBuilder2 Builder  => new FlexPropertyRegistryBuilder2();

    private readonly RuntimeFlexProperty[] propertiesMap;

    private FlexPropertyRegistry2(in Span<IFlexProperty> properties) : base(properties)
    {
        if (properties.IsEmpty)
        {
            throw new ArgumentException("Properties collection cannot be empty. please provide at least one property");
        }

        ValidateArg(properties);

        uint index = 1;

        propertiesMap = new RuntimeFlexProperty[200];

        foreach (IFlexProperty propertyMetadata in properties)
        {
            RuntimeFlexProperty property = CreateProperty(propertyMetadata, index, this);
            propertiesMap[propertyMetadata.Id] = property;
            index++;
        }
    }

    internal override bool TryGetProperty<T>(FlexProperty<T> property, out RuntimeFlexProperty? foundProperty)
    {
        var runtimeProperty = this.propertiesMap[property.Id];

        if (runtimeProperty.index != 0)
        {
            foundProperty = runtimeProperty;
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


    public class FlexPropertyRegistryBuilder2
    {
        List<IFlexProperty> properties = new List<IFlexProperty>();

        internal FlexPropertyRegistryBuilder2()
        {
        }

        public FlexPropertyRegistryBuilder2 AddProperty<T>(FlexProperty<T> flexProperty)
        {
            properties.Add(flexProperty);
            return this;
        }

        public FlexPropertyRegistry2 Build()
        {
            return new FlexPropertyRegistry2(properties.ToArray());
        }

    }
}
