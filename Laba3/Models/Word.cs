using System.Xml.Serialization;

namespace TextTokenizer.Models;

/// <summary>Слово — неразрывная последовательность букв/цифр (допускаются внутренние дефис и апостроф).</summary>
public class Word : Token
{
    private const string Consonants = "бвгджзйклмнпрстфхцчшщbcdfghjklmnpqrstvwxyz";

    public Word() { }

    public Word(string value) : base(value) { }

    [XmlIgnore]
    public int Length => Value.Length;

    /// <summary>Начинается ли слово с согласной буквы (русской или английской).</summary>
    [XmlIgnore]
    public bool StartsWithConsonant =>
        Value.Length > 0 && Consonants.IndexOf(char.ToLowerInvariant(Value[0])) >= 0;
}
