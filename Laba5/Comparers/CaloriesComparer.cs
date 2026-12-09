using NewYearGift.Models.Sweets;

namespace NewYearGift.Comparers;
public class CaloriesComparer : IComparer<ISweet>
{
    public int Compare(ISweet? x, ISweet? y) =>
        Comparer<double>.Default.Compare(x?.Calories ?? 0, y?.Calories ?? 0);
}
