using NewYearGift.Models.Sweets;

namespace NewYearGift.Models.Gifts;
public class GiftBuilder
{
    private readonly string _name;
    private GiftBox _box = new("Стандартная коробка", 100);
    private readonly List<(ISweet Sweet, int Count)> _items = new();

    public GiftBuilder(string name)
    {
        _name = name;
    }

    public GiftBuilder WithBox(GiftBox box)
    {
        _box = box;
        return this;
    }

    public GiftBuilder AddSweet(ISweet sweet, int count = 1)
    {
        if (count <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(count), "Количество должно быть положительным.");
        }

        _items.Add((sweet, count));
        return this;
    }

    public Gift Build()
    {
        var gift = new Gift(_name, _box);
        foreach (var (sweet, count) in _items)
        {
            for (var i = 0; i < count; i++)
            {
                gift.Add(sweet);
            }
        }

        return gift;
    }
}
