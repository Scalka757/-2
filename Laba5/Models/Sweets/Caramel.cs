namespace NewYearGift.Models.Sweets;
public class Caramel : Candy
{
    public Caramel(string name, double weight, double sugarPercent,
                   double caloriesPer100g, string manufacturer, string filling)
        : base(name, weight, sugarPercent, caloriesPer100g, manufacturer)
    {
        Filling = filling;
    }

    public string Filling { get; }

    public override string Category => "Карамель";

    public override string GetDescription() => $"{base.GetDescription()}, начинка: {Filling}";
}
