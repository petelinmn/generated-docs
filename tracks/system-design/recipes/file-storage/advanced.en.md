---
title: "File storage: advanced"
lang: en
track: system-design
kind: recipe
doc: advanced
slug: file-storage
part: 3
tags: [file-storage,chunking,deduplication,object-storage,sync,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-25
---

# File storage: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Diagram

```mermaid
flowchart LR
  C["client"] --> API["metadata API"]
  API --> DB[("metadata")]
  C -- "signed URL" --> O[("object storage")]
  API --> Q["change events"]
  Q --> N["notify other devices"]
```

## Versions and conflicts

The client names the version it started from. If the server already has another, it is a conflict: keep both copies instead of overwriting silently.

```csharp
public sealed class Metadata(ChunkStore store)
{
    private readonly Lock _gate = new();
    private readonly Dictionary<string, List<FileVersion>> _files = [];

    public enum Outcome { Committed, Conflict, MissingChunks }

    public Outcome Commit(string path, int baseVersion, IReadOnlyList<string> chunks)
    {
        if (store.Missing(chunks).Count > 0) return Outcome.MissingChunks;   // upload first, then commit
        lock (_gate)
        {
            if (!_files.TryGetValue(path, out var versions)) _files[path] = versions = [];
            if (versions.Count != baseVersion) return Outcome.Conflict;      // someone else was first
            versions.Add(new FileVersion(versions.Count + 1, chunks.ToList()));
            return Outcome.Committed;
        }
    }

    public FileVersion? Latest(string path) => _files.GetValueOrDefault(path)?.LastOrDefault();

    // Keep only the newest versions of a file.
    public void Prune(string path, int keep)
    {
        lock (_gate)
        {
            var versions = _files[path];
            for (var i = 0; i < versions.Count - keep; i++)
                versions[i] = versions[i] with { Chunks = [] };
        }
    }

    // Garbage collection: delete chunks that no version refers to.
    // A real system also skips recently uploaded chunks, whose commit may be on its way.
    public int CollectGarbage()
    {
        lock (_gate)
        {
            var used = _files.Values.SelectMany(v => v).SelectMany(v => v.Chunks).ToHashSet();
            var unused = store.Hashes.Where(h => !used.Contains(h)).ToList();
            foreach (var hash in unused) store.Remove(hash);
            return unused.Count;
        }
    }
}
```

[Ex02_Versions.cs](code/Examples/Ex02_Versions.cs)

Order matters: **upload the chunks first, then commit the version**. A version then never refers to something absent.

## Sync

The client keeps a change log cursor and asks for everything after it; a notification merely wakes it.

## Garbage collection

Unreferenced chunks are deleted in the background. The danger: a chunk is uploaded but its version not yet committed, so recent chunks are left alone.

## The sync client algorithm

For every file the client remembers the last synchronised version and its hashes. Comparing with it shows who changed:

| Locally | On the server | Action |
|---|---|---|
| unchanged | changed | download |
| changed | unchanged | upload with `baseVersion` |
| changed | changed differently | conflict: keep both copies |
| changed the same way | changed the same way | only update the remembered version |
| deleted | unchanged | delete on the server |
| deleted | changed | keep the file: a change outweighs a deletion |

Without the remembered version "the file was deleted here" cannot be told from "the file appeared there".

A deletion on the server is a tombstone record in the change log, not a row disappearing: otherwise a device that was offline never learns of the deletion and uploads the file back.

Renaming and moving must change only metadata: a file has a permanent identifier, and the path is its property.

## Sharing and quotas

- Permissions are checked when every download link is issued, not only when the file list is shown.
- `GET /chunks/{hash}` without a permission check gives the content to anyone who knows the hash: a chunk is requested in the context of a file the caller may access.
- A quota counts the logical size of the user's files: deduplication saves space for the service but must not change the numbers when a stranger deletes their copy.

## Common mistakes

- ❌ "Last writer wins" without telling anyone.
- ❌ Deleting chunks as soon as a file is deleted: they may be shared.

## Sources

- [Claim Check pattern](https://learn.microsoft.com/azure/architecture/patterns/claim-check)
