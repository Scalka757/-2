namespace NewYearGift.Models.Sweets;
public class ChocolateCandy : Candy
{
    public ChocolateCandy(string name, double weight, double sugarPercent,
                          double caloriesPer100g, string manufacturer,
                          double cocoaPercent, bool hasFilling)
        : base(name, weight, sugarPercent, caloriesPer100g, manufacturer)
    {
        CocoaPercent = cocoaPercent;
        HasFilling = hasFilling;
    }

    public double CocoaPercent { get; }

    public bool HasFilling { get; }

    public override string Category => "Шоколадная конфета";

    public override string GetDescription() =>
        $"{base.GetDescription()}, какао {CocoaPercent:F0} %, {(HasFilling ? "с начинкой" : "без начинки")}";
}
