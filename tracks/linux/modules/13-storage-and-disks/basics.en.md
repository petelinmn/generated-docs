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
updated: 2026-12-28
---

# Storage and disks: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [filesystem](../02-filesystem/basics.en.md). The output was obtained in a disposable Ubuntu 26.04 container (e2fsprogs 1.47.2, util-linux 2.41.3, LVM 2.03.31). The "disks" are ordinary files attached as loop devices:

```bash
docker run --rm -it --privileged --name learn-disk -w /lab ubuntu:26.04 bash
apt-get update && apt-get install -y fdisk e2fsprogs lvm2
```

> ⚠️ `--privileged` gives the container access to all kernel devices (with Docker Desktop — of its virtual machine's kernel). Work only with image files, never with real disks (`/dev/sda`, `/dev/nvme0n1`), and detach loop devices (`losetup -d`) before leaving. The loop device number in the output is replaced with `loopN`.

## What this module is about

Data lives on disks, and any service sooner or later runs into "No space left on device". The module explains the path from a block device to a directory: a partition, a file system, mounting, and teaches how to find what has taken the space. It builds on the [file system](../02-filesystem/basics.en.md): a single directory tree is assembled from several file systems attached at mount points.

By the end of the module the reader can:

- look at free space (`df`) and find what occupies it (`du`);
- create a file system on a device and mount it;
- explain why `df` and `du` show different numbers;
- unmount safely and clean up.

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

## An analogy: a warehouse, a rack and a door label

A disk is an empty room. A partition is a fenced-off section. A file system is shelving with a card index: the index records which item is on which shelf. Mounting is a label on a door in the common corridor: until the label is there, the section exists but cannot be reached from the directory tree. `df` asks the section's card index how many shelves are taken, and `du` walks the shelves and counts the items it can reach. The difference appears when an item is removed from the index but still lies on a shelf because someone holds it in their hands.

```mermaid
flowchart LR
    D["disk or image file"] --> P["partition"]
    P --> F["file system (mkfs)"]
    F -->|mount| M["a directory in the tree"]
    M --> A["df: how much is used"]
    M --> B["du: who took it"]
```

## A scenario: the logs disk is full

The directory `/var/shoplogs` is a separate small file system (20 MB on a loop device) with the shop's logs. The journal `trace.log` got out of control and took all the space. The scenario goes the whole way: creation and mounting, overflow, finding the culprit, freeing space, and then two cases where the numbers differ from expectations. It is run in the container from the module's preparation:

```bash
truncate -s 20M logs.img; L=$(losetup -f --show logs.img)
mkfs.ext4 -q -L logs $L
mkdir -p /var/shoplogs; mount $L /var/shoplogs
mkdir -p /var/shoplogs/app /var/shoplogs/audit
dd if=/dev/zero of=/var/shoplogs/app/debug.log bs=1M count=6 status=none
dd if=/dev/zero of=/var/shoplogs/audit/audit.log bs=1M count=2 status=none
echo "=== fill"
dd if=/dev/zero of=/var/shoplogs/app/trace.log bs=1M count=100 status=none 2>&1 | sed 's/^dd: //'; echo "exit=${PIPESTATUS[0]}"
df -h /var/shoplogs | tail -1 | awk '{print $2,$3,$4,$5}'
echo "x" > /var/shoplogs/new.txt; echo "write exit=$?"
echo "=== who"
du -ah /var/shoplogs | sort -h | tail -4
echo "=== delete"
rm /var/shoplogs/app/trace.log
df -h /var/shoplogs | tail -1 | awk '{print $2,$3,$4,$5}'
echo "=== deleted but open"
dd if=/dev/zero of=/var/shoplogs/app/held.log bs=1M count=4 status=none
sleep 300 < /var/shoplogs/app/held.log & P=$!
rm /var/shoplogs/app/held.log
df -h /var/shoplogs | tail -1 | awk '{print $2,$3,$4,$5}'
du -sh /var/shoplogs
ls -l /proc/$P/fd | grep held | sed 's/.* -> /fd -> /'
kill $P; wait $P 2>/dev/null
df -h /var/shoplogs | tail -1 | awk '{print $2,$3,$4,$5}'
echo "=== hidden by mount"
mkdir -p /var/shoplogs/old; umount /var/shoplogs
mkdir -p /mnt/t; echo hi > /mnt/t/under.txt; mount $L /mnt/t; ls /mnt/t; umount /mnt/t; ls /mnt/t
losetup -d $L
```

```text
=== fill
IO error: No space left on device
exit=1
15M 15M 0 100%
/s.sh: line 13: echo: write error: No space left on device
write exit=1
=== who
6.0M	/var/shoplogs/app/debug.log
6.2M	/var/shoplogs/app/trace.log
13M	/var/shoplogs/app
15M	/var/shoplogs
=== delete
15M 8.2M 5.2M 62%
=== deleted but open
15M 13M 1.2M 92%
8.1M	/var/shoplogs
fd -> /var/shoplogs/app/held.log (deleted)
15M 8.2M 5.2M 62%
=== hidden by mount
app
audit
lost+found
new.txt
old
under.txt
```

### Walkthrough

- A 20 MB file system gives only 15M: the rest is metadata and the journal. The filling `dd` ended with the error `No space left on device`, `df` shows `100%`, and even writing one line to `new.txt` fails (`write exit=1`). The error belongs to the whole file system, not to a particular file.
- `du -ah | sort -h` puts the largest directories at the end and immediately shows that `app` holds `debug.log` and the grown `trace.log`. `df` answers "how much", `du` answers "who".
- After `rm trace.log` 8.2M is used again and 5.2M is free: the deletion freed space immediately.
- In the second case the file `held.log` is deleted, but the `sleep` process keeps it open (`/proc/<pid>/fd` shows `(deleted)`). `du` sees only the remaining names and counts 8.1M, while `df` counts the really used blocks, 13M. The space is freed when the last process closes the file: after `kill` 8.2M is used again. Such a gap between `df` and `du` is a classic sign of a deleted but open file, for example a log that a service still writes. The remedy is a restart or the service reopening its log ([processes and signals](../06-processes/basics.en.md)).
- In the third case the file `under.txt` lay in the directory `/mnt/t` before mounting. While a file system is mounted on top, its root is visible and `under.txt` is hidden; after `umount` it is visible again. Files do not vanish, they are covered by the mount point.

## Persistent mounting and inodes

The `mount` command works until reboot. For a file system to be attached at every boot it is described in `/etc/fstab`: one line with the device, mount point, type, options and check order. The device is better given by the `UUID` from `blkid` than by a name like `/dev/sdb1`: names depend on the order in which disks are discovered and may change ([advanced theory](advanced.en.md#fstab)). A mistake in `fstab` can prevent booting, so the entry is first checked with `mount -a` on a running system.

Free space is measured not only in bytes. Every file takes an inode, a metadata record, and their number is set when the file system is created. Millions of tiny files exhaust inodes while gigabytes are free: a write then also fails with `No space left on device`, and `df -i` shows `100%` in the `IUse%` column. So with a mysterious "no space" while `df -h` looks fine, run `df -i`.

## When to use what

| Task | Solution | Why |
|---|---|---|
| how much space is free | `df -h` | per file system |
| what took the space | `du -ah \| sort -h` | per file and directory |
| view devices and partitions | `lsblk`, `blkid` | names, types, `UUID` |
| attach for a while | `mount` | no configuration edit |
| attach at boot | an `/etc/fstab` entry by `UUID` | the device name may change |
| a training disk without hardware | a file and `losetup` | safe |
| `df` shows more than `du` | open deleted files | `lsof` or `/proc/<pid>/fd` |

Comparison: for flexible resizing, LVM (logical volumes, [advanced theory](advanced.en.md)) is taken instead of ordinary partitions; for fault tolerance, RAID; in clouds and containers, volumes that the platform attaches itself ([Docker volumes](../../../docker/modules/04-volumes-and-data/basics.en.md), [PersistentVolume in Kubernetes](../../../kubernetes/modules/08-storage/basics.en.md)). In Windows the same role is played by drive letters and NTFS, and there are no mount points in a tree.

## Try it yourself

1. Why is only 15M available in a 20 MB file system?
2. `df` shows 92% while `du` counts 8.1M. What does it mean and how to fix it?
3. What will the reader see in a directory if a file system is mounted over a directory with files?

<details>
<summary>Answers</summary>

1. Part of the space is taken by metadata: the inode tables and the ext4 journal; another part is reserved for root ([advanced theory](advanced.en.md#checking-and-tuning-ext4)). That is why `df` shows less than the image size.
2. A deleted file is open in a process: `du` does not see it, but the blocks are taken. The process can be found in `/proc/<pid>/fd` (the link is marked `(deleted)`); the space returns after the file is closed or the process is restarted.
3. Only the contents of the mounted file system. The earlier files did not vanish and return after `umount`.

</details>

## Common beginner mistakes

- ❌ `mkfs` on the wrong device → ✅ `lsblk`/`blkid` first, check the name twice.
- ❌ Looking for big files with `df` → ✅ `df` is per filesystem, `du` per file.
- ❌ `umount` from a directory inside the mount point → ✅ leave it.
- ❌ Putting files into a directory and then mounting over it → ✅ they are not gone, just hidden until `umount`.

## Summary

- A device becomes a directory through a chain: a partition, a file system (`mkfs`), mounting (`mount`).
- `df` shows how full file systems are, `du` shows what occupies space inside a directory.
- An overflowing file system blocks writes for everyone, even small files; deleting a big file frees space immediately.
- If `df` shows more than `du`, the space is held by a deleted but open file.
- Mounting over a non-empty directory hides files rather than deleting them; before leaving, unmount and detach the loop device.

**Next:** the disk is ready and periodic jobs run on it: backups, log rotation, cleanup. [Module 14](../14-scheduling-tasks/basics.en.md) shows cron and systemd timers.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [02 · Filesystem](../02-filesystem/basics.en.md)

## Sources

- [mount(8) — util-linux](https://man7.org/linux/man-pages/man8/mount.8.html)
- [df(1)](https://man7.org/linux/man-pages/man1/df.1.html), [du(1)](https://man7.org/linux/man-pages/man1/du.1.html)
- [sfdisk(8)](https://man7.org/linux/man-pages/man8/sfdisk.8.html)
- [losetup(8)](https://man7.org/linux/man-pages/man8/losetup.8.html)
- [mkfs.ext4 / mke2fs(8)](https://man7.org/linux/man-pages/man8/mke2fs.8.html)
