using System.Text.RegularExpressions;
using TextTokenizer.Models;

namespace TextTokenizer.Parsing;

/// <summary>
/// Парсер 2: разбивает текст на токены с помощью регулярного выражения,
/// затем собирает токены в предложения, а предложения — в текст.
/// Работает с русским и английским текстом.
/// </summary>
public class RegexTextParser : ITextParser
{
    // 1) десятичные числа 3.14 / 2,5
    // 2) слово: буквы/цифры, внутри допускаются дефис и апостроф (из-за, don't, well-known)
    // 3) любой другой непробельный символ — знак препинания
    private static readonly Regex TokenRegex = new(
        @"\p{N}+(?:[.,]\p{N}+)+|[\p{L}\p{N}]+(?:[-'’][\p{L}\p{N}]+)*|\S",
        RegexOptions.Compiled);

    public Text Parse(string content)
    {
        var text = new Text();
        var current = new Sentence();
        bool ended = false;     // в текущем предложении уже встретился знак конца предложения
        int prevEnd = 0;        // индекс конца предыдущего токена (для проверки «слитности»)

        foreach (Match m in TokenRegex.Matches(content ?? string.Empty))
        {
            bool adjacent = m.Index == prevEnd;
            prevEnd = m.Index + m.Length;

            char first = m.Value[0];
            Token token = char.IsLetterOrDigit(first) ? new Word(m.Value) : new Punctuation(m.Value);

            if (ended)
            {
                // После «.», «!», «?» к тому же предложению относятся ещё знаки конца
                // («?!», «...») и закрывающие скобки/кавычки.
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
        // Фрагменты без единого слова (например, одинокие знаки) в текст не добавляем.
        if (sentence.WordCount > 0)
            text.Sentences.Add(sentence);
    }
}
