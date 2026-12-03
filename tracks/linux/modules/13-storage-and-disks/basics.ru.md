---
title: "Диски и файловые системы: базовая теория"
lang: ru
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

# Диски и файловые системы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [файловую систему](../02-filesystem/basics.ru.md). Вывод получен в одноразовом контейнере Ubuntu 26.04 (e2fsprogs 1.47.2, util-linux 2.41.3, LVM 2.03.31). «Диски» — обычные файлы, подключённые как loop-устройства:

```bash
docker run --rm -it --privileged --name learn-disk -w /lab ubuntu:26.04 bash
apt-get update && apt-get install -y fdisk e2fsprogs lvm2
```

> ⚠️ `--privileged` даёт контейнеру доступ ко всем устройствам ядра (у Docker Desktop — ядра его виртуальной машины). Работайте только с файлами-образами, никогда с реальными дисками (`/dev/sda`, `/dev/nvme0n1`), и отключайте loop-устройства (`losetup -d`) перед выходом. Номер loop-устройства в выводе заменён на `loopN`.

## Свободное место: df и du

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

- `df -h` — размер, занято и свободно на каждой файловой системе (в контейнере корень — `overlay`).
- `du -sh` — итог по каталогу, `du -ah | sort -h` — что именно занимает место. Даже файл из 2 байт занимает блок 4 КБ.

## Разделы

Разделы описывает таблица разделов (сейчас обычно GPT). `sfdisk` принимает разметку из сценария, `fdisk` — интерактивный:

```console
$ truncate -s 200M disk.img
$ printf "label: gpt\n,100M,L\n,,L\n" | sfdisk -q disk.img
$ sfdisk -l disk.img | grep -E "^(Disklabel|disk.img)"
Disklabel type: gpt
disk.img1    2048 206847  204800  100M Linux filesystem
disk.img2  206848 407551  200704   98M Linux filesystem
```

На реальной системе разделы видны в `lsblk` как `sda1`, `nvme0n1p1` и т. п.

## Файловая система на loop-устройстве

**Loop-устройство** превращает файл в блочное устройство — удобно для учёбы:

```console
$ truncate -s 100M fs.img; L=$(losetup -f --show fs.img)
$ mkfs.ext4 -q -L learndata $L
$ blkid $L
/dev/loopN: LABEL="learndata" UUID="..." BLOCK_SIZE="4096" TYPE="ext4"
```

`mkfs.ext4` создаёт файловую систему (всё, что было на устройстве, теряется). `blkid` показывает метку, тип и `UUID` — по нему устройство находят в `fstab`.

## Монтирование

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

- Из 100 МБ доступно 90M: часть места занимают метаданные (таблицы inode, журнал), а `Avail` меньше ещё и из-за резерва для root (см. [продвинутую теорию](advanced.ru.md#проверка-и-параметры-ext4)).
- `umount` не отключит файловую систему, пока она используется — хотя бы текущим каталогом оболочки.
- После `umount` каталог пуст: файлы остались на устройстве, а не в `/mnt/data`.

## Только чтение

```console
$ mount -o ro $L /mnt/data; touch /mnt/data/x
touch: cannot touch '/mnt/data/x': Read-only file system
$ mount -o remount,rw /mnt/data; touch /mnt/data/x && echo writable
writable
```

`-o remount,…` меняет параметры без отмонтирования.

## Уборка

```bash
umount /mnt/data; losetup -d $L
```

## Типичные ошибки новичков

- ❌ `mkfs` не на то устройство → ✅ сначала `lsblk`/`blkid`, проверить имя дважды.
- ❌ Искать большие файлы через `df` → ✅ `df` — по файловым системам, `du` — по файлам.
- ❌ `umount` из каталога внутри точки монтирования → ✅ выйти из неё.
- ❌ Положить файлы в каталог, а потом смонтировать поверх → ✅ они не пропали, а скрыты до `umount`.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [02 · Файловая система](../02-filesystem/basics.ru.md)

## Источники

- [mount(8) — util-linux](https://man7.org/linux/man-pages/man8/mount.8.html)
- [df(1)](https://man7.org/linux/man-pages/man1/df.1.html), [du(1)](https://man7.org/linux/man-pages/man1/du.1.html)
- [sfdisk(8)](https://man7.org/linux/man-pages/man8/sfdisk.8.html)
- [losetup(8)](https://man7.org/linux/man-pages/man8/losetup.8.html)
- [mkfs.ext4 / mke2fs(8)](https://man7.org/linux/man-pages/man8/mke2fs.8.html)
