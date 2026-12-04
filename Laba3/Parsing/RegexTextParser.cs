using System.Text.RegularExpressions;
using TextTokenizer.Models;

namespace TextTokenizer.Parsing;
public class RegexTextParser : ITextParser
{
    private static readonly Regex TokenRegex = new(
        @"\p{N}+(?:[.,]\p{N}+)+|[\p{L}\p{N}]+(?:[-'’][\p{L}\p{N}]+)*|\S",
        RegexOptions.Compiled);

    public Text Parse(string content)
    {
        var text = new Text();
        var current = new Sentence();
        bool ended = false;
        int prevEnd = 0;

        foreach (Match m in TokenRegex.Matches(content ?? string.Empty))
        {
            bool adjacent = m.Index == prevEnd;
            prevEnd = m.Index + m.Length;

            char first = m.Value[0];
            Token token = char.IsLetterOrDigit(first) ? new Word(m.Value) : new Punctuation(m.Value);

            if (ended)
            {
                bool belongs = token is Punctuation p &&
                               (p.IsSentenceEnd || p.IsClosing || (p.IsQuote && adjacent));

                if (!belongs)
                {
                    AddSentence(text, current);
                    current = new Sentence();
                    ended = false;
                }
            }

            current.Tokens.Add(token);

            if (token is Punctuation end && end.IsSentenceEnd)
                ended = true;
        }

        AddSentence(text, current);
        return text;
    }

    private static void AddSentence(Text text, Sentence sentence)
    {
        if (sentence.WordCount > 0)
            text.Sentences.Add(sentence);
    }
}
