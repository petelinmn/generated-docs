---
title: "Диски и файловые системы: экспертная теория"
lang: ru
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

# Диски и файловые системы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Версии: e2fsprogs 1.47.2, util-linux 2.41.3, LVM 2.03.31.

## Справочник

### Команды

| Команда | Назначение |
|---|---|
| `lsblk [-f]`, `blkid` | устройства, разделы, файловые системы, UUID |
| `df -h`, `df -i`, `du -sh`, `du -ah \| sort -h` | место по ФС, inode, по каталогам |
| `fdisk`, `sfdisk`, `parted` | таблицы разделов |
| `mkfs.ext4`, `mkfs.xfs`, `mkswap` | создать ФС / swap |
| `mount [-o опции] устр каталог`, `umount`, `findmnt` | монтирование |
| `e2fsck`, `xfs_repair`, `tune2fs`, `resize2fs`, `xfs_growfs` | проверка и изменение ФС |
| `losetup -f --show файл`, `losetup -d` | loop-устройства |
| `fuser -m`, `lsof +L1` | кто держит ФС, удалённые открытые файлы |
| `pvcreate/vgcreate/lvcreate`, `pvs/vgs/lvs`, `lvextend -r`, `lvcreate -s` | LVM, снимки |

### Поля `fstab`

| № | Поле | Пример |
|---|---|---|
| 1 | устройство | `UUID=…`, `LABEL=…`, `/dev/mapper/vg-lv` |
| 2 | точка монтирования | `/mnt/data`, `none` для swap |
| 3 | тип | `ext4`, `xfs`, `tmpfs`, `swap`, `nfs` |
| 4 | параметры | `defaults`, `nofail`, `noatime`, `ro`, `noexec`, `x-systemd.automount` |
| 5 | dump | `0` |
| 6 | порядок fsck | `0`, `1` (корень), `2` |

### Частые параметры монтирования

| Параметр | Смысл |
|---|---|
| `ro` / `rw` | только чтение / запись |
| `noexec`, `nosuid`, `nodev` | запретить запуск, setuid, устройства — для `/tmp`, съёмных дисков |
| `noatime`, `relatime` | не обновлять / реже обновлять время доступа |
| `nofail` | не останавливать загрузку |
| `remount` | сменить параметры на лету |
| `bind` | показать каталог ещё в одном месте |

### Файловые системы

| ФС | Особенности |
|---|---|
| ext4 | универсальная, журнал, уменьшается офлайн |
| XFS | большие файлы и параллелизм, по умолчанию в RHEL, только растёт |
| Btrfs | копирование при записи, снимки, подтома, контрольные суммы |
| tmpfs | в памяти |
| overlay | слои — корень контейнеров Docker |

## Внутреннее устройство

- **VFS** — общий слой ядра: системные вызовы `open`/`read`/`write` одинаковы для любой ФС.
- **Inode** хранит метаданные и адреса блоков (в ext4 — экстентами); имя файла — запись каталога, указывающая на inode. Жёсткие ссылки — несколько имён на один inode.
- **Блок** обычно 4 КБ — минимальная единица выделения, поэтому `du` показывает 4.0K для файла из 2 байт.
- **Журнал** ext4 записывает изменения метаданных сначала в журнал, поэтому после сбоя проверка быстрая.
- **Файл удаляется**, когда исчезло последнее имя **и** закрыт последний дескриптор.
- **LVM** работает поверх **device-mapper** ядра: LV — устройство `/dev/mapper/vg-lv`, отображающее экстенты на PV.
- **Монтирование** присоединяет корень ФС к каталогу; в разных пространствах имён (namespace) — свои деревья монтирования (основа контейнеров).

## Подвохи

### Кончились inode

```console
$ mkfs.ext4 -q -F -N 64 $L; mount $L /mnt/data; df -i /mnt/data | tail -1 | awk '{print $2, $3, $4}'
64 12 52
$ (cd /mnt/data && for i in $(seq 1 100); do touch f$i 2>/dev/null || { echo "failed at file $i"; break; }; done)
failed at file 53
$ df -h /mnt/data | tail -1 | awk '{print $5}'
1%
```

Место есть (1%), а файлы не создаются: кончились inode. Типично для миллионов мелких файлов (кэши, сессии).

### Удалённый, но открытый файл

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

Файла нет в каталоге, но место занято, пока процесс держит дескриптор. Так бывает с логами после `rm` вместо ротации.

### Разреженный файл

```console
$ truncate -s 200M disk.img; ls -lh disk.img | awk '{print $5}'; du -h disk.img
200M
0	disk.img
```

Размер 200M, занято 0: блоки выделяются при записи. Копирование без `--sparse` может «раздуть» такой файл.

### Файлы под точкой монтирования

Если в `/mnt/data` были файлы до `mount`, они скрыты смонтированной ФС, но занимают место на родительской — `du` их не видит. Найти: `mount --bind / /tmp/root` и `du` там.

### LVM в контейнере

Без udev `lvcreate` падает с `/dev/learnvg/data: not found: device not cleared`. Обход на стенде — `-Zn` (не обнулять начало тома) и `vgmknodes`; на реальной системе это не нужно.

