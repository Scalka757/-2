namespace NewYearGift.Models.Sweets;
public class Lollipop : Candy
{
    public Lollipop(string name, double weight, double sugarPercent,
                    double caloriesPer100g, string manufacturer, string flavor)
        : base(name, weight, sugarPercent, caloriesPer100g, manufacturer)
    {
        Flavor = flavor;
    }

    public string Flavor { get; }

    public override string Category => "Леденец";

    public override string GetDescription() => $"{base.GetDescription()}, вкус: {Flavor}";
}
