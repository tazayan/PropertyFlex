using System.Collections;
using System.Runtime.CompilerServices;

namespace FlexLib;

public sealed class FlexPropertyRegistry : IEnumerable<IFlexProperty>
{
    public static FlexPropertyRegistryBuilder Builder => new();

    private readonly IFlexPropertyIdentity[] properties;

    private readonly nint[] propertiesMap;

    internal Type ModelType { get; }

    public int Count => propertiesMap.Length;

    private FlexPropertyRegistry(IFlexPropertyIdentity[] properties, FlexBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(properties);

        if (properties.Length == 0)
        {
            throw new ArgumentException("At least one property is required.", nameof(properties));
        }
        
        ThrowIfInvalidProperty(properties);

        this.properties = properties;

        var types = new Type[properties.Length];

        for (int i = 0; i < properties.Length; i++)
        {
            var property = properties[i];
            types[i] = property.Type;
        }

        var maxIndex = FlexPropertyIdGenerator.Instance().MaxId + 1;

        propertiesMap = new nint[maxIndex];

        var (calculateOffsets, modelType) = modelBuilder.GetRuntimeModel(types);
        ModelType = modelType;

        Span<(uint Index, nint Offset)> fields = properties.Length <= 128
            ? stackalloc (uint, nint)[properties.Length]
            : new (uint, nint)[properties.Length];
        calculateOffsets(in fields, this);

        for (int i = 0; i < properties.Length; i++)
        {
            var property = properties[i];
            propertiesMap[property.Id.Value] = fields[i].Offset;
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal nint GetOffset<T>(uint propertyId)
    {
        nint offset = propertiesMap[propertyId];

        if (offset != 0)
            return offset;

        throw new ArgumentException("Property not found.");
    }

    public IEnumerator<IFlexProperty> GetEnumerator()
    {
        return ((IEnumerable<IFlexProperty>)properties).GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    private void ThrowIfInvalidProperty(IFlexPropertyIdentity[] properties)
    {
        HashSet<FlexPropertyId> typeMap = new HashSet<FlexPropertyId>();

        foreach (var property in properties)
        {
            if (property is null)
            {
                throw new InvalidOperationException("FlexPropertyRegistry construction failed: Property cannot be null.");
            }

            if(string.IsNullOrWhiteSpace(property.Name))
            {
                throw new InvalidOperationException("FlexPropertyRegistry construction failed: Property name cannot be null or whitespace.");
            }

            if(property.Type is null)
            {
                throw new InvalidOperationException("FlexPropertyRegistry construction failed: Property type cannot be null.");
            }

            if (!typeMap.Add(property.Id))
            {
                throw new InvalidOperationException("FlexPropertyRegistry construction failed: Duplicate property found.");
            }
        }
    }

    public class FlexPropertyRegistryBuilder
    {
        private readonly List<IFlexPropertyIdentity> properties = [];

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
            return new FlexPropertyRegistry(properties.ToArray(), new FlexBuilder());
        }
    }
}
