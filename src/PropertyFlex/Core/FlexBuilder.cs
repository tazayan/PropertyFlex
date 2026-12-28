using System.Reflection;

namespace FlexLib;

internal class FlexBuilder
{
    public (GetFieldOffsetHandler OffsetCalculator, Type ModelType) GetRuntimeModel(Type[] types)
    {
        var modelType = types.Length switch
        {
            5 => typeof(FivePropertyClass<,,,,>).MakeGenericType(types),
            10 => typeof(TenPropertyClass<,,,,,,,,,>).MakeGenericType(types),
            _ => throw new ArgumentOutOfRangeException(nameof(types), "Unsupported number of properties.")
        };

        var method = modelType.GetMethod("GetFieldOffsets", BindingFlags.Static | BindingFlags.Public);
        return ((GetFieldOffsetHandler)method!.CreateDelegate(typeof(GetFieldOffsetHandler)), modelType);
    }
}
