using System.Collections;
using System.Runtime.CompilerServices;
using Slot = (FlexLib.IFlexProperty Property, nint Offset);

namespace FlexLib;

public class FlexPropertyRegistry : IEnumerable<IFlexProperty>
{
    public static FlexPropertyRegistryBuilder Builder => new();

    private readonly IFlexProperty[] properties;
    //private readonly PerfectStringDictionary<(Type Type, nint Offset)> propertiesMap;
    private readonly Slot[] propertiesMap;

    internal Type ModelType { get; }

    public int Count => propertiesMap.Length;

    private protected FlexPropertyRegistry(IFlexProperty[] properties, FlexBuilder modelBuilder)
    {
        if (properties.Length == 0)
        {
            throw new ArgumentException("At least one property is required.", nameof(properties));
        }

        this.properties = properties;
        var types = new Type[properties.Length];

        for (int i = 0; i < properties.Length; i++)
        {
            var property = properties[i];
            ArgumentNullException.ThrowIfNull(property);
            ArgumentException.ThrowIfNullOrWhiteSpace(property.Name);
            types[i] = property.Type;
        }

        var maxIndex = properties.MaxBy(p => p.Id)!.Id + 1;

        propertiesMap = new Slot[maxIndex];

        var (calculateOffsets, modelType) = modelBuilder.GetRuntimeModel(types);
        ModelType = modelType;

        Span<(uint Index, nint Offset)> fields = properties.Length <= 128
            ? stackalloc (uint, nint)[properties.Length]
            : new (uint, nint)[properties.Length];
        calculateOffsets(in fields, this);

        var items = new KeyValuePair<string, (Type, nint)>[properties.Length];
        for (int i = 0; i < properties.Length; i++)
        {
            var property = properties[i];
            propertiesMap[property.Id] = (property, fields[i].Offset);
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal nint GetOffset<T>(FlexProperty<T> property)
    {
        return propertiesMap[property.Id].Offset;
        //if(property.Id >= 0 && property.Id < propertiesMap.Length)
        //{
        //            unsafe
        //            {
        //#pragma warning disable CS8500 // This takes the address of, gets the size of, or declares a pointer to a managed type
        //                fixed (Slot* ptr = propertiesMap)
        //                {
        //                    var entry = ptr[property.Id];
        //                    //if (entry.Property != null && entry.Property.Type == typeof(T))
        //                    //{
        //                        return entry.Offset;
        //                    //}
        //                }
        //#pragma warning restore CS8500 // This takes the address of, gets the size of, or declares a pointer to a managed type
        //            }
        //}

        throw new ArgumentException($"Property '{property.Name}' was not found with type {typeof(T)}.", nameof(property));
    }

    public IEnumerator<IFlexProperty> GetEnumerator()
    {
        return ((IEnumerable<IFlexProperty>)properties).GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public class FlexPropertyRegistryBuilder
    {
        private readonly List<IFlexProperty> properties = [];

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
