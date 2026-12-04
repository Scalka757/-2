using System.Xml.Serialization;

namespace TextTokenizer.Models;

/// <summary>Базовый класс токена: слово или знак препинания.</summary>
[XmlInclude(typeof(Word))]
[XmlInclude(typeof(Punctuation))]
public abstract class Token
{
    [XmlAttribute("value")]
    public string Value { get; set; } = string.Empty;

    protected Token() { }

    protected Token(string value)
    {
        Value = value ?? string.Empty;
    }

    public override string ToString() => Value;
}
