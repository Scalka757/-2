using System.Text;
using System.Xml.Serialization;

namespace TextTokenizer.Models;
public class Sentence
{
    [XmlElement("Word", typeof(Word))]
    [XmlElement("Punctuation", typeof(Punctuation))]
    public List<Token> Tokens { get; set; } = new();

    [XmlIgnore]
    public IEnumerable<Word> Words => Tokens.OfType<Word>();

    [XmlIgnore]
    public int WordCount => Tokens.OfType<Word>().Count();
    [XmlIgnore]
    public int Length => ToString().Length;
    [XmlIgnore]
    public bool IsQuestion
    {
        get
        {
            for (int i = Tokens.Count - 1; i >= 0; i--)
            {
                if (Tokens[i] is not Punctuation p) return false;
                if (p.Value == "?") return true;
                if (!p.IsSentenceEnd && !p.IsClosing && !p.IsQuote) return false;
            }
            return false;
        }
    }
    public int RemoveWords(Predicate<Word> predicate)
    {
        int removed = Tokens.RemoveAll(t => t is Word w && predicate(w));
        if (removed > 0) CleanPunctuation();
        return removed;
    }
    public int ReplaceWords(int length, string replacement)
    {
        replacement ??= string.Empty;
        int count = 0;
        for (int i = Tokens.Count - 1; i >= 0; i--)
        {
            if (Tokens[i] is Word w && w.Length == length)
            {
                if (replacement.Length == 0) Tokens.RemoveAt(i);
                else Tokens[i] = new Word(replacement);
                count++;
            }
        }
        if (replacement.Length == 0 && count > 0) CleanPunctuation();
        return count;
    }
    private void CleanPunctuation()
    {
        bool changed;
        do
        {
            changed = false;
            for (int i = 0; i < Tokens.Count; i++)
            {
                if (Tokens[i] is not Punctuation p || !p.IsSeparator) continue;

                bool leading = i == 0;
                bool afterSeparator = i > 0 && Tokens[i - 1] is Punctuation prev && prev.IsSeparator;
                bool beforeEnd = i + 1 < Tokens.Count && Tokens[i + 1] is Punctuation next
                                 && (next.IsSentenceEnd || next.IsClosing);
                bool atEnd = i == Tokens.Count - 1;

                if (leading || afterSeparator || beforeEnd || atEnd)
                {
                    Tokens.RemoveAt(i);
                    changed = true;
                    break;
                }
            }
        } while (changed);
    }
    public override string ToString()
    {
        var sb = new StringBuilder();
        bool suppressSpace = true;
        bool quoteOpen = false;

        foreach (var token in Tokens)
        {
            bool spaceBefore = !suppressSpace;
            bool suppressAfter = false;

            if (token is Punctuation p)
            {
                if (p.IsQuote)
                {
                    if (!quoteOpen) { quoteOpen = true; suppressAfter = true; }
                    else { quoteOpen = false; spaceBefore = false; }
                }
                else if (p.IsOpening) suppressAfter = true;
                else if (p.NoSpaceBeforeWhenPrinted) spaceBefore = false;
            }

            if (spaceBefore) sb.Append(' ');
            sb.Append(token.Value);
            suppressSpace = suppressAfter;
        }

        return sb.ToString();
    }
}
