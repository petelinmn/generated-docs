---
title: "Files and streams"
lang: en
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

# Files and streams

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

`File` for simple operations, `Stream` for bytes and large volumes, `StreamReader`/`StreamWriter` for text.

## Key ideas

- Release streams with `await using`.
- One `Read` may return part of the data.
- Process large files in pieces.
- Replace a file through a temporary file and a rename.
- A path from a user is a threat.

## Minimal example

```csharp
await File.WriteAllTextAsync("note.txt", "hello");
string text = await File.ReadAllTextAsync("note.txt");
```

## When to use and when not

- ✅ Configuration, reports, import and export, data processing.
- ❌ Searchable data with concurrent changes is a database's job.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | `File`, `Stream`, lines, partial reads |
| [2. Advanced](advanced.en.md) | safe replacement, paths, compression, performance |
| [3. Expert](expert.en.md) | buffers, `FileMode`, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | [code/Examples](code/Examples/Ex01_Basics.cs) |
| 6. Tests | [code/Tests](code/Tests/Tests.cs): `dotnet test` in `code/` |

## Related materials

- Prerequisites: [memory and GC](../12-memory-and-gc/overview.en.md), [async/await](../10-async-await/overview.en.md)
- Alongside: [Span and Memory](../12a-span-and-memory/overview.en.md), [file upload](../../recipes/file-upload/overview.en.md)
- Python analogue: [Files and I/O](../../../python/modules/11-files-and-io/overview.en.md)
- [Go I/O and encoding](../../../golang/modules/11-io-and-encoding/overview.en.md)
- [Rust I/O and serde](../../../rust/modules/14-io-and-serde/overview.en.md)
- Strings and text: [02a · Strings and text in .NET](../02a-strings-and-text/overview.en.md) — comparison, cultures, Unicode, encodings, formatting, regular expressions
