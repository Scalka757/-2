# Лабораторная №3 — Токенизация текста (C#)

Требуется .NET 8 SDK.

    dotnet run                      # берёт Data/input.txt
    dotnet run -- путь/к/файлу.txt  # свой текст (UTF-8)

Структура:
- Models/    — Token (абстр.), Word, Punctuation, Sentence, Text
- Parsing/   — ITextParser, RegexTextParser (Парсер 2: Regex)
- Services/  — StopWordsProvider, TextXmlExporter (XmlSerializer)
- Data/      — input.txt, stopwords_ru.txt, stopwords_en.txt
- Program.cs — консольное меню для заданий 1–7

XML сохраняется в text.xml рядом с исполняемым файлом (bin/Debug/net8.0/).
