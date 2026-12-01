---
title: "Video platform: advanced"
lang: en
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

# Video platform: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Diagram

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

## Adaptive bitrate

The player gets a list of qualities and chooses by network speed and buffer:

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

This is a simplified rule; real players smooth measurements so quality does not jump.

## The view counter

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

Precision is traded for load: whatever was not flushed is lost.

## Common mistakes

- ❌ Updating a database row on every view.
- ❌ No limit on upload size and type.
- ❌ Treating an uploaded file as safe without checks.

## Sources

- [RFC 8216: HTTP Live Streaming](https://www.rfc-editor.org/rfc/rfc8216)
- [Content Delivery Network](https://learn.microsoft.com/azure/architecture/best-practices/cdn)
