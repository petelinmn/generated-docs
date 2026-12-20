---
title: "Файлы и потоки"
lang: ru
track: csharp
kind: module
doc: overview
slug: 12b-files-and-streams
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [files,streams,file-io,encoding,compression]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-07
---

# Файлы и потоки

🌐 **Русский** · [English](overview.en.md)

## Коротко

`File` — для простых операций, `Stream` — для байтов и больших объёмов, `StreamReader`/`StreamWriter` — для текста.

## Ключевые идеи

- Потоки освобождают через `await using`.
- Один `Read` может вернуть часть данных.
- Большие файлы обрабатывают по частям.
- Замена файла — через временный файл и переименование.
- Путь от пользователя — угроза.

## Минимальный пример

```csharp
await File.WriteAllTextAsync("note.txt", "hello");
string text = await File.ReadAllTextAsync("note.txt");
```

## Когда применять, а когда нет

- ✅ Конфигурация, отчёты, импорт и экспорт, обработка данных.
- ❌ Данные с поиском и конкурентными изменениями — это задача базы.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `File`, `Stream`, строки, частичное чтение |
| [2. Продвинутая теория](advanced.ru.md) | безопасная замена, пути, сжатие, производительность |
| [3. Экспертная теория](expert.ru.md) | буферы, `FileMode`, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | [code/Examples](code/Examples/Ex01_Basics.cs) |
| 6. Тесты | [code/Tests](code/Tests/Tests.cs): `dotnet test` в `code/` |

## Связанные материалы

- Пререквизиты: [память и GC](../12-memory-and-gc/overview.ru.md), [async/await](../10-async-await/overview.ru.md)
- Рядом: [Span и Memory](../12a-span-and-memory/overview.ru.md), [загрузка файлов](../../recipes/file-upload/overview.ru.md)
- Аналог в Python: [Файлы и ввод-вывод](../../../python/modules/11-files-and-io/overview.ru.md)
- [Ввод-вывод и кодирование в Go](../../../golang/modules/11-io-and-encoding/overview.ru.md)
- [Ввод-вывод и serde в Rust](../../../rust/modules/14-io-and-serde/overview.ru.md)
- Строки и текст: [02a · Строки и текст в .NET](../02a-strings-and-text/overview.ru.md) — сравнение, культуры, Unicode, кодировки, форматирование, регулярные выражения
