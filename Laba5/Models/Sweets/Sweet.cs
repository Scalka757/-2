namespace NewYearGift.Models.Sweets;
public abstract class Sweet : ISweet
{
    protected Sweet(string name, double weight, double sugarPercent,
                    double caloriesPer100g, string manufacturer)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Название не может быть пустым.", nameof(name));
        }

        if (weight <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(weight), "Вес должен быть положительным.");
        }

        if (sugarPercent is < 0 or > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(sugarPercent), "Сахар должен быть в диапазоне 0..100 %.");
        }

        if (caloriesPer100g < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(caloriesPer100g), "Калорийность не может быть отрицательной.");
        }

        Name = name;
        Weight = weight;
        SugarPercent = sugarPercent;
        CaloriesPer100g = caloriesPer100g;
        Manufacturer = manufacturer;
    }

    public string Name { get; }

    public string Manufacturer { get; }

    public double Weight { get; }

    public double SugarPercent { get; }
    public double CaloriesPer100g { get; }

    public double Calories => Weight * CaloriesPer100g / 100.0;

    public abstract string Category { get; }
    public virtual string GetDescription() =>
        $"{Category} «{Name}» ({Manufacturer}), {Weight:F1} г, сахар {SugarPercent:F1} %, {Calories:F1} ккал";
    public int CompareTo(ISweet? other) =>
        other is null ? 1 : string.Compare(Name, other.Name, StringComparison.CurrentCulture);

    public override string ToString() => GetDescription();
}
