using System.Text;
using TextTokenizer.Models;

namespace TextTokenizer.Services;

/// <summary>Загружает стоп-слова из текстовых файлов (одно слово в строке).</summary>
public static class StopWordsProvider
{
    public static HashSet<string> Load(params string[] files)
    {
        var set = new HashSet<string>();
        foreach (var file in files)
        {
            if (!File.Exists(file))
            {
                Console.WriteLine($"Предупреждение: файл стоп-слов не найден: {file}");
                continue;
            }

            foreach (var line in File.ReadLines(file, Encoding.UTF8))
            {
                var word = Text.NormalizeWord(line.Trim().TrimStart('\uFEFF'));
                if (word.Length > 0)
                    set.Add(word);
            }
        }
        return set;
    }
}
