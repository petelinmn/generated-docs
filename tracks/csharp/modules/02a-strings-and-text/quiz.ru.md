---
title: "Квиз: строки и текст в .NET"
lang: ru
track: csharp
kind: module
doc: quiz
slug: 02a-strings-and-text
part: 1
tags: [string, stringbuilder, string-comparison, culture, unicode, encoding, regex]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-22
---

# Квиз: строки и текст в .NET

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Нужно собрать отчёт из 100 000 строк в цикле. Что выбрать?

- A. `report += line + "\n"`
- B. `StringBuilder` и `Append`
- C. `string.Concat(report, line)` на каждой итерации
- D. `string.Format("{0}{1}", report, line)` на каждой итерации

<details><summary>Ответ</summary>

**B.** `StringBuilder` дописывает в блоки без копирования накопленного текста, а `ToString()` создаёт строку один раз. Варианты A, C и D на каждой итерации копируют весь отчёт: O(n²). На 50 000 символов `+=` выделил 2,5 ГБ, а `StringBuilder` — 0,2 МБ. → [Базовая теория](basics.ru.md#сборка-строк)

</details>

## 2. 🟢 Что выведет код?

```csharp
string s = "naïve";
Console.WriteLine($"{s.Length} {Encoding.UTF8.GetByteCount(s)}");
```

<details><summary>Ответ</summary>

**`5 6`.** `Length` считает `char` (кодовые единицы UTF-16): `ï` — один `char`. В UTF-8 `ï` занимает 2 байта, остальные буквы — по одному. → [Базовая теория](basics.ru.md#кодировки)

</details>

## 3. 🟢 Словарь хранит заголовки HTTP, имена без учёта регистра. Какой компаратор передать?

- A. `StringComparer.CurrentCultureIgnoreCase`
- B. `StringComparer.OrdinalIgnoreCase`
- C. никакой: ключи приводить через `ToLower()`
- D. `StringComparer.InvariantCulture`

<details><summary>Ответ</summary>

**B.** Имена заголовков — идентификаторы протокола: нужно порядковое сравнение, быстрое и не зависящее от машины. A зависит от культуры (турецкая «I»), C создаёт лишние строки и тоже зависит от культуры, D чувствителен к регистру. → [Базовая теория](basics.ru.md#сравнение-строк)

</details>

## 4. 🟢 Найдите ошибку

```csharp
decimal total = 0;
foreach (var line in File.ReadLines("prices.csv"))   // "apple,1.25"
    total += decimal.Parse(line.Split(',')[1]);
```

<details><summary>Ответ</summary>

`decimal.Parse` без провайдера берёт текущую культуру. На машине с ru-RU (`,` — десятичный разделитель) вызов бросает `FormatException`, а в культурах, где `.` — разделитель групп, число молча получается неверным. Нужно `decimal.Parse(…, CultureInfo.InvariantCulture)`. → [Базовая теория](basics.ru.md#форматирование-и-разбор)

</details>

## 5. 🟢 Что вернёт `"👍🏽".Length`?

- A. 1
- B. 2
- C. 4
- D. 8

<details><summary>Ответ</summary>

**C.** Эмодзи 👍 и модификатор оттенка кожи — две кодовые точки вне базовой плоскости, каждая занимает суррогатную пару из двух `char`. `EnumerateRunes().Count()` вернёт 2, а `StringInfo.LengthInTextElements` — 1. → [Базовая теория](basics.ru.md#unicode-char-rune-и-графема)

</details>

## 6. 🟡 Что выведет код?

```csharp
string s = "a\u00ADb"; // soft hyphen between a and b
Console.WriteLine($"{s.IndexOf("ab")} {s.Contains("ab")}");
```

<details><summary>Ответ</summary>

**`0 False`.** `IndexOf(string)` без `StringComparison` сравнивает по текущей культуре, а лингвистическое сравнение игнорирует мягкий перенос. `Contains(string)` — порядковое. → [Продвинутая теория](advanced.ru.md#правила-сравнения-по-умолчанию)

</details>

## 7. 🟡 Текущая культура — tr-TR. Что вернёт `"FILE.TXT".StartsWith("file", StringComparison.CurrentCultureIgnoreCase)`?

- A. `True`
- B. `False`
- C. бросит исключение

<details><summary>Ответ</summary>

**B.** В турецком `i` в верхнем регистре — `İ`, поэтому `file` без учёта регистра — это `FİLE`, а не `FILE`. С `OrdinalIgnoreCase` результат `True`. → [Продвинутая теория](advanced.ru.md#турецкая-i)

</details>

## 8. 🟡 Сколько байт будет в файле после `File.WriteAllText(path, "hi", Encoding.UTF8)`?

- A. 2
- B. 3
- C. 4
- D. 5

<details><summary>Ответ</summary>

**D.** Свойство `Encoding.UTF8` пишет BOM — 3 байта `EF BB BF`, и ещё 2 байта занимает текст. Без параметра кодировки или с `new UTF8Encoding(false)` файл займёт 2 байта. → [Продвинутая теория](advanced.ru.md#bom-недопустимые-байты-двоичные-данные)

</details>

## 9. 🟡 Пользователи вводят собственные шаблоны поиска. Какой движок `Regex` выбрать?

- A. `RegexOptions.Compiled`
- B. `[GeneratedRegex]`
- C. `RegexOptions.NonBacktracking`
- D. интерпретатор без таймаута

<details><summary>Ответ</summary>

**C.** Только `NonBacktracking` гарантирует линейное время и не подвержен катастрофическому перебору (ReDoS). `[GeneratedRegex]` невозможен: шаблон неизвестен при сборке. `Compiled` и интерпретатор — движки с возвратом. Таймаут всё равно стоит задать. → [Продвинутая теория](advanced.ru.md#катастрофический-перебор)

</details>

## 10. 🟡 Какие вызовы выделяют память в куче? (несколько ответов)

- A. `s.Substring(1)`
- B. `s.AsSpan(1)`
- C. `s.Split(',')`
- D. `foreach (Range r in s.AsSpan().Split(','))`
- E. `int.Parse(s.AsSpan(1), CultureInfo.InvariantCulture)`

<details><summary>Ответ</summary>

**A, C.** `Substring` создаёт новую строку, `Split` — массив и строку на каждую часть. Span — окно в исходную строку, `Split` на span возвращает диапазоны, `int.Parse` принимает span. Тесты модуля проверяют, что разбор на span выделяет 0 байт. → [Продвинутая теория](advanced.ru.md#обработка-текста-на-span)

</details>

## 11. 🔴 Сколько байт занимает строка из 10 символов в 64-битном процессе?

- A. 20
- B. 32
- C. 42
- D. 48

<details><summary>Ответ</summary>

**D.** Заголовок 8 + таблица методов 8 + длина 4 + символы 20 + терминатор `'\0'` 2 = 42, с выравниванием до 8 — 48. Измерено через `GC.GetAllocatedBytesForCurrentThread`. → [Экспертная теория](expert.ru.md#устройство-string)

</details>

## 12. 🔴 Почему нельзя сохранять `string.GetHashCode()` в базу данных?

<details><summary>Ответ</summary>

Хеш строки вычисляется алгоритмом Marvin с ключом, случайным для каждого процесса: два запуска дают разные значения. Это защита от атак на хеш-таблицы (hash flooding). Для стабильного хеша нужен `XxHash64` или криптографический хеш. → [Экспертная теория](expert.ru.md#хеш-коды)

</details>

## 13. 🔴 Почему цикл `for (int i = 0; i < sb.Length; i++) Use(sb[i]);` по большому `StringBuilder` медленный?

<details><summary>Ответ</summary>

`StringBuilder` — связный список блоков, и объект хранит ссылку на последний. Индексатор ищет блок с нужной позицией, проходя список с конца, поэтому полный перебор стоит O(n × число блоков). Для чтения нужны `GetChunks()` или один `ToString()`. → [Экспертная теория](expert.ru.md#stringbuilder-связный-список-блоков)

</details>
