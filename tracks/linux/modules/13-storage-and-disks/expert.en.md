---
title: "Storage and disks: expert"
lang: en
track: linux
kind: module
doc: expert
slug: 13-storage-and-disks
part: 2
tags: [linux,filesystem,mount,fstab,lvm,inode,ext4,disk-usage]
versions: "Ubuntu 26.04 LTS, e2fsprogs 1.47.2, util-linux 2.41.3, LVM 2.03.31"
status: draft
updated: 2026-12-03
---

# Storage and disks: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). Versions: e2fsprogs 1.47.2, util-linux 2.41.3, LVM 2.03.31.

## Reference

### Commands

| Command | Purpose |
|---|---|
| `lsblk [-f]`, `blkid` | devices, partitions, filesystems, UUIDs |
| `df -h`, `df -i`, `du -sh`, `du -ah \| sort -h` | space per FS, inodes, per directory |
| `fdisk`, `sfdisk`, `parted` | partition tables |
| `mkfs.ext4`, `mkfs.xfs`, `mkswap` | create an FS / swap |
| `mount [-o options] dev dir`, `umount`, `findmnt` | mounting |
| `e2fsck`, `xfs_repair`, `tune2fs`, `resize2fs`, `xfs_growfs` | checking and changing an FS |
| `losetup -f --show file`, `losetup -d` | loop devices |
| `fuser -m`, `lsof +L1` | who holds an FS, deleted open files |
| `pvcreate/vgcreate/lvcreate`, `pvs/vgs/lvs`, `lvextend -r`, `lvcreate -s` | LVM, snapshots |

### `fstab` fields

| # | Field | Example |
|---|---|---|
| 1 | device | `UUID=…`, `LABEL=…`, `/dev/mapper/vg-lv` |
| 2 | mount point | `/mnt/data`, `none` for swap |
| 3 | type | `ext4`, `xfs`, `tmpfs`, `swap`, `nfs` |
| 4 | options | `defaults`, `nofail`, `noatime`, `ro`, `noexec`, `x-systemd.automount` |
| 5 | dump | `0` |
| 6 | fsck order | `0`, `1` (root), `2` |

### Common mount options

| Option | Meaning |
|---|---|
| `ro` / `rw` | read-only / read-write |
| `noexec`, `nosuid`, `nodev` | forbid execution, setuid, devices — for `/tmp`, removable disks |
| `noatime`, `relatime` | do not update / update access time less often |
| `nofail` | do not stop the boot |
| `remount` | change options on the fly |
| `bind` | show a directory in one more place |

### Filesystems

| FS | Traits |
|---|---|
| ext4 | general-purpose, journaled, shrinks offline |
| XFS | large files and parallelism, default on RHEL, only grows |
| Btrfs | copy-on-write, snapshots, subvolumes, checksums |
| tmpfs | in memory |
| overlay | layers — the root of Docker containers |

## Internals

- **VFS** is a common kernel layer: the `open`/`read`/`write` system calls are the same for any FS.
- **An inode** holds metadata and block addresses (in ext4 — as extents); a file name is a directory entry pointing to an inode. Hard links are several names for one inode.
- **A block** is usually 4 KB — the minimal allocation unit, so `du` shows 4.0K for a 2-byte file.
- **The ext4 journal** writes metadata changes to the journal first, so the check after a crash is fast.
- **A file is deleted** when its last name is gone **and** its last descriptor is closed.
- **LVM** runs on top of the kernel's **device-mapper**: an LV is a `/dev/mapper/vg-lv` device that maps extents onto PVs.
- **Mounting** attaches an FS root to a directory; different namespaces have their own mount trees (the basis of containers).

## Gotchas

### Out of inodes

```console
$ mkfs.ext4 -q -F -N 64 $L; mount $L /mnt/data; df -i /mnt/data | tail -1 | awk '{print $2, $3, $4}'
64 12 52
$ (cd /mnt/data && for i in $(seq 1 100); do touch f$i 2>/dev/null || { echo "failed at file $i"; break; }; done)
failed at file 53
$ df -h /mnt/data | tail -1 | awk '{print $5}'
1%
```

There is space (1%), but files are not created: inodes ran out. Typical for millions of small files (caches, sessions).

### A deleted but open file

```console
$ dd if=/dev/zero of=/mnt/data/log bs=1M count=40 status=none; df -h /mnt/data | tail -1 | awk '{print $3}'
41M
$ sleep 300 < /mnt/data/log & sleep 0.3; rm /mnt/data/log; ls /mnt/data
lost+found
$ df -h /mnt/data | tail -1 | awk '{print $3}'
41M
$ ls -l /proc/$!/fd/0 | sed 's/.*-> //'
/mnt/data/log (deleted)
$ kill $!; sleep 0.3; df -h /mnt/data | tail -1 | awk '{print $3}'
152K
```

The file is not in the directory, but the space is used while a process holds a descriptor. This happens with logs after `rm` instead of rotation.

### A sparse file

```console
$ truncate -s 200M disk.img; ls -lh disk.img | awk '{print $5}'; du -h disk.img
200M
0	disk.img
```

