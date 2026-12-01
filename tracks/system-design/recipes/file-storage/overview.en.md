---
title: "Designing file storage"
lang: en
track: system-design
kind: recipe
doc: overview
slug: file-storage
part: 3
levels: [1, 2, 3, 4, 5, 6]
tags: [file-storage,chunking,deduplication,object-storage,sync,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Designing file storage

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

How to design storage with sync: chunks by hash, metadata and versions, conflicts, garbage collection.

## Key ideas

- Metadata apart from content.
- A file is a list of chunk hashes.
- Upload first, commit the version second.
- A conflict shows up through the base version.

## Minimal example

```csharp
var store = new ChunkStore();
var manifest = ChunkStore.Split(file, 4).Select(store.Put).ToList();
byte[] restored = store.Assemble(manifest);
```

## When to use and when not

- ✅ Large files, many versions and devices.
- ❌ A few attachments: object storage without your own chunking.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | requirements, estimates, chunks |
| [2. Advanced](advanced.en.md) | versions, sync, garbage |
| [3. Expert](expert.en.md) | shifting, durability, security, interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | [code/Examples](code/Examples/Ex01_Chunks.cs) |
| 6. Tests | [code/Tests](code/Tests/StorageTests.cs): `dotnet test` in `code/` |

## Related materials

- Prerequisites: [data storage](../../modules/04-data-storage/overview.en.md)
- Alongside: [payment system](../payment-system/overview.en.md), [ticket booking](../ticket-booking/overview.en.md)
- [Recipe: video platform](../video-platform/overview.en.md)
