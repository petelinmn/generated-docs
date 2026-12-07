---
title: "Скрипт бэкапа: экспертная теория"
lang: ru
track: linux
kind: recipe
doc: expert
slug: backup-script
part: 2
tags: [backup, bash, rotation, systemd-timers, restore]
versions: "Ubuntu 26.04, tar, systemd"
status: draft
updated: 2026-12-07
---

# Скрипт бэкапа: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Стратегии копирования

| Тип | Что копируется | Восстановление |
|---|---|---|
| Полный | всё | один архив |
| Инкрементальный | изменения с прошлой копии | полный + вся цепочка |
| Дифференциальный | изменения с полного | полный + один |
| Снимки с жёсткими ссылками | изменения, но вид полной копии | любой каталог |
| Дедупликация блоков | уникальные блоки | любая версия |

Снимки средствами `rsync --link-dest`: неизменённые файлы — жёсткие ссылки, место не тратится.

```console
$ mkdir -p /var/backups/snap
$ rsync -a /srv/data/ /var/backups/snap/day1/
$ echo changed > /srv/data/a.txt
$ rsync -a --link-dest=/var/backups/snap/day1 /srv/data/ /var/backups/snap/day2/
$ cat /var/backups/snap/day1/a.txt /var/backups/snap/day2/a.txt
one
changed
$ stat -c '%h %n' /var/backups/snap/day2/a.txt /var/backups/snap/day2/sub/b.txt
1 /var/backups/snap/day2/a.txt
2 /var/backups/snap/day2/sub/b.txt
```

Счётчик ссылок 2 у `b.txt` значит, что оба снимка используют один файл.

## Согласованность

Копирование файлов работающей программы даёт «разорванное» состояние: часть файлов старая, часть новая. Решения: штатный дамп (`pg_dump`), снимок файловой системы или тома (LVM, ZFS, btrfs) и копирование из него, остановка приложения на время копии. RPO — сколько данных можно потерять (определяет частоту), RTO — за сколько нужно восстановиться (определяет формат и способ хранения).

> ⚠️ Проверить: снимки LVM/ZFS/btrfs здесь не проверялись.

## Подвохи

**Абсолютные пути:** `tar` убирает начальный `/` и предупреждает; в архиве остаётся `srv/data`.

```console
$ tar -czf /tmp/abs.tar.gz /srv/data 2>&1 | head -1
tar: Removing leading `/' from member names
$ tar -tzf /tmp/abs.tar.gz | head -1
srv/data/
```

- **Файл изменился во время чтения:** `tar` завершается с кодом 1, и `set -e` прервёт скрипт.
- **`find … -mtime +7`** может удалить все копии, если бэкапы давно не создавались; ротация по количеству безопаснее.
- **Разреженные файлы, ACL и xattr** не сохраняются без `--sparse`, `--acls`, `--xattrs`.
- **Слеш в `rsync src/`** значит «содержимое», без слеша — сам каталог.
- **Шифрование:** копии с секретами вне сервера должны быть зашифрованы, а ключ — храниться отдельно.

## Альтернативы

- **restic, BorgBackup** — дедупликация, шифрование, проверка репозитория.
- **rsnapshot** — готовые снимки на `rsync`.
- **Бэкап облачного провайдера** — просто, но тоже требует проверки восстановления.
- **Репликация — не бэкап:** удаление реплицируется тоже.

## Вопросы с собеседований

<details><summary>1. Зачем `tar -C`?</summary>

Чтобы пути в архиве были относительными.

→ [основы](basics.ru.md#одна-команда)

</details>

<details><summary>2. Как убедиться, что бэкап пригоден?</summary>

Восстановить в отдельное место и сравнить.

→ [основы](basics.ru.md#восстановление)

</details>

<details><summary>3. Зачем писать во временный файл?</summary>

Чтобы недописанный архив не выглядел готовым.

→ [продвинутая](advanced.ru.md#что-делает-скрипт-надёжным)

</details>

<details><summary>4. Что делает `flock -n`?</summary>

Не даёт запустить второй бэкап одновременно.

→ [продвинутая](advanced.ru.md#что-делает-скрипт-надёжным)

</details>

<details><summary>5. Зачем `Persistent=true`?</summary>

Выполнить пропущенный запуск.

→ [продвинутая](advanced.ru.md#расписание)

</details>

<details><summary>6. Что такое правило 3-2-1?</summary>

Три копии, два вида носителей, одна вне площадки.

→ [продвинутая](advanced.ru.md#копия-в-другое-место)

</details>

<details><summary>7. Чем инкрементальный отличается от дифференциального?</summary>

Первый хранит изменения с прошлой копии, второй — с последней полной.

→ [эксперт](expert.ru.md#стратегии-копирования)

</details>

<details><summary>8. Что такое RPO и RTO?</summary>

Допустимая потеря данных и допустимое время восстановления.

→ [эксперт](expert.ru.md#согласованность)

</details>

<details><summary>9. Почему нельзя просто копировать файлы СУБД?</summary>

Копия может быть несогласованной.

→ [эксперт](expert.ru.md#согласованность)

</details>

<details><summary>10. Заменяет ли репликация бэкап?</summary>

Нет.

→ [эксперт](expert.ru.md#альтернативы)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [09 · Скрипты Bash](../../modules/09-bash-scripting/overview.ru.md)
- [14 · Планирование задач](../../modules/14-scheduling-tasks/overview.ru.md)
- [13 · Диски и хранение](../../modules/13-storage-and-disks/overview.ru.md)
- [Kubernetes: бэкапы через CronJob](../../../kubernetes/recipes/cronjob-backup/overview.ru.md)

## Источники

- [GNU tar manual](https://www.gnu.org/software/tar/manual/tar.html)
- [flock(1)](https://man7.org/linux/man-pages/man1/flock.1.html)
- [rsync(1)](https://download.samba.org/pub/rsync/rsync.1)
- [systemd.timer(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.timer.html)
- [restic documentation](https://restic.readthedocs.io/en/stable/)
