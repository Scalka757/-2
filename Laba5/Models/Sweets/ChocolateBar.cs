namespace NewYearGift.Models.Sweets;
public class ChocolateBar : Sweet
{
    public ChocolateBar(string name, double weight, double sugarPercent,
                        double caloriesPer100g, string manufacturer, double cocoaPercent)
        : base(name, weight, sugarPercent, caloriesPer100g, manufacturer)
    {
        CocoaPercent = cocoaPercent;
    }

    public double CocoaPercent { get; }

    public override string Category => "Шоколадная плитка";

    public override string GetDescription() => $"{base.GetDescription()}, какао {CocoaPercent:F0} %";
}
