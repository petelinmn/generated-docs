---
title: "Диски и файловые системы: продвинутая теория"
lang: ru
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

# Диски и файловые системы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [основы](basics.ru.md). Стенд тот же; `$L` — loop-устройство с ext4 из основ.

## fstab

Строка `/etc/fstab`:

```text
UUID=... /mnt/data ext4 defaults,nofail 0 2
```

Поля: устройство (лучше `UUID=` или `LABEL=`, имена `/dev/sdX` могут меняться), точка монтирования, тип, параметры, `dump` (обычно 0), порядок проверки `fsck` (`1` — корень, `2` — остальные, `0` — не проверять). `nofail` не даёт загрузке остановиться, если устройства нет.

```console
$ findmnt --verify --tab-file /etc/fstab 2>&1 | tail -1
Success, no errors or warnings detected
$ mount -a; findmnt -n -o TARGET,FSTYPE /mnt/data
/mnt/data ext4
$ umount /mnt/data; mount /mnt/data && echo "mounted by fstab entry"
mounted by fstab entry
```

- `findmnt --verify` проверяет `fstab` до перезагрузки — ошибка там может оставить систему без загрузки.
- `mount -a` монтирует всё из `fstab`, что ещё не смонтировано; `mount /mnt/data` берёт остальные поля из `fstab`.
- systemd превращает строки `fstab` в юниты `.mount` (см. [11 · systemd](../11-systemd/advanced.ru.md)).

## Проверка и параметры ext4

```console
$ e2fsck -f -p $L
learndata: 14/25600 files (7.1% non-contiguous), 2679/25600 blocks
$ tune2fs -l $L | grep -E '^(Filesystem volume name|Block size|Reserved block count|Inode count)'
Filesystem volume name:   learndata
Inode count:              25600
Reserved block count:     1280
Block size:               4096
```

- `e2fsck` проверяет **отмонтированную** файловую систему; `-p` чинит безопасные ошибки автоматически.
- 1280 из 25600 блоков — 5% **резерва для root**: обычные пользователи не могут занять их, поэтому `Avail` меньше `Size − Used`. Изменить — `tune2fs -m 1`.
- Число inode задаётся при `mkfs` и потом не растёт.

## tmpfs

```console
$ mount -t tmpfs -o size=10M tmpfs /mnt/data; df -h /mnt/data | tail -1 | awk '{print $1, $2}'
tmpfs 10M
```

`tmpfs` хранит файлы в памяти (и swap); после `umount` или перезагрузки они исчезают. Так обычно смонтированы `/run` и часто `/tmp`.

## LVM

```mermaid
flowchart LR
  D1[диск / раздел] --> P1[PV]
  D2[диск / раздел] --> P2[PV]
  P1 --> VG[VG learnvg]
  P2 --> VG
  VG --> LV[LV data]
  LV --> FS[ext4 в /mnt/data]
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

- **PV** — диск или раздел под LVM, **VG** — пул из PV, **LV** — «раздел» из пула. Место выделяется **экстентами** (здесь 4 МиБ).
- `lvextend -r` расширяет том **и** файловую систему, на смонтированном томе, без потери данных. Том из 180 МиБ не помещается в один PV из 116 МиБ и занимает оба.
- `-Zn` и `vgmknodes` нужны только в контейнере без udev: без них `lvcreate` падает с `not found: device not cleared`. На обычной системе — `lvcreate -n data -L 100M learnvg`.

Уборка:

```bash
umount /mnt/data; vgchange -q -an learnvg; vgremove -q -f learnvg; pvremove -q $P1 $P2; losetup -d $P1 $P2
```

## Лучшие практики

- В `fstab` — `UUID`, для несистемных дисков — `nofail`; после правки — `findmnt --verify` и `mount -a`.
- Следить за `df -h` **и** `df -i`.
- Данные приложений — на отдельном томе (LVM или отдельный диск), чтобы переполнение не остановило систему.
- Оставлять свободное место в VG для расширения и снимков.
- `e2fsck` — только на отмонтированной файловой системе.

## Частые ошибки

- ❌ Опечатка в `fstab` без проверки → ✅ `findmnt --verify`, `mount -a`.
- ❌ `lvextend` без `-r` → ✅ иначе файловая система остаётся прежнего размера.
- ❌ `e2fsck` на смонтированном разделе → ✅ отмонтировать или проверять при загрузке.
- ❌ Думать, что «Avail = Size − Used» → ✅ учитывать резерв root.

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)
- Монтирование как юниты: [11 · systemd](../11-systemd/overview.ru.md)

## Источники

- [fstab(5)](https://man7.org/linux/man-pages/man5/fstab.5.html)
- [findmnt(8)](https://man7.org/linux/man-pages/man8/findmnt.8.html)
- [e2fsck(8)](https://man7.org/linux/man-pages/man8/e2fsck.8.html), [tune2fs(8)](https://man7.org/linux/man-pages/man8/tune2fs.8.html)
- [tmpfs(5)](https://man7.org/linux/man-pages/man5/tmpfs.5.html)
- [lvm(8)](https://man7.org/linux/man-pages/man8/lvm.8.html), [lvextend(8)](https://man7.org/linux/man-pages/man8/lvextend.8.html)
