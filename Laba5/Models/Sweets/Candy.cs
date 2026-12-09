namespace NewYearGift.Models.Sweets;
public abstract class Candy : Sweet
{
    protected Candy(string name, double weight, double sugarPercent,
                    double caloriesPer100g, string manufacturer)
        : base(name, weight, sugarPercent, caloriesPer100g, manufacturer)
    {
    }
}
