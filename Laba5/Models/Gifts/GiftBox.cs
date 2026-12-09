namespace NewYearGift.Models.Gifts;
public class GiftBox
{
    public GiftBox(string name, double weight)
    {
        if (weight < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(weight), "Вес упаковки не может быть отрицательным.");
        }

        Name = name;
        Weight = weight;
    }

    public string Name { get; }
    public double Weight { get; }
}
