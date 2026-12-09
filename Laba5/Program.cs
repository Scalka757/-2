using NewYearGift.Comparers;
using NewYearGift.Models.Gifts;
using NewYearGift.Models.Sweets;
using NewYearGift.Services;

Console.OutputEncoding = System.Text.Encoding.UTF8;
var catalogPath = Path.Combine(AppContext.BaseDirectory, "Data", "sweets.json");
var catalog = new SweetCatalogLoader().Load(catalogPath);

ISweet Get(string name) => catalog.First(s => s.Name == name);
var gift = new GiftBuilder("Детский новогодний подарок")
    .WithBox(new GiftBox("Коробка «Дед Мороз»", 120))
    .AddSweet(Get("Мишка на Севере"), 3)
    .AddSweet(Get("Трюфель тёмный"), 2)
    .AddSweet(Get("Петушок на палочке"), 2)
    .AddSweet(Get("Леденец Ёлочка"), 2)
    .AddSweet(Get("Карамель Снежинка"), 5)
    .AddSweet(Get("Шоколад молочный"))
    .AddSweet(Get("Зефир ванильный"), 2)
    .AddSweet(Get("Печенье Новогоднее"), 3)
    .Build();

PrintGift("Состав подарка", gift);
Console.WriteLine($"\nУпаковка: {gift.Box.Name} ({gift.Box.Weight} г)");
Console.WriteLine($"Вес сладостей: {gift.SweetsWeight:F1} г");
Console.WriteLine($"Общий вес подарка: {gift.TotalWeight:F1} г");
Console.WriteLine($"Общая калорийность: {gift.TotalCalories:F1} ккал");
gift.Sort(new SugarComparer());
PrintGift("Сортировка по содержанию сахара (по возрастанию)", gift);
const double minSugar = 40;
const double maxSugar = 75;
Console.WriteLine($"\n=== Сладости с содержанием сахара {minSugar}–{maxSugar} % ===");
foreach (var sweet in gift.FindBySugarRange(minSugar, maxSugar).Distinct())
{
    Console.WriteLine($"  {sweet.GetDescription()}");
}

static void PrintGift(string title, Gift gift)
{
    Console.WriteLine($"\n=== {title} ===");
    foreach (var sweet in gift)
    {
        Console.WriteLine($"  {sweet.Name,-22} {sweet.Weight,5:F1} г  сахар {sweet.SugarPercent,5:F1} %");
    }
}
