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
updated: 2026-12-25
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

## A storage estimate

Assumptions: 500,000 hours of video are uploaded per day, and the set of qualities adds up to 8 Mbit/s. An hour is 8 Mbit/s × 3600 s / 8 = 3.6 GB, a day 500,000 × 3.6 GB = 1.8 PB, a year about 660 PB — still without sources and copies. Hence the ways to save:

| Technique | Saves | Price |
|---|---|---|
| low and medium qualities first, high ones as views arrive | compute and space for the unpopular | the first viewer gets no high quality |
| sources in a cold storage class | cheaper storage | reprocessing waits for retrieval |
| a newer codec for popular videos | less traffic | encoding is several times costlier, not all devices support it |
| a bitrate ladder by the complexity of the video (per-title) | less traffic at the same quality | an extra analysis pass |

The codec is not a single choice: popular videos are also encoded with a second, more efficient one, while H.264 stays as a fallback for old devices.

## Access to paid video

A signed link or CDN cookie with a short lifetime stops the address from being passed on. It protects access but not against copying: whoever may watch receives unencrypted bytes. That takes segment encryption and DRM, where a separate licence server hands out the key.

## Live streaming

It differs not in size but in time: segments appear as they go, the playlist grows and has no `#EXT-X-ENDLIST`, and transcoding must run faster than real time. The viewer's delay is made of the segment length and the number of buffered segments: 3 segments of 6 seconds are already 18 seconds. Low latency comes from partial segments (LL-HLS) or other protocols (WebRTC), at the price of complexity and load.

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

**5. Why do the bytes bypass the application server?**

<details><summary>Answer</summary>

Otherwise application servers become a pipe for terabytes. The API issues a signed link, and storage and the CDN do the upload and delivery.

</details>

**6. A transcoding job ran twice. What breaks?**

<details><summary>Answer</summary>

Nothing, if the result is written to a deterministic path (video, segment, quality) and marking it done twice is harmless.

</details>

**7. Why can video not be cut into segments by bytes?**

<details><summary>Answer</summary>

Frames between key frames describe changes relative to their neighbours. A piece without a leading key frame cannot be decoded on its own.

</details>

**8. A popular video was just published and the CDN cache is empty. What happens?**

<details><summary>Answer</summary>

Thousands of simultaneous misses go to the origin. Request collapsing at the CDN, an intermediate cache in front of the origin and warming help.

</details>

**9. A trick: does a shorter segment reduce traffic?**

<details><summary>Answer</summary>

Usually the opposite: more key frames and requests. A short segment speeds up quality switching and lowers live latency.

</details>

**10. What should be monitored?**

<details><summary>Answer</summary>

For the pipeline, the age of the oldest job and the failure rate; for the viewer, time to first frame, the share of time spent buffering and the chosen bitrate; the CDN hit ratio.

</details>

## Code review checklist

- [ ] Jobs are idempotent and result paths deterministic.
- [ ] There is an attempt limit and dead letters for files that cannot be processed.
- [ ] Numbers in playlists are formatted independently of the server culture.
- [ ] Upload size, type and duration are checked on the server.
- [ ] The transcoder is isolated and limited in resources.
- [ ] Immutable files are cached for long, mutable ones are not.

## Related materials

- [File storage](../file-storage/overview.en.md)
- [Reliability patterns](../../modules/09-reliability-patterns/overview.en.md)

## Sources

- [Queue-Based Load Leveling](https://learn.microsoft.com/azure/architecture/patterns/queue-based-load-leveling)
