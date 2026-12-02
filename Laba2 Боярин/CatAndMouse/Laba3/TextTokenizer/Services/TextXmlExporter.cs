using System.Text;
using System.Xml;
using System.Xml.Serialization;
using TextTokenizer.Models;

namespace TextTokenizer.Services;

/// <summary>Экспорт/импорт объекта Text в XML через System.Xml.Serialization.</summary>
public static class TextXmlExporter
{
    public static void Export(Text text, string path)
    {
        var serializer = new XmlSerializer(typeof(Text));
        var settings = new XmlWriterSettings
        {
            Indent = true,
            Encoding = new UTF8Encoding(false)
        };

        using var writer = XmlWriter.Create(path, settings);
        serializer.Serialize(writer, text);
    }

    public static Text Import(string path)
    {
        var serializer = new XmlSerializer(typeof(Text));
        using var reader = XmlReader.Create(path);
        return (Text)serializer.Deserialize(reader);
    }
}
