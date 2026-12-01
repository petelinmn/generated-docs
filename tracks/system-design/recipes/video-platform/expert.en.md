---
title: "Video platform: expert"
lang: en
track: system-design
kind: recipe
doc: expert
slug: video-platform
part: 3
tags: [video,transcoding,adaptive-streaming,cdn,queue,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-01
---

# Video platform: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Popular and the long tail

A few videos take most views: keep them close to viewers. Rare ones come from the main storage, and extra qualities need not be prepared for them in advance.

## Cost

Traffic and storage usually cost more than compute. CDN cache hits directly reduce load on the origin (see the exercise).

## Failures

| Failure | Response |
|---|---|
| a worker dies | the job returns to the queue |
| a job always fails | cap attempts, dead letters |
| the queue grows | add workers, prioritize short ones |
| a CDN node is down | another node or the origin |

## Interview questions

**1. Why cut into segments?**

<details><summary>Answer</summary>

Parallel processing, retrying a small part, quality switching and caching.

</details>

**2. What does the CDN do?**

<details><summary>Answer</summary>

Serves copies close to the viewer and offloads the origin.

</details>

**3. How do you count views?**

<details><summary>Answer</summary>

Aggregate in memory or a stream and write in batches.

</details>

**4. How do you resume a large upload?**

<details><summary>Answer</summary>

In parts, checking what has been received.

</details>

## Related materials

- [File storage](../file-storage/overview.en.md)
- [Reliability patterns](../../modules/09-reliability-patterns/overview.en.md)

## Sources

- [Queue-Based Load Leveling](https://learn.microsoft.com/azure/architecture/patterns/queue-based-load-leveling)
