---
title: "Видеохостинг: продвинутая теория"
lang: ru
track: system-design
kind: recipe
doc: advanced
slug: video-platform
part: 3
tags: [video,transcoding,adaptive-streaming,cdn,queue,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-01
---

# Видеохостинг: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Схема

```mermaid
flowchart LR
  U["uploader"] -- "signed URL" --> S[("source storage")]
  S --> Q["job queue"]
  Q --> W["transcoding workers"]
  W --> O[("segments")]
  O --> C["CDN"]
  C --> V["viewer"]
  W --> M[("metadata")]
```

## Адаптивный битрейт

Плеер получает список качеств и выбирает по скорости сети и запасу буфера:

```csharp
public static class Player
{
    // Keep a safety margin; with a nearly empty buffer take the lowest quality.
    public static Rendition Choose(
        IReadOnlyList<Rendition> ladder, double measuredKbps, TimeSpan buffered, double margin = 0.8)
    {
        var byRate = ladder.OrderBy(r => r.Kbps).ToList();
        if (buffered < TimeSpan.FromSeconds(4)) return byRate[0];
        return byRate.LastOrDefault(r => r.Kbps <= measuredKbps * margin) ?? byRate[0];
    }
}
```

[Ex02_Adaptive.cs](code/Examples/Ex02_Adaptive.cs)

Это упрощённое правило; настоящие плееры сглаживают измерения, чтобы качество не прыгало.

## Счётчик просмотров

```csharp
public sealed class ViewCounter
{
    private ConcurrentDictionary<string, long> _current = new();
    private readonly ReaderWriterLockSlim _swap = new();

    public void View(string videoId)
    {
        _swap.EnterReadLock();                 // many writers at once
        try { _current.AddOrUpdate(videoId, 1, (_, n) => n + 1); }
        finally { _swap.ExitReadLock(); }
    }

    // One write per video per interval instead of one per view.
    // The price: counts still in memory are lost if the process dies.
    public IReadOnlyDictionary<string, long> Drain()
    {
        _swap.EnterWriteLock();
        try
        {
            var batch = _current;
            _current = new();
            return batch;
        }
        finally { _swap.ExitWriteLock(); }
    }
}
```

[Ex03_ViewCounter.cs](code/Examples/Ex03_ViewCounter.cs)

Точность меняют на нагрузку: теряется то, что не успели сбросить.

## Частые ошибки

- ❌ Обновлять строку в базе на каждый просмотр.
- ❌ Не ограничивать размер и тип загружаемого.
- ❌ Считать загруженный файл безопасным без проверки.

## Источники

- [RFC 8216: HTTP Live Streaming](https://www.rfc-editor.org/rfc/rfc8216)
- [Content Delivery Network](https://learn.microsoft.com/azure/architecture/best-practices/cdn)
