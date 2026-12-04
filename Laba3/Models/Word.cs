using System.Xml.Serialization;

namespace TextTokenizer.Models;
public class Word : Token
{
    private const string Consonants = "бвгджзйклмнпрстфхцчшщbcdfghjklmnpqrstvwxyz";

    public Word() { }

    public Word(string value) : base(value) { }

    [XmlIgnore]
    public int Length => Value.Length;
    [XmlIgnore]
    public bool StartsWithConsonant =>
        Value.Length > 0 && Consonants.IndexOf(char.ToLowerInvariant(Value[0])) >= 0;
}
