---
title: "Строки и текст в .NET"
lang: ru
track: csharp
kind: module
doc: overview
slug: 02a-strings-and-text
part: 1
levels: [1, 2, 3, 4, 5, 6]
tags: [string, stringbuilder, string-comparison, culture, unicode, rune, encoding, utf-8, formatting, regex, search-values, span, string-interning, icu]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Строки и текст в .NET

🌐 **Русский** · [English](overview.en.md)

## Коротко

Текст в .NET — это не только `string`. Вокруг него — десятки инструментов: литералы разных видов, `StringBuilder` и обработчики интерполяции, порядковое и лингвистическое сравнение, `SearchValues`, `Rune` и графемы, кодировки, форматы чисел и дат, `CompositeFormat`, четыре движка регулярных выражений, экранирование для URL и HTML. Этот модуль — справочник по всем этим инструментам: что это, когда брать, как устроено внутри, сколько стоит и где подвохи. Сам тип `string` впервые появляется в [модуле 02](../02-types-and-variables/overview.ru.md), `Span<T>` подробно разобран в [модуле 12a](../12a-span-and-memory/overview.ru.md).

## Ключевые идеи

- `string` — неизменяемая последовательность UTF-16. `Length` считает `char`, а не видимые символы: эмодзи занимает 2–4 `char`.
- Сравнение бывает порядковым (по кодам) и лингвистическим (по правилам культуры). Ключи, идентификаторы и протоколы — `Ordinal`; передавайте `StringComparison` явно: `IndexOf(string)` и `StartsWith(string)` по умолчанию зависят от культуры, а `Contains` и `==` — нет.
- Данные для машин форматируйте и разбирайте с `CultureInfo.InvariantCulture`: в tr-TR `double.TryParse("1.5")` даёт 15.
- Сборка строки в цикле — `StringBuilder`, строка известной длины — `string.Create`, разбор на горячем пути — span, `SearchValues` и альтернативный поиск в словаре без выделений.
- UTF-8 без BOM — кодировка по умолчанию; свойство `Encoding.UTF8` пишет BOM.
- Шаблоны регулярных выражений — `[GeneratedRegex]` с таймаутом; недоверенные — `NonBacktracking`; `\d` принимает цифры любых алфавитов.
- Лингвистические операции выполняет ICU и стоят в 10–20 раз дороже порядковых.

## Минимальный пример

```csharp
var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
headers["Content-Type"] = "text/plain";
Console.WriteLine(headers.ContainsKey("content-type"));              // True

double price = double.Parse("1.5", CultureInfo.InvariantCulture);
string line = string.Create(CultureInfo.InvariantCulture, $"price={price:F2}");
Console.WriteLine(line);                                             // price=1.50

var sb = new StringBuilder();
foreach (var word in "a b c".Split(' ')) sb.Append(word).Append(';');
Console.WriteLine(sb.ToString());                                    // a;b;c;
```

## Когда применять, а когда нет

- ✅ Разбор и формирование текста, файлов, протоколов; ключи без учёта регистра; многоязычный интерфейс; поиск по шаблону; разбор производительности и ревью кода со строками; подготовка к собеседованию.
- ❌ Первое знакомство с `string` — начните с [модуля 02](../02-types-and-variables/basics.ru.md). JSON — в [модуле 12c](../12c-system-text-json/overview.ru.md), даты — в [модуле 09a](../09a-date-and-time/overview.ru.md).

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | карта инструментов, литералы, сборка, сравнение, поиск, Unicode, кодировки, форматирование, регулярные выражения, как выбрать |
| [2. Продвинутая теория](advanced.ru.md) | правила сравнения по умолчанию, турецкая «I», компараторы, сборка без выделений, разбор на span, `SearchValues`, нормализация, BOM, движки `Regex` и ReDoS, экранирование |
| [3. Экспертная теория](expert.ru.md) | устройство `string` и `StringBuilder`, интернирование, обработчики интерполяции, хеш-коды, ICU, внутренности `Regex`, замеры, справочник, подвохи, code review, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md): слаг, графемы, обрезка UTF-8, разбор без выделений, частые слова, мини-шаблонизатор |
| 5. Запускаемые примеры | [code/Examples](code/Examples/Ex01_Basics.cs) |
| 6. Тесты | [code/Tests](code/Tests/Tests.cs): `dotnet test` в `code/` |

## Связанные материалы

- [Глобализация и локализация](../09b-globalization-and-localization/overview.ru.md)
- Пререквизиты: [02 · Типы и переменные](../02-types-and-variables/overview.ru.md)
- Дальше: [12a · Span и Memory](../12a-span-and-memory/overview.ru.md), [19 · Производительность](../19-performance/overview.ru.md)
- Рядом: [06a · Справочник коллекций .NET](../06a-collections-catalog/overview.ru.md), [09a · Дата и время](../09a-date-and-time/overview.ru.md), [12b · Файлы и потоки](../12b-files-and-streams/overview.ru.md), [12c · System.Text.Json](../12c-system-text-json/overview.ru.md)
- Без привязки к языку: [Строковые алгоритмы](../../../algorithms/modules/13-string-algorithms/overview.ru.md), [Представление данных](../../../computer-architecture/modules/01-data-representation/overview.ru.md), [XSS](../../../application-security/modules/03-xss/overview.ru.md)
- Аналоги: [JavaScript](../../../javascript/modules/08-strings-numbers-dates-regex/overview.ru.md), [Go](../../../golang/modules/02-slices-maps-strings/overview.ru.md), [Rust](../../../rust/modules/04-collections-and-strings/overview.ru.md), [Python](../../../python/modules/02-types-and-data-structures/overview.ru.md)
- Числа: [02b · Справочник чисел и математики .NET](../02b-numeric-types-and-math/overview.ru.md) — переполнение, точность, `decimal`, округление, обобщённая математика
