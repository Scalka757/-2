using NewYearGift.Models.Sweets;

namespace NewYearGift.Services;
public static class SweetFactory
{
    public static ISweet Create(SweetDto d) => d.Type switch
    {
        "ChocolateCandy" => new ChocolateCandy(d.Name, d.Weight, d.SugarPercent, d.CaloriesPer100g,
                                               d.Manufacturer, d.CocoaPercent, d.HasFilling),
        "Lollipop" => new Lollipop(d.Name, d.Weight, d.SugarPercent, d.CaloriesPer100g,
                                   d.Manufacturer, d.Flavor),
        "Caramel" => new Caramel(d.Name, d.Weight, d.SugarPercent, d.CaloriesPer100g,
                                 d.Manufacturer, d.Filling),
        "ChocolateBar" => new ChocolateBar(d.Name, d.Weight, d.SugarPercent, d.CaloriesPer100g,
                                           d.Manufacturer, d.CocoaPercent),
        "Marshmallow" => new Marshmallow(d.Name, d.Weight, d.SugarPercent, d.CaloriesPer100g,
                                         d.Manufacturer, d.IsGlazed),
        "Cookie" => new Cookie(d.Name, d.Weight, d.SugarPercent, d.CaloriesPer100g,
                               d.Manufacturer, d.HasGlaze),
        _ => throw new NotSupportedException($"Неизвестный тип сладости: {d.Type}")
    };
}
