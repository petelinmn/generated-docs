---
title: "Storage and disks: basics"
lang: en
track: linux
kind: module
doc: basics
slug: 13-storage-and-disks
part: 2
tags: [linux,filesystem,mount,fstab,lvm,inode,ext4,disk-usage]
versions: "Ubuntu 26.04 LTS, e2fsprogs 1.47.2, util-linux 2.41.3, LVM 2.03.31"
status: draft
updated: 2026-12-03
---

# Storage and disks: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [filesystem](../02-filesystem/basics.en.md). The output was obtained in a disposable Ubuntu 26.04 container (e2fsprogs 1.47.2, util-linux 2.41.3, LVM 2.03.31). The "disks" are ordinary files attached as loop devices:

```bash
docker run --rm -it --privileged --name learn-disk -w /lab ubuntu:26.04 bash
apt-get update && apt-get install -y fdisk e2fsprogs lvm2
```

> ⚠️ `--privileged` gives the container access to all kernel devices (with Docker Desktop — of its virtual machine's kernel). Work only with image files, never with real disks (`/dev/sda`, `/dev/nvme0n1`), and detach loop devices (`losetup -d`) before leaving. The loop device number in the output is replaced with `loopN`.

## Free space: df and du

```console
$ df -h / | sed "s/  */ /g"
Filesystem Size Used Avail Use% Mounted on
overlay 1007G 41G 915G 5% /
$ mkdir -p data; dd if=/dev/zero of=data/big bs=1M count=30 status=none; echo x > data/small
$ du -sh data
31M	data
$ du -ah data | sort -h
4.0K	data/small
30M	data/big
31M	data
```

- `df -h` — size, used and free on each filesystem (in a container the root is `overlay`).
- `du -sh` — a total for a directory, `du -ah | sort -h` — what exactly takes space. Even a 2-byte file takes a 4 KB block.

## Partitions

Partitions are described by a partition table (usually GPT today). `sfdisk` takes a layout from a script, `fdisk` is interactive:

```console
$ truncate -s 200M disk.img
$ printf "label: gpt\n,100M,L\n,,L\n" | sfdisk -q disk.img
$ sfdisk -l disk.img | grep -E "^(Disklabel|disk.img)"
Disklabel type: gpt
disk.img1    2048 206847  204800  100M Linux filesystem
disk.img2  206848 407551  200704   98M Linux filesystem
```

On a real system partitions are visible in `lsblk` as `sda1`, `nvme0n1p1` and so on.

## A filesystem on a loop device

A **loop device** turns a file into a block device — handy for learning:

```console
$ truncate -s 100M fs.img; L=$(losetup -f --show fs.img)
$ mkfs.ext4 -q -L learndata $L
$ blkid $L
/dev/loopN: LABEL="learndata" UUID="..." BLOCK_SIZE="4096" TYPE="ext4"
```

`mkfs.ext4` creates a filesystem (everything that was on the device is lost). `blkid` shows the label, type and `UUID` — `fstab` finds the device by it.

## Mounting

```console
$ mkdir -p /mnt/data; mount $L /mnt/data
$ findmnt -n -o SOURCE,TARGET,FSTYPE /mnt/data
/dev/loopN /mnt/data ext4
$ df -h /mnt/data | tail -1 | awk '{print $2, $3, $4, $5, $6}'
90M 152K 83M 1% /mnt/data
$ echo hello > /mnt/data/f.txt; ls /mnt/data
f.txt
lost+found
$ cd /mnt/data && umount /mnt/data; cd /lab
umount: /mnt/data: target is busy.
$ umount /mnt/data; ls /mnt/data; echo exit=$?
exit=0
```

- Of 100 MB, 90M is available: metadata (inode tables, the journal) takes part of the space, and `Avail` is smaller still because of the root reserve (see the [advanced theory](advanced.en.md#checking-and-tuning-ext4)).
- `umount` will not detach a filesystem while it is in use — even as the shell's current directory.
- After `umount` the directory is empty: the files stayed on the device, not in `/mnt/data`.

## Read-only

```console
$ mount -o ro $L /mnt/data; touch /mnt/data/x
touch: cannot touch '/mnt/data/x': Read-only file system
$ mount -o remount,rw /mnt/data; touch /mnt/data/x && echo writable
writable
```

`-o remount,…` changes options without unmounting.

## Cleanup

```bash
umount /mnt/data; losetup -d $L
```

## Common beginner mistakes

- ❌ `mkfs` on the wrong device → ✅ `lsblk`/`blkid` first, check the name twice.
- ❌ Looking for big files with `df` → ✅ `df` is per filesystem, `du` per file.
- ❌ `umount` from a directory inside the mount point → ✅ leave it.
- ❌ Putting files into a directory and then mounting over it → ✅ they are not gone, just hidden until `umount`.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [02 · Filesystem](../02-filesystem/basics.en.md)

## Sources

- [mount(8) — util-linux](https://man7.org/linux/man-pages/man8/mount.8.html)
- [df(1)](https://man7.org/linux/man-pages/man1/df.1.html), [du(1)](https://man7.org/linux/man-pages/man1/du.1.html)
- [sfdisk(8)](https://man7.org/linux/man-pages/man8/sfdisk.8.html)
- [losetup(8)](https://man7.org/linux/man-pages/man8/losetup.8.html)
- [mkfs.ext4 / mke2fs(8)](https://man7.org/linux/man-pages/man8/mke2fs.8.html)
