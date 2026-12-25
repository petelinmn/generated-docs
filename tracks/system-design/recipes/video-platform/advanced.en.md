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
updated: 2026-12-25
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

## HLS playlists

A player starts not with video but with a list. The master playlist enumerates the qualities, and each quality has its own list of segments:

```csharp
public sealed record Variant(string Name, int PeakBitsPerSecond, int Width, int Height);

public static class HlsPlaylists
{
    // The entry point of the player: one line per quality.
    public static string Master(IEnumerable<Variant> variants)
    {
        var text = new StringBuilder("#EXTM3U
");
        foreach (var v in variants.OrderBy(v => v.PeakBitsPerSecond))
            text.Append(CultureInfo.InvariantCulture,
                    $"#EXT-X-STREAM-INF:BANDWIDTH={v.PeakBitsPerSecond},RESOLUTION={v.Width}x{v.Height}
")
                .Append($"{v.Name}/index.m3u8
");
        return text.ToString();
    }

    // The segments of one quality. ENDLIST says that no more will appear.
    public static string Media(IReadOnlyList<double> segmentSeconds)
    {
        var text = new StringBuilder("#EXTM3U
#EXT-X-VERSION:3
#EXT-X-PLAYLIST-TYPE:VOD
");
        text.Append(CultureInfo.InvariantCulture,
            $"#EXT-X-TARGETDURATION:{(int)Math.Ceiling(segmentSeconds.Max())}
");
        for (var i = 0; i < segmentSeconds.Count; i++)
            text.Append(CultureInfo.InvariantCulture, $"#EXTINF:{segmentSeconds[i]:0.000},
{i}.ts
");
        return text.Append("#EXT-X-ENDLIST
").ToString();
    }
}
```

[Ex04_Playlists.cs](code/Examples/Ex04_Playlists.cs)

`BANDWIDTH` is the peak bitrate of a quality in bits per second: the player uses it to decide whether the network can cope. `CultureInfo.InvariantCulture` is required: on a server with a Russian culture a duration would be written as `2,500`, and in `#EXTINF` the comma separates the title.

The player switches quality at a segment boundary, so all qualities are cut at the same places and every segment starts with a key frame.

## What to cache and how

| File | Changes | Header |
|---|---|---|
| segment | never (a new processing run means a new path) | `Cache-Control: public, max-age=31536000, immutable` |
| playlist of a ready video | rarely: a quality was added | a short lifetime, say `max-age=60` |
| playlist of a live stream | every segment | seconds |

A versioned path (`/v42/720p/0.ts`) removes the need to purge the cache: a fixed video gets new addresses.

## Upload and protecting the pipeline

- The client uploads in parts through signed links and can resume after a break, see [file storage](../file-storage/overview.en.md).
- The type is checked by content, not by extension; size and duration are limited.
- The transcoder parses other people's files in complex formats: it runs in an isolated container without network or secrets, with time and memory limits.
- A worker takes a job on a temporary lease and renews it: if it dies, another gets the job.

## Common mistakes

- ❌ Updating a database row on every view.
- ❌ No limit on upload size and type.
- ❌ Treating an uploaded file as safe without checks.

## Sources

- [RFC 8216: HTTP Live Streaming](https://www.rfc-editor.org/rfc/rfc8216)
- [Content Delivery Network](https://learn.microsoft.com/azure/architecture/best-practices/cdn)
- [HTTP Live Streaming: playlist tags (RFC 8216)](https://www.rfc-editor.org/rfc/rfc8216#section-4.3)
