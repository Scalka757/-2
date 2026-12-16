using System.Text;
using System.Text.RegularExpressions;

namespace ConcordanceApp;

public class ConcordanceEntry
{
    public int Count { get; set; }

    public SortedSet<int> Lines { get; } = new();
}

public class Text
{
    private readonly List<string> _lines;

    public Text(IEnumerable<string> lines) => _lines = lines.ToList();

    public Text(string content)
        : this(content.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None)) { }

    public IReadOnlyList<string> Lines => _lines;

    private static readonly Regex WordRegex =
        new(@"\p{L}+(?:['’\-]\p{L}+)*", RegexOptions.Compiled);

    public SortedDictionary<string, ConcordanceEntry> BuildConcordance()
    {
        var dict = new Dictionary<string, ConcordanceEntry>();

        for (int i = 0; i < _lines.Count; i++)
        {
            int lineNumber = i + 1;
            foreach (Match m in WordRegex.Matches(_lines[i]))
            {
                string word = m.Value.ToLowerInvariant();

                if (!dict.TryGetValue(word, out var entry))
                {
                    entry = new ConcordanceEntry();
                    dict[word] = entry;
                }

                entry.Count++;
                entry.Lines.Add(lineNumber); // SortedSet сам убирает повторы
            }
        }

        return new SortedDictionary<string, ConcordanceEntry>(dict, StringComparer.Ordinal);
    }

    public string FormatConcordance(int width = 20)
    {
        var sb = new StringBuilder();
        foreach (var (word, entry) in BuildConcordance())
        {
            string left = word.PadRight(width, '.');
            sb.AppendLine($"{left}{entry.Count}: {string.Join(' ', entry.Lines)}");
        }
        return sb.ToString();
    }
}
