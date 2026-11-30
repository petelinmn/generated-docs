---
title: "Файловое хранилище: продвинутая теория"
lang: ru
track: system-design
kind: recipe
doc: advanced
slug: file-storage
part: 3
tags: [file-storage,chunking,deduplication,object-storage,sync,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Файловое хранилище: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Схема

```mermaid
flowchart LR
  C["client"] --> API["metadata API"]
  API --> DB[("metadata")]
  C -- "signed URL" --> O[("object storage")]
  API --> Q["change events"]
  Q --> N["notify other devices"]
```

## Версии и конфликты

Клиент называет версию, от которой отталкивался. Если на сервере уже другая, это конфликт: сохраняют обе копии, а не затирают молча.

```csharp
public sealed class Metadata(ChunkStore store)
{
    private readonly Lock _gate = new();
    private readonly Dictionary<string, List<FileVersion>> _files = [];

    public enum Outcome { Committed, Conflict, MissingChunks }

    public Outcome Commit(string path, int baseVersion, IReadOnlyList<string> chunks)
    {
        if (store.Missing(chunks).Count > 0) return Outcome.MissingChunks;   // upload first, then commit
        lock (_gate)
        {
            if (!_files.TryGetValue(path, out var versions)) _files[path] = versions = [];
            if (versions.Count != baseVersion) return Outcome.Conflict;      // someone else was first
            versions.Add(new FileVersion(versions.Count + 1, chunks.ToList()));
            return Outcome.Committed;
        }
    }

    public FileVersion? Latest(string path) => _files.GetValueOrDefault(path)?.LastOrDefault();

    // Keep only the newest versions of a file.
    public void Prune(string path, int keep)
    {
        lock (_gate)
        {
            var versions = _files[path];
            for (var i = 0; i < versions.Count - keep; i++)
                versions[i] = versions[i] with { Chunks = [] };
        }
    }

    // Garbage collection: delete chunks that no version refers to.
    // A real system also skips recently uploaded chunks, whose commit may be on its way.
    public int CollectGarbage()
    {
        lock (_gate)
        {
            var used = _files.Values.SelectMany(v => v).SelectMany(v => v.Chunks).ToHashSet();
            var unused = store.Hashes.Where(h => !used.Contains(h)).ToList();
            foreach (var hash in unused) store.Remove(hash);
            return unused.Count;
        }
    }
}
```

[Ex02_Versions.cs](code/Examples/Ex02_Versions.cs)

Порядок важен: **сначала загрузить части, потом зафиксировать версию**. Тогда версия никогда не ссылается на отсутствующее.

## Синхронизация

Клиент хранит курсор журнала изменений и запрашивает всё после него; уведомление лишь будит его.

## Сборка мусора

Части без ссылок удаляют в фоне. Опасность: часть уже загружена, а версия ещё не зафиксирована, поэтому недавние части не трогают.

## Частые ошибки

- ❌ «Последний записавший выигрывает» без предупреждения.
- ❌ Удалять части сразу при удалении файла: они могут быть общими.

## Источники

- [Claim Check pattern](https://learn.microsoft.com/azure/architecture/patterns/claim-check)