## Компромиссы и альтернативы

- **Разделы или LVM:** LVM гибче (расширение, снимки, перенос между дисками), но добавляет слой.
- **ext4 или XFS или Btrfs:** ext4 — по умолчанию и просто, XFS — большие объёмы, Btrfs — снимки и CoW.
- **Локальный диск или сетевое хранилище (NFS, iSCSI, облачные тома):** сеть даёт переносимость, локальный диск — скорость.
- **Свой LVM или облачные диски:** в облаке том проще расширить средствами провайдера, затем `growpart` и `resize2fs`.

## Вопросы с собеседований

<details><summary>1. Чем `df` отличается от `du`?</summary>

`df` спрашивает у файловой системы, сколько занято и свободно; `du` суммирует размеры файлов в каталоге.

→ [Основы](basics.ru.md#свободное-место-df-и-du)

</details>

<details><summary>2. Почему `df` и `du` могут показывать разное?</summary>

Удалённые, но открытые файлы, файлы под точкой монтирования, разреженные файлы, резерв root, метаданные.

→ [Экспертный](expert.ru.md#подвохи)

</details>

<details><summary>3. Диск «полный», а `df -h` показывает 1%. Что проверить?</summary>

`df -i` — могли кончиться inode.

→ [Экспертный](expert.ru.md#подвохи)

</details>

<details><summary>4. Удалили большой лог, место не освободилось. Почему и что делать?</summary>

Файл держит открытым процесс; найти через `lsof +L1` или `/proc/*/fd`, перезапустить процесс или усечь файл `: > /proc/PID/fd/N`.

→ [Экспертный](expert.ru.md#подвохи)

</details>

<details><summary>5. Что такое inode?</summary>

Структура с метаданными файла (права, владелец, размер, адреса блоков); имя хранится в каталоге и ссылается на inode.

→ [Экспертный](expert.ru.md#внутреннее-устройство)

</details>

<details><summary>6. Зачем `UUID` в `fstab`?</summary>

Имена `/dev/sdX` зависят от порядка обнаружения дисков; UUID стабилен.

→ [Продвинутый](advanced.ru.md#fstab)

</details>

<details><summary>7. Что делает `nofail`?</summary>

Если устройства нет, загрузка продолжается, а не уходит в аварийный режим.

→ [Продвинутый](advanced.ru.md#fstab)

</details>

<details><summary>8. Как проверить `fstab` до перезагрузки?</summary>

`findmnt --verify` и `mount -a`.

→ [Продвинутый](advanced.ru.md#fstab)

</details>

<details><summary>9. Почему `umount` пишет `target is busy`?</summary>

Файловую систему использует процесс: открытый файл или текущий каталог. Найти — `fuser -m` или `lsof`.

→ [Основы](basics.ru.md#монтирование)

</details>

<details><summary>10. Что такое PV, VG и LV?</summary>

Физический том, группа томов (пул), логический том из пула.

→ [Продвинутый](advanced.ru.md#lvm)

</details>

<details><summary>11. Как увеличить LV вместе с файловой системой?</summary>

`lvextend -r -L +N` (или `lvresize -r`); без `-r` нужен отдельный `resize2fs`/`xfs_growfs`.

→ [Продвинутый](advanced.ru.md#lvm)

</details>

<details><summary>12. Можно ли уменьшить XFS?</summary>

Нет, XFS только растёт; ext4 можно уменьшить в отмонтированном состоянии.

→ [Экспертный](expert.ru.md#справочник)

</details>

<details><summary>13. Зачем резерв 5% в ext4?</summary>

Чтобы root и системные службы могли работать при заполненном диске; меняется `tune2fs -m`.

→ [Продвинутый](advanced.ru.md#проверка-и-параметры-ext4)

</details>

<details><summary>14. Что такое разреженный (sparse) файл?</summary>

Файл с «дырами», под которые не выделены блоки: размер большой, занятое место — нет.

→ [Экспертный](expert.ru.md#подвохи)

</details>

<details><summary>15. Что такое tmpfs и где он используется?</summary>

Файловая система в памяти; `/run`, часто `/tmp`, `/dev/shm`.

→ [Продвинутый](advanced.ru.md#tmpfs)

</details>

## Связанные материалы

- Раньше: [основы](basics.ru.md), [продвинутая теория](advanced.ru.md)
- Процессы и дескрипторы: [06 · Процессы](../06-processes/overview.ru.md)
- Аналоги: [Docker: тома и данные](../../../docker/modules/04-volumes-and-data/overview.ru.md), [Kubernetes: хранилище](../../../kubernetes/modules/08-storage/overview.ru.md)

## Источники

- [ext4 — документация ядра](https://docs.kernel.org/filesystems/ext4/index.html)
- [mke2fs(8)](https://man7.org/linux/man-pages/man8/mke2fs.8.html)
- [mount(8)](https://man7.org/linux/man-pages/man8/mount.8.html)
- [fstab(5)](https://man7.org/linux/man-pages/man5/fstab.5.html)
- [lvm(8)](https://man7.org/linux/man-pages/man8/lvm.8.html)
- [xfs_growfs(8)](https://man7.org/linux/man-pages/man8/xfs_growfs.8.html)
