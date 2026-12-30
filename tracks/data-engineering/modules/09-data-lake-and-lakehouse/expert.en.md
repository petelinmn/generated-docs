---
title: "Data lake and lakehouse: expert"
lang: en
track: data-engineering
kind: module
doc: expert
slug: 09-data-lake-and-lakehouse
part: 3
tags: [data-engineering, data-lake, lakehouse, delta-lake, iceberg, compaction]
versions: "Python 3.13; deltalake 1.7"
status: draft
updated: 2026-12-30
---

# Data lake and lakehouse: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## The protocol

A version is a log file with `add`, `remove`, `metaData`, `protocol` actions. Periodic checkpoints avoid reading the whole history.

## Concurrent writes

Optimistic control: a writer reads a version, writes files, tries to create the next log entry; on conflict it checks compatibility and retries. An atomic "create if absent" operation is needed.

## Iceberg

A tree of metadata: metadata file → manifest list → manifests; a catalog atomically switches the pointer. Hidden partitioning.

> ⚠️ Check: the protocols are described from the specifications.

## Gotchas

- Different engines support different protocol versions.
- Time zones affect date partitions.
- Time travel by timestamp depends on log file marks.
- Files removed by `vacuum` cannot be restored.
- Statistics are not collected for all columns.

## Trade-offs

Openness of the format against the convenience of a managed warehouse.

## Code review

Bad:

```python
files = glob.glob(f"{path}/*.parquet")
df = pd.concat(map(pd.read_parquet, files))
```

Comments: removed and obsolete files are read too — duplicates.

Better: read through `DeltaTable(path)`.

## Code review checklist

- Do they read through the format?
- Are compaction and cleanup set up?
- What about a deletion request?
- Can writers conflict?

## Interview questions

**1. What is a lakehouse?**

<details><summary>Answer</summary>

A lake with table properties.

</details>

**2. How is atomicity ensured?**

<details><summary>Answer</summary>

By one log entry.

</details>

**3. How does an update work?**

<details><summary>Answer</summary>

Rewriting files or marks.

</details>

**4. What is time travel?**

<details><summary>Answer</summary>

Reading an old version.

</details>

**5. Why compaction?**

<details><summary>Answer</summary>

Small files slow things.

</details>

**6. What does vacuum do?**

<details><summary>Answer</summary>

Deletes unneeded files.

</details>

**7. How are conflicts resolved?**

<details><summary>Answer</summary>

Optimistically with a retry.

</details>

**8. Copy-on-write versus merge-on-read?**

<details><summary>Answer</summary>

Expensive write versus expensive read.

</details>

**9. Why a catalog?**

<details><summary>Answer</summary>

Names, permissions, pointers.

</details>

**10. Is a user deleted after DELETE?**

<details><summary>Answer</summary>

Physically — after vacuum.

</details>

**11. Schema evolution?**

<details><summary>Answer</summary>

Explicitly allowing a schema change.

</details>

## Cheat sheet

- Write through the format, compact, clean.

## Related materials

- [Distributed systems](../../../distributed-systems/overview.en.md)

## Sources

- [Delta transaction log protocol](https://github.com/delta-io/delta/blob/master/PROTOCOL.md)
- [Iceberg table spec](https://iceberg.apache.org/spec/)
