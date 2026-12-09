using NewYearGift.Models.Sweets;

namespace NewYearGift.Comparers;
public class WeightComparer : IComparer<ISweet>
{
    public int Compare(ISweet? x, ISweet? y) =>
        Comparer<double>.Default.Compare(x?.Weight ?? 0, y?.Weight ?? 0);
}
