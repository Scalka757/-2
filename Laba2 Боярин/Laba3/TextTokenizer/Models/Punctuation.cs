using System.Xml.Serialization;

namespace TextTokenizer.Models;

/// <summary>Знак препинания (один символ).</summary>
public class Punctuation : Token
{
    private const string SentenceEnds = ".!?…";
    private const string Opening = "([{«“„";
    private const string Closing = ")]}»”’";
    private const string Separators = ",;:";
    private const string NoSpaceBefore = ",.;:!?…)]}»”’%";

    public Punctuation() { }

    public Punctuation(string value) : base(value) { }

    private char Char => Value.Length > 0 ? Value[0] : '\0';

    /// <summary>Знак, которым может заканчиваться предложение: . ! ? …</summary>
    [XmlIgnore]
    public bool IsSentenceEnd => SentenceEnds.IndexOf(Char) >= 0;

    [XmlIgnore]
    public bool IsOpening => Opening.IndexOf(Char) >= 0;

    [XmlIgnore]
    public bool IsClosing => Closing.IndexOf(Char) >= 0;

    /// <summary>Запятая, точка с запятой, двоеточие.</summary>
    [XmlIgnore]
    public bool IsSeparator => Separators.IndexOf(Char) >= 0;

    [XmlIgnore]
    public bool IsQuote => Char == '"';

    /// <summary>Нужно ли НЕ ставить пробел перед этим знаком при выводе.</summary>
    [XmlIgnore]
    public bool NoSpaceBeforeWhenPrinted => NoSpaceBefore.IndexOf(Char) >= 0;
}