Size 200M, used 0: blocks are allocated on write. Copying without `--sparse` can "inflate" such a file.

### Files under a mount point

If `/mnt/data` had files before `mount`, they are hidden by the mounted FS but take space on the parent one — `du` does not see them. To find them: `mount --bind / /tmp/root` and run `du` there.

### LVM in a container

Without udev `lvcreate` fails with `/dev/learnvg/data: not found: device not cleared`. The lab workaround is `-Zn` (do not zero the start of the volume) and `vgmknodes`; a real system does not need it.

## Trade-offs and alternatives

- **Partitions or LVM:** LVM is more flexible (growth, snapshots, moving between disks) but adds a layer.
- **ext4 or XFS or Btrfs:** ext4 is the default and simple, XFS — large volumes, Btrfs — snapshots and CoW.
- **A local disk or network storage (NFS, iSCSI, cloud volumes):** the network gives portability, a local disk — speed.
- **Your own LVM or cloud disks:** in the cloud a volume is easier to grow with the provider's tools, then `growpart` and `resize2fs`.

## Interview questions

<details><summary>1. How does `df` differ from `du`?</summary>

`df` asks the filesystem how much is used and free; `du` sums file sizes in a directory.

→ [Basics](basics.en.md#free-space-df-and-du)

</details>

<details><summary>2. Why can `df` and `du` disagree?</summary>

Deleted but open files, files under a mount point, sparse files, the root reserve, metadata.

→ [Expert](expert.en.md#gotchas)

</details>

<details><summary>3. The disk is 'full' but `df -h` shows 1%. What to check?</summary>

`df -i` — inodes may have run out.

→ [Expert](expert.en.md#gotchas)

</details>

<details><summary>4. A big log was deleted but space was not freed. Why and what to do?</summary>

A process keeps the file open; find it with `lsof +L1` or `/proc/*/fd`, restart the process or truncate the file with `: > /proc/PID/fd/N`.

→ [Expert](expert.en.md#gotchas)

</details>

<details><summary>5. What is an inode?</summary>

A structure with file metadata (permissions, owner, size, block addresses); the name is stored in the directory and points to the inode.

→ [Expert](expert.en.md#internals)

</details>

<details><summary>6. Why `UUID` in `fstab`?</summary>

`/dev/sdX` names depend on the order disks are detected; a UUID is stable.

→ [Advanced](advanced.en.md#fstab)

</details>

<details><summary>7. What does `nofail` do?</summary>

If the device is missing, the boot continues instead of dropping to emergency mode.

→ [Advanced](advanced.en.md#fstab)

</details>

<details><summary>8. How to check `fstab` before a reboot?</summary>

`findmnt --verify` and `mount -a`.

→ [Advanced](advanced.en.md#fstab)

</details>

<details><summary>9. Why does `umount` say `target is busy`?</summary>

A process uses the filesystem: an open file or the current directory. Find it with `fuser -m` or `lsof`.

→ [Basics](basics.en.md#mounting)

</details>

<details><summary>10. What are PV, VG and LV?</summary>

A physical volume, a volume group (a pool), a logical volume from the pool.

→ [Advanced](advanced.en.md#lvm)

</details>

<details><summary>11. How to grow an LV together with the filesystem?</summary>

`lvextend -r -L +N` (or `lvresize -r`); without `-r` a separate `resize2fs`/`xfs_growfs` is needed.

→ [Advanced](advanced.en.md#lvm)

</details>

<details><summary>12. Can XFS be shrunk?</summary>

No, XFS only grows; ext4 can be shrunk while unmounted.

→ [Expert](expert.en.md#reference)

</details>

<details><summary>13. Why the 5% reserve in ext4?</summary>

So that root and system services can work when the disk is full; changed with `tune2fs -m`.

→ [Advanced](advanced.en.md#checking-and-tuning-ext4)

</details>

<details><summary>14. What is a sparse file?</summary>

A file with 'holes' that have no blocks allocated: the size is large, the used space is not.

→ [Expert](expert.en.md#gotchas)

</details>

<details><summary>15. What is tmpfs and where is it used?</summary>

A filesystem in memory; `/run`, often `/tmp`, `/dev/shm`.

→ [Advanced](advanced.en.md#tmpfs)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)
- Processes and descriptors: [06 · Processes](../06-processes/overview.en.md)
- Counterparts: [Docker: volumes and data](../../../docker/modules/04-volumes-and-data/overview.en.md), [Kubernetes: storage](../../../kubernetes/modules/08-storage/overview.en.md)

## Sources

- [ext4 — kernel documentation](https://docs.kernel.org/filesystems/ext4/index.html)
- [mke2fs(8)](https://man7.org/linux/man-pages/man8/mke2fs.8.html)
- [mount(8)](https://man7.org/linux/man-pages/man8/mount.8.html)
- [fstab(5)](https://man7.org/linux/man-pages/man5/fstab.5.html)
- [lvm(8)](https://man7.org/linux/man-pages/man8/lvm.8.html)
- [xfs_growfs(8)](https://man7.org/linux/man-pages/man8/xfs_growfs.8.html)
