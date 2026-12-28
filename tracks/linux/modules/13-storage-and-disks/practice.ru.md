---
title: "Практикум: диски и файловые системы"
lang: ru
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

# Практикум: диски и файловые системы

🌐 **Русский** · [English](practice.en.md)

Занятое место, разметка и файловая система в файле-образе без прав на настоящие диски и монтирование в отдельном привилегированном контейнере. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Всё выполняется в одноразовом контейнере без особых привилегий: ваша система не меняется, а `exit` удаляет контейнер вместе со всем созданным. Первая команда набирается на своей машине (нужен Docker), остальные — уже внутри контейнера, под `root`.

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

## Часть 1. Сколько занято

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

## Часть 2. Разделы в файле-образе

Разметка файла-образа не затрагивает диски компьютера.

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

## Часть 3. Файловая система в файле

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

## Часть 4. Монтирование (привилегированный контейнер)

⚠️ Проверить: монтирование и loop-устройства требуют `--privileged`, при составлении практикума этот шаг не перезапускался; вывод взят из прогона примеров [базовой части](basics.ru.md). `--privileged` даёт доступ к устройствам виртуальной машины Docker: запускайте только на учебной машине.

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

## Убрать за собой

```bash
exit      # the container was started with --rm, so it is deleted
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
