using TextTokenizer.Models;

namespace TextTokenizer.Parsing;

public interface ITextParser
{
    Text Parse(string content);
}
