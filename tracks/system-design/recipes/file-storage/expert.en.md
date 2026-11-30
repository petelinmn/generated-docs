---
title: "File storage: expert"
lang: en
track: system-design
kind: recipe
doc: expert
slug: file-storage
part: 3
tags: [file-storage,chunking,deduplication,object-storage,sync,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# File storage: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Fixed chunks and shifting

Inserting one byte at the start changes **every** fixed-size chunk, while appending changes only the last (there is a test). The remedy is content-defined chunking: a rolling hash picks the boundaries, so they move with the data.

## Durability

Copies in different zones or erasure coding: less overhead, costlier repair. Re-read chunks periodically and check the hash.

## Security

- Signed, expiring links (see the exercise).
- Cross-user deduplication reveals that a file already exists: limit it to a user or organization if that matters.
- Client-side encryption is usually incompatible with cross-user deduplication.

## Failures

| Failure | Response |
|---|---|
| upload breaks | resume with the missing chunks |
| chunks uploaded, no commit | the collector removes them after a grace period |
| two commits at once | one gets a conflict |
| disk corruption | hash check and repair from a copy |

## Interview questions

**1. Why separate metadata from content?**

<details><summary>Answer</summary>

Different volume, load and guarantees: metadata needs transactions, bytes need cheap durable storage.

</details>

**2. How do you resume an upload?**

<details><summary>Answer</summary>

Ask which hashes are missing.

</details>

**3. How do you detect a sync conflict?**

<details><summary>Answer</summary>

Compare the client's base version with the current one.

</details>

**4. What is wrong with fixed-size chunking?**

<details><summary>Answer</summary>

A shift changes every following chunk.

</details>

## Related materials

- [Replication](../../modules/06-replication-and-partitioning/overview.en.md)
- [Multi-region](../../modules/16-multi-region-and-dr/overview.en.md)

## Sources

- [HMACSHA256](https://learn.microsoft.com/dotnet/api/system.security.cryptography.hmacsha256)
