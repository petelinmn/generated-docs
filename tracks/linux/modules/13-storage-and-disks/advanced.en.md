---
title: "Storage and disks: advanced"
lang: en
track: linux
kind: module
doc: advanced
slug: 13-storage-and-disks
part: 2
tags: [linux,filesystem,mount,fstab,lvm,inode,ext4,disk-usage]
versions: "Ubuntu 26.04 LTS, e2fsprogs 1.47.2, util-linux 2.41.3, LVM 2.03.31"
status: draft
updated: 2026-12-28
---

# Storage and disks: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basics](basics.en.md). Same lab; `$L` is the loop device with ext4 from the basics.

## fstab

A line of `/etc/fstab`:

```text
UUID=... /mnt/data ext4 defaults,nofail 0 2
```

Fields: the device (better `UUID=` or `LABEL=`, `/dev/sdX` names may change), the mount point, the type, options, `dump` (usually 0), the `fsck` order (`1` — root, `2` — others, `0` — do not check). `nofail` keeps the boot from stopping if the device is missing.

```console
$ findmnt --verify --tab-file /etc/fstab 2>&1 | tail -1
Success, no errors or warnings detected
$ mount -a; findmnt -n -o TARGET,FSTYPE /mnt/data
/mnt/data ext4
$ umount /mnt/data; mount /mnt/data && echo "mounted by fstab entry"
mounted by fstab entry
```

- `findmnt --verify` checks `fstab` before a reboot — an error there can leave the system unbootable.
- `mount -a` mounts everything from `fstab` that is not mounted yet; `mount /mnt/data` takes the other fields from `fstab`.
- systemd turns `fstab` lines into `.mount` units (see [11 · systemd](../11-systemd/advanced.en.md)).

## Checking and tuning ext4

```console
$ e2fsck -f -p $L
learndata: 14/25600 files (7.1% non-contiguous), 2679/25600 blocks
$ tune2fs -l $L | grep -E '^(Filesystem volume name|Block size|Reserved block count|Inode count)'
Filesystem volume name:   learndata
Inode count:              25600
Reserved block count:     1280
Block size:               4096
```

- `e2fsck` checks an **unmounted** filesystem; `-p` fixes safe errors automatically.
- 1280 of 25600 blocks is the 5% **root reserve**: ordinary users cannot take them, so `Avail` is less than `Size − Used`. Change it with `tune2fs -m 1`.
- The number of inodes is set at `mkfs` and does not grow later.

## tmpfs

```console
$ mount -t tmpfs -o size=10M tmpfs /mnt/data; df -h /mnt/data | tail -1 | awk '{print $1, $2}'
tmpfs 10M
```

`tmpfs` keeps files in memory (and swap); after `umount` or a reboot they are gone. `/run` and often `/tmp` are mounted this way.

## LVM

```mermaid
flowchart LR
  D1[disk / partition] --> P1[PV]
  D2[disk / partition] --> P2[PV]
  P1 --> VG[VG learnvg]
  P2 --> VG
  VG --> LV[LV data]
  LV --> FS[ext4 at /mnt/data]
```

```console
$ truncate -s 120M pv1.img pv2.img
$ P1=$(losetup -f --show pv1.img); P2=$(losetup -f --show pv2.img)
$ pvcreate -q $P1 $P2; vgcreate -q learnvg $P1 $P2
  Physical volume "/dev/loopN" successfully created.
  Physical volume "/dev/loopN" successfully created.
  Volume group "learnvg" successfully created
$ vgs --units m -o vg_name,pv_count,vg_size,vg_free learnvg
  VG      #PV VSize   VFree
  learnvg   2 232.00m 232.00m
$ lvcreate -q -Zn -n data -L 100M learnvg 2>&1 | grep -v WARNING; vgmknodes learnvg
  Logical volume "data" created.
$ mkfs.ext4 -q /dev/learnvg/data; mount /dev/learnvg/data /mnt/data
$ echo keep > /mnt/data/f.txt
$ lvextend -q -r -L +80M /dev/learnvg/data 2>&1 | grep -viE '^$|resize2fs [0-9]' | head -3
  File system ext4 found on learnvg/data mounted at /mnt/data.
  Size of logical volume learnvg/data changed from 100.00 MiB (25 extents) to 180.00 MiB (45 extents).
  Extending file system ext4 to 180.00 MiB (188743680 bytes) on learnvg/data...
$ df -h /mnt/data | tail -1 | awk '{print $1, $2}'; cat /mnt/data/f.txt
/dev/mapper/learnvg-data 164M
keep
$ vgs --units m -o vg_name,vg_size,vg_free learnvg
  VG      VSize   VFree
  learnvg 232.00m 52.00m
```

- **A PV** is a disk or partition for LVM, **a VG** is a pool of PVs, **an LV** is a "partition" from the pool. Space is allocated in **extents** (4 MiB here).
- `lvextend -r` extends the volume **and** the filesystem, on a mounted volume, without data loss. A 180 MiB volume does not fit into one 116 MiB PV and spans both.
- `-Zn` and `vgmknodes` are needed only in a container without udev: without them `lvcreate` fails with `not found: device not cleared`. On a normal system — `lvcreate -n data -L 100M learnvg`.

Cleanup:

```bash
umount /mnt/data; vgchange -q -an learnvg; vgremove -q -f learnvg; pvremove -q $P1 $P2; losetup -d $P1 $P2
```

## Best practices

- In `fstab` — `UUID`, for non-system disks — `nofail`; after editing — `findmnt --verify` and `mount -a`.
- Watch `df -h` **and** `df -i`.
- Application data on a separate volume (LVM or a separate disk), so that filling it up does not stop the system.
- Keep free space in the VG for growth and snapshots.
- `e2fsck` only on an unmounted filesystem.

## Common mistakes

- ❌ A typo in `fstab` without checking → ✅ `findmnt --verify`, `mount -a`.
- ❌ `lvextend` without `-r` → ✅ otherwise the filesystem keeps its old size.
- ❌ `e2fsck` on a mounted partition → ✅ unmount or check at boot.
- ❌ Assuming "Avail = Size − Used" → ✅ account for the root reserve.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)
- Mounts as units: [11 · systemd](../11-systemd/overview.en.md)

## Sources

- [fstab(5)](https://man7.org/linux/man-pages/man5/fstab.5.html)
- [findmnt(8)](https://man7.org/linux/man-pages/man8/findmnt.8.html)
- [e2fsck(8)](https://man7.org/linux/man-pages/man8/e2fsck.8.html), [tune2fs(8)](https://man7.org/linux/man-pages/man8/tune2fs.8.html)
- [tmpfs(5)](https://man7.org/linux/man-pages/man5/tmpfs.5.html)
- [lvm(8)](https://man7.org/linux/man-pages/man8/lvm.8.html), [lvextend(8)](https://man7.org/linux/man-pages/man8/lvextend.8.html)
