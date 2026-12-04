using System.Text;
using TextTokenizer.Models;
using TextTokenizer.Parsing;
using TextTokenizer.Services;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

string dataDir = Path.Combine(AppContext.BaseDirectory, "Data");
string inputPath = args.Length > 0 ? args[0] : Path.Combine(dataDir, "input.txt");
string xmlPath = Path.Combine(AppContext.BaseDirectory, "text.xml");

if (!File.Exists(inputPath))
{
    Console.WriteLine($"Файл не найден: {inputPath}");
    return;
}

ITextParser parser = new RegexTextParser();
string source = File.ReadAllText(inputPath, Encoding.UTF8);
Text text = parser.Parse(source);

Console.WriteLine($"Файл: {inputPath}");
Console.WriteLine($"Загружено предложений: {text.Sentences.Count}");

while (true)
{
    Console.WriteLine();
    Console.WriteLine("=== Меню ===");
    Console.WriteLine("1. Предложения по возрастанию количества слов");
    Console.WriteLine("2. Предложения по возрастанию длины");
    Console.WriteLine("3. Слова заданной длины в вопросительных предложениях");
    Console.WriteLine("4. Удалить слова заданной длины, начинающиеся с согласной");
    Console.WriteLine("5. Заменить слова заданной длины в предложении на подстроку");
    Console.WriteLine("6. Удалить стоп-слова");
    Console.WriteLine("7. Экспорт в XML");
    Console.WriteLine("8. Показать текущий текст");
    Console.WriteLine("9. Вернуть исходный текст");
    Console.WriteLine("0. Выход");

    int choice = ReadInt("Ваш выбор: ", 0);
    Console.WriteLine();

    switch (choice)
    {
        case 0:
            return;

        case 1:
            PrintSentences(text.SentencesByWordCount(), s => $"[слов: {s.WordCount}]");
            break;

        case 2:
            PrintSentences(text.SentencesByLength(), s => $"[длина: {s.Length}]");
            break;

        case 3:
        {
            int length = ReadInt("Длина слова: ", 1);
            var words = text.FindWordsInQuestions(length).ToList();
            if (words.Count == 0)
                Console.WriteLine("Таких слов в вопросительных предложениях нет.");
            else
                Console.WriteLine($"Найдено {words.Count}: {string.Join(", ", words)}");
            break;
        }

        case 4:
        {
            int length = ReadInt("Длина слова: ", 1);
            int removed = text.RemoveConsonantWords(length);
            Console.WriteLine($"Удалено слов: {removed}");
            break;
        }

        case 5:
        {
            if (text.Sentences.Count == 0) { Console.WriteLine("Текст пуст."); break; }
            int number = ReadInt($"Номер предложения (1..{text.Sentences.Count}): ", 1);
            if (number > text.Sentences.Count) { Console.WriteLine("Нет предложения с таким номером."); break; }
            int length = ReadInt("Длина заменяемых слов: ", 1);
            Console.Write("Подстрока для замены: ");
            string replacement = Console.ReadLine() ?? string.Empty;

            int replaced = text.ReplaceWordsInSentence(number - 1, length, replacement);
            Console.WriteLine($"Заменено слов: {replaced}");
            if (replaced > 0 && number - 1 < text.Sentences.Count)
                Console.WriteLine($"Результат: {text.Sentences[number - 1]}");
            break;
        }

        case 6:
        {
            var stopWords = StopWordsProvider.Load(
                Path.Combine(dataDir, "stopwords_ru.txt"),
                Path.Combine(dataDir, "stopwords_en.txt"));
            int removed = text.RemoveStopWords(stopWords);
            Console.WriteLine($"Загружено стоп-слов: {stopWords.Count}. Удалено слов: {removed}");
            break;
        }

        case 7:
            TextXmlExporter.Export(text, xmlPath);
            Console.WriteLine($"Текст сохранён в файл: {xmlPath}");
            break;

        case 8:
            PrintSentences(text.Sentences, _ => string.Empty);
            break;

        case 9:
            text = parser.Parse(source);
            Console.WriteLine($"Исходный текст восстановлен ({text.Sentences.Count} предложений).");
            break;

        default:
            Console.WriteLine("Неизвестный пункт меню.");
            break;
    }
}

static int ReadInt(string prompt, int min)
{
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine()?.Trim(), out int value) && value >= min)
            return value;
        Console.WriteLine($"Введите целое число не меньше {min}.");
    }
}

static void PrintSentences(IEnumerable<Sentence> sentences, Func<Sentence, string> info)
{
    int i = 1;
    foreach (var s in sentences)
    {
        string extra = info(s);
        Console.WriteLine(extra.Length > 0 ? $"{i}. {s} {extra}" : $"{i}. {s}");
        i++;
    }
    if (i == 1) Console.WriteLine("(пусто)");
}
