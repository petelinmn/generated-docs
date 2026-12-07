---
title: "Закончилось место на диске: экспертная теория"
lang: ru
track: linux
kind: recipe
doc: expert
slug: disk-full-troubleshooting
part: 2
tags: [disk-space, inodes, troubleshooting, logrotate]
versions: "Ubuntu 26.04, coreutils, lsof, logrotate"
status: draft
updated: 2026-12-07
---

# Закончилось место на диске: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Почему df и du расходятся

| Причина | Как обнаружить |
|---|---|
| Удалённые открытые файлы | `lsof +L1` |
| Файлы под точкой монтирования | `mount --bind / /mnt/root` и `du` там |
| Резерв для root (ext4) | `dumpe2fs -h`, `tune2fs -m` |
| Разреженные файлы | `du` против `du --apparent-size` |
| Снимки (LVM, btrfs, ZFS) | инструменты тома |
| Метаданные файловой системы | `df` сразу после форматирования |

Файлы, скрытые под смонтированным каталогом:

```console
$ mkdir -p /mnt/data/under && head -c 8M /dev/zero > /mnt/data/under/old.bin
$ mount -t tmpfs none /mnt/data/under
$ du -sh /mnt/data/under | awk '{print $1, "visible"}'
0 visible
$ df -h /mnt/data | awk 'NR==2 {print $3, "used"}'
22M used
$ umount /mnt/data/under
$ du -sh /mnt/data/under | awk '{print $1, "after umount"}'
8.0M after umount
```

Разреженный файл:

```console
$ truncate -s 1G /mnt/data/sparse.img
$ ls -lh /mnt/data/sparse.img | awk '{print $5, "apparent"}'
1.0G apparent
$ du -h /mnt/data/sparse.img | awk '{print $1, "on disk"}'
0 on disk
$ rm /mnt/data/sparse.img
```

Резерв блоков в свежей ext4:

```console
$ truncate -s 20M /tmp/ext.img && mkfs.ext4 -q /tmp/ext.img
$ dumpe2fs -h /tmp/ext.img 2>/dev/null | grep -E '^(Block count|Reserved block count)'
Block count:              5120
Reserved block count:     256
$ rm /tmp/ext.img
```

## Расширение тома

Если данные нужные, увеличивают том: в облаке — диск, затем раздел (`growpart`), том LVM (`lvextend -r`) и файловую систему (`resize2fs` для ext4, `xfs_growfs` для XFS). XFS нельзя уменьшить. Перед операциями — снимок или бэкап.

> ⚠️ Проверить: расширение тома здесь не выполнялось.

## Подвохи

- **`rm` лога работающего сервиса** не освобождает место и прячет файл.
- **`du` без `-x`** уходит в `/proc` и сетевые диски.
- **`du` без root** не видит часть каталогов и занижает итог.
- **Полный `/` мешает самим инструментам:** некуда писать временные файлы.
- **Удаление файлов базы данных вручную** (WAL, binlog) портит данные.
- **`find … -delete` с неверным условием** необратим: сначала `-print`.
- **Опция `-delete` перед фильтрами** удалит всё: порядок важен.

## Предотвращение

- Оповещение при 80% и 90% по байтам **и** inode.
- Ротация всех логов, лимит журнала.
- Отдельные тома для `/var`, данных и логов, чтобы переполнение одного не останавливало систему.
- Квоты и лимиты для временных файлов.
- Прогноз роста: когда место закончится при текущем темпе.

## Вопросы с собеседований

<details><summary>1. С чего начать при «No space left on device»?</summary>

`df -h` и `df -i`.

→ [основы](basics.ru.md#подтвердить-проблему)

</details>

<details><summary>2. Зачем `du -x`?</summary>

Не выходить на другие файловые системы.

→ [основы](basics.ru.md#найти-крупное)

</details>

<details><summary>3. Почему удаление не освободило место?</summary>

Файл открыт процессом.

→ [основы](basics.ru.md#удалённый-но-открытый-файл)

</details>

<details><summary>4. Как освободить место от растущего лога без перезапуска?</summary>

Обнулить: `truncate -s 0`.

→ [основы](basics.ru.md#обнулить-вместо-удаления)

</details>

<details><summary>5. Место есть, а файл не создаётся. Почему?</summary>

Закончились inode.

→ [продвинутая](advanced.ru.md#закончились-inode)

</details>

<details><summary>6. Минус `copytruncate`?</summary>

Можно потерять строки.

→ [продвинутая](advanced.ru.md#logrotate)

</details>

<details><summary>7. Что может прятаться под точкой монтирования?</summary>

Файлы, записанные до монтирования.

→ [эксперт](expert.ru.md#почему-df-и-du-расходятся)

</details>

<details><summary>8. Что такое резерв блоков ext4?</summary>

Доля, доступная только root.

→ [эксперт](expert.ru.md#почему-df-и-du-расходятся)

</details>

<details><summary>9. Почему опасно удалять WAL вручную?</summary>

База станет повреждённой или невосстановимой.

→ [эксперт](expert.ru.md#подвохи)

</details>

<details><summary>10. Можно ли уменьшить XFS?</summary>

Нет.

→ [эксперт](expert.ru.md#расширение-тома)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [13 · Диски и хранение](../../modules/13-storage-and-disks/overview.ru.md)
- [15 · Производительность и диагностика](../../modules/15-performance-troubleshooting/overview.ru.md)
- [Анализ логов](../../recipes/log-analysis/overview.ru.md)

## Источники

- [df invocation](https://www.gnu.org/software/coreutils/manual/html_node/df-invocation.html)
- [du invocation](https://www.gnu.org/software/coreutils/manual/html_node/du-invocation.html)
- [lsof(8)](https://man7.org/linux/man-pages/man8/lsof.8.html)
- [logrotate(8)](https://man7.org/linux/man-pages/man8/logrotate.8.html)
- [journald.conf(5)](https://www.freedesktop.org/software/systemd/man/latest/journald.conf.html)
- [tune2fs(8)](https://man7.org/linux/man-pages/man8/tune2fs.8.html)
