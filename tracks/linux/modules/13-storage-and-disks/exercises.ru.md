---
title: "Упражнения: Диски и файловые системы"
lang: ru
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

# Упражнения: Диски и файловые системы

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Используйте имена с префиксом `learn-` и свободные порты; чужие контейнеры не трогайте.

## 1. 🟢 Кто занял место

**Задача:** создайте каталог с большим и маленьким файлом и выведите его содержимое, отсортированное по размеру.

**Ожидаемый результат:** `4.0K data/small`, `30M data/big`, `31M data`.

<details><summary>Подсказка</summary>

`du -ah`, `sort -h`.

</details>

<details><summary>Решение</summary>

```bash
mkdir -p data
dd if=/dev/zero of=data/big bs=1M count=30 status=none
echo x > data/small
du -ah data | sort -h
```

</details>

## 2. 🟡 Постоянное монтирование

**Задача:** создайте ext4 в файле-образе, пропишите его в `fstab` по UUID с `nofail`, проверьте `fstab` и смонтируйте через `mount -a`.

**Ожидаемый результат:** `Success, no errors or warnings detected` и `/mnt/data ext4`.

<details><summary>Подсказка</summary>

`blkid -s UUID -o value`, `findmnt --verify`.

</details>

<details><summary>Решение</summary>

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

## 3. 🟡 Кончились inode

**Задача:** создайте ФС всего с 64 inode и найдите, на каком файле кончится место, хотя `df -h` показывает почти пустой диск.

**Ожидаемый результат:** `failed at file 53` при `1%`.

<details><summary>Подсказка</summary>

`mkfs.ext4 -N`, `df -i`.

</details>

<details><summary>Решение</summary>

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

## 4. 🔴 Растущий том

**Задача:** соберите VG из двух файлов по 120 МБ, создайте LV на 100 МБ с ext4, запишите файл, расширьте том на 80 МБ на лету и убедитесь, что данные целы.

**Ожидаемый результат:** `164M`, `keep`, `VFree 52.00m`.

<details><summary>Подсказка</summary>

`pvcreate`, `vgcreate`, `lvcreate`, `lvextend -r`; в контейнере — `-Zn` и `vgmknodes`.

</details>

<details><summary>Решение</summary>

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
