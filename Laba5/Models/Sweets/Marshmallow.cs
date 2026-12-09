namespace NewYearGift.Models.Sweets;
public class Marshmallow : Sweet
{
    public Marshmallow(string name, double weight, double sugarPercent,
                       double caloriesPer100g, string manufacturer, bool isGlazed)
        : base(name, weight, sugarPercent, caloriesPer100g, manufacturer)
    {
        IsGlazed = isGlazed;
    }

    public bool IsGlazed { get; }

    public override string Category => "Зефир";

    public override string GetDescription() =>
        $"{base.GetDescription()}, {(IsGlazed ? "в глазури" : "без глазури")}";
}
