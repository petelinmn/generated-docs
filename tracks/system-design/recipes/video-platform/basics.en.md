---
title: "Video platform: basics"
lang: en
track: system-design
kind: recipe
doc: basics
slug: video-platform
part: 3
tags: [video,transcoding,adaptive-streaming,cdn,queue,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-01
---

# Video platform: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [messaging](../../modules/08-messaging-and-events/basics.en.md), [file storage](../file-storage/basics.en.md) · **Time:** ~2 h

## 1. Requirements

**Functional:** upload a video; prepare several qualities; watch on any device; count views.

**Non-functional:** playback starts fast and does not stall; processing may take minutes; uploads are not lost.

**Out of scope:** live streaming and recommendations.

## 2. Estimates

Assumptions: 5 million concurrent viewers at an average 3 Mbit/s → 5M × 3 Mbit/s = **15 Tbit/s** of egress. One site cannot serve that: a CDN does the delivery.

## 3. API

| Request | Purpose |
|---|---|
| `POST /videos` | get a link to upload straight to storage |
| `POST /videos/{id}/complete` | start processing |
| `GET /videos/{id}` | status and playlist address |

## 4. Data

Metadata in a database; sources and finished segments in object storage.

## 5. The processing pipeline

A video is cut into segments that are transcoded independently and in parallel:

```csharp
public sealed class TranscodingPlan
{
    private readonly Lock _gate = new();
    private readonly HashSet<Job> _pending;
    private readonly HashSet<string> _qualities;
    private readonly int _segments;

    public TranscodingPlan(string videoId, int segments, params string[] qualities)
    {
        _segments = segments;
        _qualities = [.. qualities];
        _pending = (from s in Enumerable.Range(0, segments)
                    from q in qualities
                    select new Job(videoId, s, q)).ToHashSet();
    }

    public int Remaining
    {
        get { lock (_gate) return _pending.Count; }
    }

    // A queue may deliver a job twice: completing it again changes nothing.
    public bool Complete(Job job)
    {
        lock (_gate) return _pending.Remove(job);
    }

    // A quality can be published as soon as all of its segments are ready.
    public IReadOnlyList<string> Playable()
    {
        lock (_gate)
            return _qualities.Where(q => !_pending.Any(j => j.Quality == q)).Order().ToList();
    }

    public int Segments => _segments;
}
```

[Ex01_Pipeline.cs](code/Examples/Ex01_Pipeline.cs)

- A job is small: a failure repeats only that job.
- Redelivery from the queue is harmless.
- A low quality can be published before a high one.

## Beginner mistakes

- ❌ Transcoding inside the upload request.
- ❌ One job for a whole film.
- ❌ Serving files from application servers.

## Related materials

- [File storage](../file-storage/overview.en.md)

## Sources

- [Pipes and Filters pattern](https://learn.microsoft.com/azure/architecture/patterns/pipes-and-filters)
