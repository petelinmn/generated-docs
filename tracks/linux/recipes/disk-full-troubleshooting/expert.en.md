---
title: "The disk is full: expert"
lang: en
track: linux
kind: recipe
doc: expert
slug: disk-full-troubleshooting
part: 2
tags: [disk-space, inodes, troubleshooting, logrotate]
versions: "Ubuntu 26.04, coreutils, lsof, logrotate"
status: draft
updated: 2026-12-07
---

# The disk is full: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

## Why df and du disagree

| Cause | How to detect |
|---|---|
| Deleted open files | `lsof +L1` |
| Files under a mount point | `mount --bind / /mnt/root` and `du` there |
| Reserve for root (ext4) | `dumpe2fs -h`, `tune2fs -m` |
| Sparse files | `du` versus `du --apparent-size` |
| Snapshots (LVM, btrfs, ZFS) | the volume tools |
| File system metadata | `df` right after formatting |

Files hidden under a mounted directory:

```console
$ mkdir -p /mnt/data/under && head -c 8M /dev/zero > /mnt/data/under/old.bin
$ mount -t tmpfs none /mnt/data/under
$ du -sh /mnt/data/under | awk '{print $1, "visible"}'
0 visible
$ df -h /mnt/data | awk 'NR==2 {print $3, "used"}'
22M used
$ umount /mnt/data/under
$ du -sh /mnt/data/under | awk '{print $1, "after umount"}'
8.0M after umount
```

A sparse file:

```console
$ truncate -s 1G /mnt/data/sparse.img
$ ls -lh /mnt/data/sparse.img | awk '{print $5, "apparent"}'
1.0G apparent
$ du -h /mnt/data/sparse.img | awk '{print $1, "on disk"}'
0 on disk
$ rm /mnt/data/sparse.img
```

The block reserve of a fresh ext4:

```console
$ truncate -s 20M /tmp/ext.img && mkfs.ext4 -q /tmp/ext.img
$ dumpe2fs -h /tmp/ext.img 2>/dev/null | grep -E '^(Block count|Reserved block count)'
Block count:              5120
Reserved block count:     256
$ rm /tmp/ext.img
```

## Extending a volume

If the data is needed, grow the volume: in a cloud the disk, then the partition (`growpart`), the LVM volume (`lvextend -r`) and the file system (`resize2fs` for ext4, `xfs_growfs` for XFS). XFS cannot be shrunk. Take a snapshot or backup first.

> ⚠️ Check: volume extension was not performed here.

## Gotchas

- **`rm` on a running service's log** frees nothing and hides the file.
- **`du` without `-x`** wanders into `/proc` and network disks.
- **`du` without root** misses directories and underestimates.
- **A full `/` hampers the tools themselves:** nowhere to write temporary files.
- **Deleting database files by hand** (WAL, binlog) corrupts data.
- **`find … -delete` with a wrong condition** is irreversible: run with `-print` first.
- **`-delete` placed before the filters** deletes everything: order matters.

## Prevention

- Alerts at 80% and 90% for bytes **and** inodes.
- Rotation of all logs, a journal limit.
- Separate volumes for `/var`, data and logs so that one overflow does not stop the system.
- Quotas and limits for temporary files.
- A growth forecast: when space runs out at the current rate.

## Interview questions

<details><summary>1. Where to start on "No space left on device"?</summary>

`df -h` and `df -i`.

→ [basics](basics.en.md#confirm-the-problem)

</details>

<details><summary>2. Why `du -x`?</summary>

Not to cross into other file systems.

→ [basics](basics.en.md#find-the-big-items)

</details>

<details><summary>3. Why did deleting not free space?</summary>

A process holds the file open.

→ [basics](basics.en.md#a-deleted-but-open-file)

</details>

<details><summary>4. How to free space from a growing log without restarting?</summary>

Truncate it: `truncate -s 0`.

→ [basics](basics.en.md#truncate-instead-of-delete)

</details>

<details><summary>5. There is space but a file cannot be created. Why?</summary>

Inodes are exhausted.

→ [advanced](advanced.en.md#out-of-inodes)

</details>

<details><summary>6. The downside of `copytruncate`?</summary>

Lines can be lost.

→ [advanced](advanced.en.md#logrotate)

</details>

<details><summary>7. What can hide under a mount point?</summary>

Files written before the mount.

→ [expert](expert.en.md#why-df-and-du-disagree)

</details>

<details><summary>8. What is the ext4 block reserve?</summary>

A share available only to root.

→ [expert](expert.en.md#why-df-and-du-disagree)

</details>

<details><summary>9. Why is deleting WAL by hand dangerous?</summary>

The database becomes corrupt or unrecoverable.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>10. Can XFS be shrunk?</summary>

No.

→ [expert](expert.en.md#extending-a-volume)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [13 · Storage and disks](../../modules/13-storage-and-disks/overview.en.md)
- [15 · Performance and troubleshooting](../../modules/15-performance-troubleshooting/overview.en.md)
- [Log analysis](../../recipes/log-analysis/overview.en.md)

## Sources

- [df invocation](https://www.gnu.org/software/coreutils/manual/html_node/df-invocation.html)
- [du invocation](https://www.gnu.org/software/coreutils/manual/html_node/du-invocation.html)
- [lsof(8)](https://man7.org/linux/man-pages/man8/lsof.8.html)
- [logrotate(8)](https://man7.org/linux/man-pages/man8/logrotate.8.html)
- [journald.conf(5)](https://www.freedesktop.org/software/systemd/man/latest/journald.conf.html)
- [tune2fs(8)](https://man7.org/linux/man-pages/man8/tune2fs.8.html)
