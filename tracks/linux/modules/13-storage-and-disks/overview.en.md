---
title: "Storage and disks"
lang: en
track: linux
kind: module
doc: overview
slug: 13-storage-and-disks
part: 2
levels: [1, 2, 3, 4]
tags: [linux,filesystem,mount,fstab,lvm,inode,ext4,disk-usage]
versions: "Ubuntu 26.04 LTS, e2fsprogs 1.47.2, util-linux 2.41.3, LVM 2.03.31"
status: draft
updated: 2026-12-28
---

# Storage and disks

🌐 [Русский](overview.ru.md) · **English**

> How storage works in Linux: block devices, partitions, filesystems, mounting, `fstab` and LVM — and how to find out where the space went.

## In short

A disk is a **block device** (`/dev/sda`, `/dev/nvme0n1`). It is split into **partitions**, a **filesystem** is created on a partition (`mkfs`), and the filesystem is **mounted** into a directory of the single tree (`mount`). Permanent mounts are described in `/etc/fstab`. **LVM** adds a layer between disks and filesystems so that volumes can be extended.

## Key ideas

- **`df`** shows space on filesystems, **`du`** — how much files and directories take.
- **A filesystem** lives on a device; **a mount point** is the directory where it is visible.
- **`fstab`** mounts at boot; refer to a device by `UUID`; `nofail` — do not stop the boot.
- **Space runs out in two ways:** blocks and **inodes**; a deleted but open file keeps taking space.
- **LVM:** physical volumes (PV) → a group (VG) → logical volumes (LV) that grow on the fly (`lvextend -r`).

## Minimal example

```console
$ mkfs.ext4 -q -L learndata $L
$ mount $L /mnt/data
$ df -h /mnt/data | tail -1 | awk '{print $2, $3, $4, $5, $6}'
90M 152K 83M 1% /mnt/data
```

Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Task | Tool |
|---|---|
| Space is running out | `df -h`, `df -i`, `du -sh` |
| A new disk | partitions (`sfdisk`/`fdisk`), `mkfs`, `fstab` |
| A volume must grow | LVM (`lvextend -r`) |
| Temporary files in memory | `tmpfs` |
| Container data | Docker volumes and Kubernetes PVs — on top of the same mechanisms |

- ❌ Do not experiment with `mkfs` and partitions on a real disk: a mistake destroys data. Learn on image files.

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | `df`, `du`, partitions, `mkfs`, `mount` |
| [2. Advanced theory](advanced.en.md) | `fstab`, checking ext4, tmpfs, LVM |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn linux 13-storage-and-disks level 5` |
| 6. Tests | not created yet — `/learn linux 13-storage-and-disks level 6` |

## Related materials

- Before: [02 · Filesystem](../02-filesystem/overview.en.md), [04 · Files and permissions](../04-files-and-permissions/overview.en.md), [12 · SSH](../12-ssh/overview.en.md)
- Counterparts: [Docker: volumes and data](../../../docker/modules/04-volumes-and-data/overview.en.md), [Kubernetes: storage](../../../kubernetes/modules/08-storage/overview.en.md)
- [18 · Boot and kernel](../../modules/18-boot-and-kernel/overview.en.md)
- [Recipe: a backup script](../../recipes/backup-script/overview.en.md)
- [Recipe: the disk is full](../../recipes/disk-full-troubleshooting/overview.en.md)
