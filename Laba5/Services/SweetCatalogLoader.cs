using System.Text.Json;
using NewYearGift.Models.Sweets;

namespace NewYearGift.Services;
public class SweetCatalogLoader
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNameCaseInsensitive = true };

    public IReadOnlyList<ISweet> Load(string path)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException("Файл каталога сладостей не найден.", path);
        }

        var dtos = JsonSerializer.Deserialize<List<SweetDto>>(File.ReadAllText(path), Options)
                   ?? new List<SweetDto>();

        return dtos.Select(SweetFactory.Create).ToList();
    }
}
