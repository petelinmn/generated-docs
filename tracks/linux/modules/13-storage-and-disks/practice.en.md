---
title: "Practicum: disks and file systems"
lang: en
track: linux
kind: module
doc: practice
slug: 13-storage-and-disks
part: 2
tags: [linux,filesystem,mount,fstab,lvm,inode,ext4,disk-usage]
versions: "Ubuntu 26.04 LTS, e2fsprogs 1.47.2, util-linux 2.41.3, LVM 2.03.31"
status: draft
updated: 2026-12-28
---

# Practicum: disks and file systems

🌐 [Русский](practice.ru.md) · **English**

Used space, partitioning and a file system inside an image file without access to real disks, and mounting in a separate privileged container. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

Everything runs in a disposable container without extra privileges: your system is not changed, and `exit` removes the container with everything in it. The first command is typed on your machine (Docker is required), the rest inside the container, as `root`.

```bash
docker run --rm -it --hostname learn ubuntu:26.04 bash
```

```bash
export DEBIAN_FRONTEND=noninteractive
apt-get update -qq > /dev/null && apt-get install -y -qq fdisk e2fsprogs > /dev/null 2>&1    # tools used below
mkdir -p /lab && cd /lab
grep PRETTY_NAME /etc/os-release
```

```text
PRETTY_NAME="Ubuntu 26.04.1 LTS"
```

## Part 1. How much is used

```bash
df -h / | sed "s/  */ /g"
mkdir -p data; dd if=/dev/zero of=data/big bs=1M count=30 status=none; echo x > data/small
du -sh data
du -ah data | sort -h
```

```text
Filesystem Size Used Avail Use% Mounted on
overlay 1007G 67G 890G 7% /
31M	data
4.0K	data/small
30M	data/big
31M	data
```

## Part 2. Partitions in an image file

Partitioning an image file does not touch the disks of the computer.

```bash
truncate -s 200M disk.img
ls -lh disk.img; du -h disk.img                 # a sparse file takes no space yet
printf 'label: gpt\n,100M,L\n,,L\n' | sfdisk -q disk.img
sfdisk -l disk.img | grep -E "^(Disklabel|disk.img)"
```

```text
-rw-r--r-- 1 root root 200M Dec 28 16:50 disk.img
0	disk.img
Disklabel type: gpt
disk.img1    2048 206847  204800  100M Linux filesystem
disk.img2  206848 407551  200704   98M Linux filesystem
```

## Part 3. A file system in a file

```bash
truncate -s 100M fs.img
mkfs.ext4 -q -L learndata fs.img
blkid fs.img
dumpe2fs -h fs.img 2>/dev/null | grep -E '^(Filesystem volume name|Inode count|Block count|Block size|Reserved block count)'
du -h fs.img
e2fsck -fn fs.img | tail -1
```

```text
fs.img: LABEL="learndata" UUID="05d91d06-6612-40ab-b31d-89041cfa2dbd" BLOCK_SIZE="4096" TYPE="ext4"
Filesystem volume name:   learndata
Inode count:              25600
Block count:              25600
Reserved block count:     1280
Block size:               4096
4.3M	fs.img
e2fsck 1.47.2 (1-Jan-2025)
learndata: 12/25600 files (8.3% non-contiguous), 2678/25600 blocks
```

## Part 4. Mounting (a privileged container)

⚠️ Check: mounting and loop devices need `--privileged`, this step was not rerun while the practicum was written; the output comes from the runs of the [basics](basics.en.md) examples. `--privileged` gives access to the devices of the Docker virtual machine: run it on a practice machine only.

```bash
docker run --rm -it --privileged -w /lab ubuntu:26.04 bash      # typed on your machine, in a second terminal
truncate -s 100M fs.img; L=$(losetup -f --show fs.img)         # DANGEROUS: check that $L is the new loop device
mkfs.ext4 -q -L learndata $L
mkdir -p /mnt/data; mount $L /mnt/data
findmnt -n -o SOURCE,TARGET,FSTYPE /mnt/data
cd /mnt/data && umount /mnt/data; cd /lab                      # busy: a process is inside
umount /mnt/data; losetup -d $L; exit
```

```text
/dev/loopN /mnt/data ext4
umount: /mnt/data: target is busy.
```

## Cleaning up

```bash
exit      # the container was started with --rm, so it is deleted
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
