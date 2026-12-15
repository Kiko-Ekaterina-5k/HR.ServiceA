
namespace HR.ServiceA.Models;

/// <summary>
/// Справочник кодов регионов для API «Работа России».
/// </summary>
public static class RegionCodes
{
    private static readonly Dictionary<string, string> Codes =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["Москва"] = "7700000000000",
            ["Санкт-Петербург"] = "7800000000000",
            ["Московская область"] = "5000000000000",
            ["Ленинградская область"] = "4700000000000",
            ["Республика Татарстан"] = "1600000000000",
            ["Свердловская область"] = "6600000000000",
            ["Краснодарский край"] = "2300000000000",
            ["Новосибирская область"] = "5400000000000",
            ["Нижегородская область"] = "5200000000000",
            ["Ростовская область"] = "6100000000000"
        };

    public static bool TryGetCode(
        string region,
        out string code)
    {
        return Codes.TryGetValue(region.Trim(), out code!);
    }

    public static IReadOnlyCollection<string> GetRegions()
    {
        return Codes.Keys.ToList().AsReadOnly();
    }
}
