using System.Collections;
using NewYearGift.Models.Sweets;

namespace NewYearGift.Models.Gifts;
public class Gift : IEnumerable<ISweet>
{
    private readonly List<ISweet> _sweets = new();

    public Gift(string name, GiftBox box)
    {
        Name = name;
        Box = box;
    }

    public string Name { get; }

    public GiftBox Box { get; }

    public int Count => _sweets.Count;
    public double SweetsWeight => _sweets.Sum(s => s.Weight);
    public double TotalWeight => Box.Weight + SweetsWeight;
    public double TotalCalories => _sweets.Sum(s => s.Calories);

    public void Add(ISweet sweet)
    {
        ArgumentNullException.ThrowIfNull(sweet);
        _sweets.Add(sweet);
    }
    public void Sort(IComparer<ISweet> comparer)
    {
        ArgumentNullException.ThrowIfNull(comparer);
        _sweets.Sort(comparer);
    }
    public IEnumerable<ISweet> FindBySugarRange(double min, double max)
    {
        if (min > max)
        {
            throw new ArgumentException("Нижняя граница диапазона больше верхней.");
        }

        return _sweets.Where(s => s.SugarPercent >= min && s.SugarPercent <= max);
    }

    public IEnumerator<ISweet> GetEnumerator() => _sweets.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
