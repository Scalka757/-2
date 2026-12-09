namespace NewYearGift.Models.Sweets;
public interface ISweet : IComparable<ISweet>
{
    string Name { get; }
    string Manufacturer { get; }
    double Weight { get; }
    double SugarPercent { get; }
    double Calories { get; }
    string Category { get; }
    string GetDescription();
}
