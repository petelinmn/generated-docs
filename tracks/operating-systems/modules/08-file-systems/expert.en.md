---
title: "File systems: expert"
lang: en
track: operating-systems
kind: module
doc: expert
slug: 08-file-systems
part: 2
tags: [computer-science, operating-systems, file-system, inode, journaling, fsync]
versions: "Python 3.15"
status: draft
updated: 2026-12-28
---

# File systems: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Data placement.** The classic scheme uses direct and indirect block pointers; ext4 and XFS use extents — contiguous ranges.

The classic inode scheme: 12 direct pointers and one indirect, double and triple indirect pointer. With a 4096-byte block and a 4-byte pointer a block holds 1024 pointers, and the maximum file size is `(12 + 1024 + 1024² + 1024³) × 4096` bytes, about 4 TiB.

```python
def extents(blocks):
    runs = []
    for b in blocks:
        if runs and b == runs[-1][0] + runs[-1][1]:
            runs[-1][1] += 1
        else:
            runs.append([b, 1])                # (start, length) instead of every block number
    return runs

print(extents([100, 101, 102, 103, 500, 501]))
```

```text
[[100, 4], [500, 2]]
```

**Copy-on-write file systems** (Btrfs, ZFS, APFS) never overwrite blocks in place, which gives cheap snapshots.

## Reference

| An inode stores | It does not store |
|---|---|
| type and permissions | the file name |
| owner and group | the path |
| size and timestamps | |
| link count | |
| block locations | |

| | Hard link | Symbolic link |
|---|---|---|
| what it is | a name for the same inode | a file containing a path |
| across file systems | no | yes |
| to directories | usually no | yes |
| after the target is removed | data still reachable | dangling |

| File system | Where | Note |
|---|---|---|
| ext4 | Linux | journal, extents |
| XFS | Linux servers | large volumes |
| Btrfs, ZFS | Linux, BSD | COW, checksums, snapshots |
| NTFS | Windows | metadata journal, ACLs |
| APFS | Apple | COW, snapshots |

## Gotchas

### `open(..., "w")` truncates at once

```python
import tempfile, os

fd, path = tempfile.mkstemp()
os.write(fd, b"old important data")
os.close(fd)
f = open(path, "w")                      # truncates immediately
print(os.path.getsize(path))             # a crash here loses the old content
f.close()
os.remove(path)
```

```text
0
```

### A sparse file

```python
import os, tempfile

fd, path = tempfile.mkstemp()
os.lseek(fd, 1_000_000, os.SEEK_SET)
os.write(fd, b"x")
os.close(fd)
with open(path, "rb") as f:
    head = f.read(4)
print(os.path.getsize(path), head)
os.remove(path)
```

```text
1000001 b'\x00\x00\x00\x00'
```

A file's size and the space it occupies can differ greatly.

### Append mode

```python
import tempfile, os

fd, path = tempfile.mkstemp()
os.close(fd)
a = open(path, "ab", buffering=0)
b = open(path, "ab", buffering=0)
a.write(b"A")
b.write(b"B")
a.write(b"C")
a.close(); b.close()
print(open(path, "rb").read())            # append mode: every write goes to the current end
os.remove(path)
```

```text
b'ABC'
```

### Name case

Windows and macOS are case-insensitive by default, Linux is case-sensitive: code that works locally may fail to find a file on a server.

## Trade-offs and alternatives

- **Durability or speed:** `fsync` is costly; batching reduces the price.
- **Metadata or data journaling:** journaling data is safer and slower.
- **Many small files or one big one:** small files consume inodes and slow traversal.

## Interview questions

**1. Where is a file name stored?**

<details><summary>Answer</summary>

In the directory, not the inode.

</details>

**2. What happens when an open file is deleted on Linux?**

<details><summary>Answer</summary>

The name goes, data lives until the descriptor closes.

</details>

**3. Why is the disk "full" while files are small?**

<details><summary>Answer</summary>

Inodes ran out or deleted files are still open.

</details>

**4. What does `os.replace` guarantee?**

<details><summary>Answer</summary>

Atomic name replacement within a file system (on POSIX).

</details>

**5. `flush` vs `fsync`?**

<details><summary>Answer</summary>

The first hands data to the kernel, the second to the device.

</details>

**6. What is a journal?**

<details><summary>Answer</summary>

An area where intentions are logged before structures change.

</details>

**7. What is an extent?**

<details><summary>Answer</summary>

A contiguous range of blocks.

</details>

**8. What is the VFS?**

<details><summary>Answer</summary>

The kernel's common interface to different file systems.

</details>

**9. What is path traversal?**

<details><summary>Answer</summary>

Escaping the allowed directory using `..`.

</details>

**10. Why is a cross-partition move not atomic?**

<details><summary>Answer</summary>

It is a copy plus a delete.

</details>

## Cheat sheet

| Task | Technique |
|---|---|
| save safely | temp + fsync + replace |
| user-supplied path | `resolve` + `is_relative_to` |
| who holds a deleted file | `lsof` |
| inodes | `df -i` |

## Related materials

- [Volumes in Docker](../../../docker/overview.en.md)
- [Quiz](quiz.en.md) and [exercises](exercises.en.md)

## Sources

- [Linux kernel: ext4 documentation](https://docs.kernel.org/filesystems/ext4/index.html)
- [Linux kernel: Overview of the VFS](https://docs.kernel.org/filesystems/vfs.html)
- [Python: tempfile](https://docs.python.org/3/library/tempfile.html)
