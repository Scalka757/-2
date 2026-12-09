namespace NewYearGift.Services;
public class SweetDto
{
    public string Type { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public double Weight { get; set; }
    public double SugarPercent { get; set; }
    public double CaloriesPer100g { get; set; }
    public string Manufacturer { get; set; } = string.Empty;

    public double CocoaPercent { get; set; }
    public bool HasFilling { get; set; }
    public string Flavor { get; set; } = string.Empty;
    public string Filling { get; set; } = string.Empty;
    public bool IsGlazed { get; set; }
    public bool HasGlaze { get; set; }
}
