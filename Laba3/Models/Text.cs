using System.Xml.Serialization;

namespace TextTokenizer.Models;
[XmlRoot("Text")]
public class Text
{
    [XmlArray("Sentences")]
    [XmlArrayItem("Sentence")]
    public List<Sentence> Sentences { get; set; } = new();
    public IEnumerable<Sentence> SentencesByWordCount() =>
        Sentences.OrderBy(s => s.WordCount);
    public IEnumerable<Sentence> SentencesByLength() =>
        Sentences.OrderBy(s => s.Length);
    public IEnumerable<string> FindWordsInQuestions(int length) =>
        Sentences
            .Where(s => s.IsQuestion)
            .SelectMany(s => s.Words)
            .Where(w => w.Length == length)
            .Select(w => w.Value.ToLowerInvariant())
            .Distinct();
    public int RemoveConsonantWords(int length) =>
        RemoveWords(w => w.Length == length && w.StartsWithConsonant);
    public int ReplaceWordsInSentence(int sentenceIndex, int length, string replacement)
    {
        if (sentenceIndex < 0 || sentenceIndex >= Sentences.Count)
            throw new ArgumentOutOfRangeException(nameof(sentenceIndex), "Нет предложения с таким номером.");

        int count = Sentences[sentenceIndex].ReplaceWords(length, replacement);
        Sentences.RemoveAll(s => s.WordCount == 0);
        return count;
    }
    public int RemoveStopWords(ISet<string> stopWords) =>
        RemoveWords(w => stopWords.Contains(NormalizeWord(w.Value)));

    public static string NormalizeWord(string value) =>
        value.ToLowerInvariant().Replace('’', '\'');

    private int RemoveWords(Predicate<Word> predicate)
    {
        int total = 0;
        foreach (var sentence in Sentences)
            total += sentence.RemoveWords(predicate);
        Sentences.RemoveAll(s => s.WordCount == 0);
        return total;
    }

    public override string ToString() =>
        string.Join(" ", Sentences.Select(s => s.ToString()));
}
