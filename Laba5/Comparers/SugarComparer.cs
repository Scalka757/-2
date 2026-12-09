using NewYearGift.Models.Sweets;

namespace NewYearGift.Comparers;
public class SugarComparer : IComparer<ISweet>
{
    public int Compare(ISweet? x, ISweet? y) =>
        Comparer<double>.Default.Compare(x?.SugarPercent ?? 0, y?.SugarPercent ?? 0);
}
