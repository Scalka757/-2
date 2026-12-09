namespace NewYearGift.Models.Sweets;
public class Cookie : Sweet
{
    public Cookie(string name, double weight, double sugarPercent,
                  double caloriesPer100g, string manufacturer, bool hasGlaze)
        : base(name, weight, sugarPercent, caloriesPer100g, manufacturer)
    {
        HasGlaze = hasGlaze;
    }

    public bool HasGlaze { get; }

    public override string Category => "Печенье";

    public override string GetDescription() =>
        $"{base.GetDescription()}, {(HasGlaze ? "с глазурью" : "без глазури")}";
}
