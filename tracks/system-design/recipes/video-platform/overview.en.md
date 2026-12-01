---
title: "Designing a video platform"
lang: en
track: system-design
kind: recipe
doc: overview
slug: video-platform
part: 3
levels: [1, 2, 3, 4, 5, 6]
tags: [video,transcoding,adaptive-streaming,cdn,queue,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-01
---

# Designing a video platform

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

How to ingest, process and deliver video: a job queue, adaptive bitrate, a CDN and counters.

## Key ideas

- Upload straight to object storage.
- Processing is asynchronous and per segment.
- A CDN delivers.
- The player chooses the quality.
- Counters are written in batches.

## Minimal example

```csharp
var plan = new TranscodingPlan("v1", segments: 3, "360p", "1080p");
plan.Complete(new("v1", 0, "360p"));
```

## When to use and when not

- ✅ Your own video service with a large audience.
- ❌ A couple of clips on a site: use a ready video service.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | requirements, estimates, pipeline |
| [2. Advanced](advanced.en.md) | diagram, bitrate, counters |
| [3. Expert](expert.en.md) | cost, failures, interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | [code/Examples](code/Examples/Ex01_Pipeline.cs) |
| 6. Tests | [code/Tests](code/Tests/VideoTests.cs): `dotnet test` in `code/` |

## Related materials

- Prerequisites: [messaging](../../modules/08-messaging-and-events/overview.en.md)
- Alongside: [file storage](../file-storage/overview.en.md), [ride hailing](../ride-hailing/overview.en.md), [autocomplete](../search-autocomplete/overview.en.md)
