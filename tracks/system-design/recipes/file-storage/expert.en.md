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
updated: 2026-12-25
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

## Content-defined chunking

A rolling hash is computed over the last bytes; a boundary is placed where its top bits are zero:

```csharp
public static class ContentDefinedChunker
{
    // A fixed table of pseudo-random numbers: every client must use the same one.
    private static readonly uint[] Gear = CreateGear();

    public static List<byte[]> Split(byte[] file, int minSize = 64, int maskBits = 8, int maxSize = 1024)
    {
        var mask = uint.MaxValue << (32 - maskBits);
        var chunks = new List<byte[]>();
        var start = 0;
        uint hash = 0;

        for (var i = 0; i < file.Length; i++)
        {
            // The shift pushes old bytes out: the hash depends on the last 32 bytes only.
            hash = (hash << 1) + Gear[file[i]];
            var length = i - start + 1;
            if ((length >= minSize && (hash & mask) == 0) || length == maxSize)
            {
                chunks.Add(file[start..(i + 1)]);
                start = i + 1;
                hash = 0;
            }
        }
        if (start < file.Length) chunks.Add(file[start..]);
        return chunks;
    }

    private static uint[] CreateGear()
    {
        var table = new uint[256];
        uint state = 2463534242;
        for (var i = 0; i < table.Length; i++)
        {
            state ^= state << 13;
            state ^= state >> 17;
            state ^= state << 5;
            table[i] = state;
        }
        return table;
    }
}
```

[Ex03_ContentDefined.cs](code/Examples/Ex03_ContentDefined.cs)

The test compares the two ways on a file of 100,000 bytes after one byte is inserted at the start: with 256-byte chunks all 391 are new, with content-defined chunking no more than three. A few bytes after the insertion the hash depends on the same data again, and the boundaries match the old ones.

| Parameter | Larger | Smaller |
|---|---|---|
| average chunk size | less metadata and fewer requests | better deduplication, less retransfer |
| minimum size | no swarm of tiny chunks | boundaries follow the content more closely |
| maximum size | fewer forced cuts | predictable memory |

The sizes in the example are tiny for the sake of the test; real chunks range from hundreds of kilobytes to megabytes. The parameters and the table of random numbers become part of the format: changing them cancels deduplication with everything uploaded before.

## Scaling the metadata

The tree and versions are sharded by owner or namespace: operations on a folder stay in one partition and one transaction. A shared folder lives in its own namespace, and users link to it. The "hash → location" index is sharded by hash, which is evenly distributed.

## Deletion against a concurrent commit

A dangerous race: the collector decided a chunk is not needed while a client has just been told "the chunk already exists" and is committing a version that refers to it. A grace period by upload age does not help if the chunk is old. A "last asked about" mark or two-phase deletion is needed: mark, wait longer than the longest upload, check references again; a marked chunk is not reported as present.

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

**5. Why can a client not just name a hash to get the file into its folder?**

<details><summary>Answer</summary>

Knowing the hash would become a right to the content. The server requires uploading the bytes or proving possession of them; with deduplication only within one user the problem does not arise.

</details>

**6. A device was offline for a year and the tombstones are gone. What then?**

<details><summary>Answer</summary>

The cursor is declared expired and the whole tree is compared; local files absent from the server are not silently uploaded.

</details>

**7. What if a change notification is lost?**

<details><summary>Answer</summary>

The client still asks periodically for changes after its cursor: the notification only speeds things up.

</details>

**8. A trick: does a new version of a large file save space?**

<details><summary>Answer</summary>

Only if chunking preserves the unchanged parts. With an insertion at the start and fixed sizes the new version takes as much as the whole file. Compressed and encrypted formats often change entirely on any edit.

</details>

**9. How do three copies differ from erasure coding?**

<details><summary>Answer</summary>

Three copies cost triple and recover by reading one copy. Coding, say 6 data and 3 parity pieces, costs 1.5 and survives the loss of any three, but recovery reads several pieces.

</details>

**10. Why is a backup still needed with three replicas?**

<details><summary>Answer</summary>

Replicas faithfully repeat a mistaken deletion and corruption by software. Versions and delayed deletion are needed.

</details>

## Code review checklist

- [ ] The server computes a chunk's hash; permissions are checked whenever a chunk or link is issued.
- [ ] A version commit compares `baseVersion` atomically.
- [ ] A version cannot refer to a missing chunk, and the collector accounts for uploads in progress.
- [ ] Deletions travel as tombstones, and a conflict overwrites nothing.
- [ ] Paths from a client are normalised and cannot leave its namespace.
- [ ] Large files are streamed, not read whole into memory.

## Related materials

- [Replication](../../modules/06-replication-and-partitioning/overview.en.md)
- [Multi-region](../../modules/16-multi-region-and-dr/overview.en.md)

## Sources

- [HMACSHA256](https://learn.microsoft.com/dotnet/api/system.security.cryptography.hmacsha256)
