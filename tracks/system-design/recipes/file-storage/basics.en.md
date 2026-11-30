---
title: "File storage: basics"
lang: en
track: system-design
kind: recipe
doc: basics
slug: file-storage
part: 3
tags: [file-storage,chunking,deduplication,object-storage,sync,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# File storage: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [design process](../../modules/01-design-process/basics.en.md), [data storage](../../modules/04-data-storage/basics.en.md) · **Time:** ~2 h

## 1. Requirements

**Functional:** upload and download files; sync across devices; keep versions; share by link.

**Non-functional:** files are not lost; a large upload resumes after a break; what already exists is not sent again.

**Out of scope:** real-time co-editing of a document.

## 2. Estimates

Assumptions: 50 million users with 10 GB each, three copies (or erasure coding with the same overhead), deduplication saves 30%. Physical volume: 50M × 10 GB × 3 × 0.7 ≈ 1 050 PB. Bytes and metadata are different problems and are stored differently.

## 3. API

| Request | Purpose |
|---|---|
| `POST /uploads/plan` `{ hashes }` | which chunks are missing |
| `PUT /chunks/{hash}` | upload a chunk |
| `POST /files/{path}/versions` `{ baseVersion, hashes }` | commit a version |
| `GET /files/{path}` | chunk list or download links |
| `GET /changes?cursor=` | what changed since the last sync |

## 4. Data

Metadata (tree, versions, rights) in a relational database. Content in object storage keyed by hash.

## 5. Content-addressed chunks

```csharp
public sealed class ChunkStore
{
    private readonly Dictionary<string, byte[]> _chunks = [];

    public int Count => _chunks.Count;

    public static string Hash(ReadOnlySpan<byte> data) => Convert.ToHexStringLower(SHA256.HashData(data));

    public static IEnumerable<byte[]> Split(byte[] file, int chunkSize) => file.Chunk(chunkSize);

    // The client sends hashes first and uploads only what the server does not have.
    public IReadOnlyList<string> Missing(IEnumerable<string> hashes) =>
        hashes.Distinct().Where(h => !_chunks.ContainsKey(h)).ToList();

    // The server computes the hash itself: a client must not name other people's content.
    public string Put(byte[] chunk)
    {
        var hash = Hash(chunk);
        _chunks.TryAdd(hash, chunk.ToArray());
        return hash;
    }

    public byte[] Assemble(IEnumerable<string> manifest) =>
        manifest.SelectMany(hash => _chunks[hash]).ToArray();

    public bool Remove(string hash) => _chunks.Remove(hash);

    public IReadOnlyCollection<string> Hashes => _chunks.Keys;
}
```

[Ex01_Chunks.cs](code/Examples/Ex01_Chunks.cs)

- A file is a list of hashes (a manifest).
- Equal chunks are stored once.
- Uploads resume: the client asks what is missing.
- The server **computes the hash itself**, or someone could replace others' content.

## Beginner mistakes

- ❌ Storing files in a relational database.
- ❌ Piping bytes through the application server when it can hand out a link straight to storage.
- ❌ Uploading a large file in one request.

## Related materials

- [Data storage](../../modules/04-data-storage/overview.en.md)

## Sources

- [Valet Key pattern](https://learn.microsoft.com/azure/architecture/patterns/valet-key)
