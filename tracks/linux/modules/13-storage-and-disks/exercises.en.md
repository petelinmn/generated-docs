---
title: "Exercises: Storage and disks"
lang: en
track: linux
kind: module
doc: exercises
slug: 13-storage-and-disks
part: 2
tags: [linux,filesystem,mount,fstab,lvm,inode,ext4,disk-usage]
versions: "Ubuntu 26.04 LTS, e2fsprogs 1.47.2, util-linux 2.41.3, LVM 2.03.31"
status: draft
updated: 2026-12-03
---

# Exercises: Storage and disks

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Use names with the `learn-` prefix and free ports; do not touch other containers.

## 1. 🟢 What took the space

**Task:** create a directory with a big and a small file and list its contents sorted by size.

**Expected result:** `4.0K data/small`, `30M data/big`, `31M data`.

<details><summary>Hint</summary>

`du -ah`, `sort -h`.

</details>

<details><summary>Solution</summary>

```bash
mkdir -p data
dd if=/dev/zero of=data/big bs=1M count=30 status=none
echo x > data/small
du -ah data | sort -h
```

</details>

## 2. 🟡 A permanent mount

**Task:** create ext4 in an image file, add it to `fstab` by UUID with `nofail`, check `fstab` and mount it with `mount -a`.

**Expected result:** `Success, no errors or warnings detected` and `/mnt/data ext4`.

<details><summary>Hint</summary>

`blkid -s UUID -o value`, `findmnt --verify`.

</details>

<details><summary>Solution</summary>

```bash
truncate -s 100M fs.img
L=$(losetup -f --show fs.img)
mkfs.ext4 -q $L
mkdir -p /mnt/data
echo "UUID=$(blkid -s UUID -o value $L) /mnt/data ext4 defaults,nofail 0 2" >> /etc/fstab
findmnt --verify --tab-file /etc/fstab 2>&1 | tail -1
mount -a
findmnt -n -o TARGET,FSTYPE /mnt/data
umount /mnt/data; sed -i '\#/mnt/data#d' /etc/fstab; losetup -d $L
```

</details>

## 3. 🟡 Out of inodes

**Task:** create an FS with only 64 inodes and find at which file space runs out, although `df -h` shows an almost empty disk.

**Expected result:** `failed at file 53` at `1%`.

<details><summary>Hint</summary>

`mkfs.ext4 -N`, `df -i`.

</details>

<details><summary>Solution</summary>

```bash
truncate -s 100M fs.img
L=$(losetup -f --show fs.img)
mkfs.ext4 -q -F -N 64 $L
mkdir -p /mnt/data; mount $L /mnt/data
df -i /mnt/data | tail -1 | awk '{print $2, $3, $4}'
(cd /mnt/data && for i in $(seq 1 100); do touch f$i 2>/dev/null || { echo "failed at file $i"; break; }; done)
df -h /mnt/data | tail -1 | awk '{print $5}'
umount /mnt/data; losetup -d $L
```

</details>

## 4. 🔴 A growing volume

**Task:** build a VG from two 120 MB files, create a 100 MB LV with ext4, write a file, grow the volume by 80 MB on the fly and make sure the data is intact.

**Expected result:** `164M`, `keep`, `VFree 52.00m`.

<details><summary>Hint</summary>

`pvcreate`, `vgcreate`, `lvcreate`, `lvextend -r`; in a container — `-Zn` and `vgmknodes`.

</details>

<details><summary>Solution</summary>

```bash
truncate -s 120M pv1.img pv2.img
P1=$(losetup -f --show pv1.img); P2=$(losetup -f --show pv2.img)
pvcreate -q $P1 $P2; vgcreate -q learnvg $P1 $P2
lvcreate -q -Zn -n data -L 100M learnvg 2>&1 | grep -v WARNING; vgmknodes learnvg
mkfs.ext4 -q /dev/learnvg/data
mkdir -p /mnt/data; mount /dev/learnvg/data /mnt/data
echo keep > /mnt/data/f.txt
lvextend -q -r -L +80M /dev/learnvg/data >/dev/null 2>&1
df -h /mnt/data | tail -1 | awk '{print $2}'; cat /mnt/data/f.txt
vgs --units m -o vg_name,vg_size,vg_free learnvg
umount /mnt/data; vgchange -q -an learnvg; vgremove -q -f learnvg; pvremove -q $P1 $P2; losetup -d $P1 $P2
```

</details>
