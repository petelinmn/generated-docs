---
title: "Скрипт бэкапа: продвинутая теория"
lang: ru
track: linux
kind: recipe
doc: advanced
slug: backup-script
part: 2
tags: [backup, bash, rotation, systemd-timers, restore]
versions: "Ubuntu 26.04, tar, systemd"
status: draft
updated: 2026-12-07
---

# Скрипт бэкапа: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Ошибки и блокировка

Скрипт различимо сообщает о проблемах; второй запуск при занятой блокировке выходит с кодом 2:

```console
$ backup.sh /srv/missing /var/backups/app; echo "exit=$?"
2026-12-07_07:14:48 ERROR no such directory: /srv/missing
exit=1
$ backup.sh; echo "exit=$?"
/usr/local/bin/backup.sh: line 5: 1: source directory required
exit=1
$ (flock 9; backup.sh /srv/data /var/backups/app; echo "exit=$?") 9>/var/backups/app/.lock
2026-12-07_07:14:48 ERROR another backup is running
exit=2
```

## Что делает скрипт надёжным

| Приём | От чего защищает |
|---|---|
| `${1:?…}` | запуск без аргументов |
| `flock -n` | два бэкапа одновременно |
| файл `.part` и `mv` | недописанный архив выглядит готовым |
| `trap … EXIT` | мусор после сбоя |
| `gzip -t` | повреждённый поток |
| `sha256sum` | порча при хранении и передаче |
| `chmod 700` | чтение копий посторонними |

Обрезанный архив действительно отвергается:

```console
$ head -c 100 "$(ls /var/backups/app/data-*.tar.gz | tail -1)" > /tmp/broken.tar.gz
$ gzip -t /tmp/broken.tar.gz 2>&1 | sed 's/.*gz: //'

unexpected end of file
```

## Расписание

`/etc/systemd/system/backup.service`:

```ini
[Unit]
Description=Back up /srv/data

[Service]
Type=oneshot
ExecStart=/usr/local/bin/backup.sh /srv/data /var/backups/app 7
Nice=10
IOSchedulingClass=idle
```

`/etc/systemd/system/backup.timer`:

```ini
[Unit]
Description=Daily backup

[Timer]
OnCalendar=*-*-* 02:30
RandomizedDelaySec=15m
Persistent=true

[Install]
WantedBy=timers.target
```

```console
$ systemctl daemon-reload
$ systemctl enable --now backup.timer 2>/dev/null
$ systemctl is-enabled backup.timer
enabled
$ systemctl start backup.service; systemctl show backup.service -p Result
Result=success
$ journalctl -u backup.service -o cat --no-pager | grep created | sed -E 's/[0-9]{4}-[0-9]{2}-[0-9]{2}_[0-9:]+ //; s/[0-9]{8}-[0-9]{6}-[0-9]+/<time>/'
created data-<time>.tar.gz (185 bytes)
```

`Persistent=true` наверстает запуск, если машина была выключена. Проверяйте, что бэкап выполняется: `OnFailure=` у сервиса или мониторинг возраста последнего архива.

> ⚠️ Проверить: `OnFailure=`-оповещения и срабатывание таймера по расписанию здесь не проверялись; сервис запущен вручную.

## Копия в другое место

```bash
rsync -a --partial /var/backups/app/ backup@backup-host:/backups/app/
rclone copy /var/backups/app remote:bucket/app
restic -r s3:s3.example.com/bucket backup /srv/data
```

Учётные данные для выгрузки должны позволять только добавлять копии, а не удалять: иначе взломанный сервер уничтожит и бэкапы.

> ⚠️ Проверить: команды выгрузки не запускались: нужен удалённый сервер или хранилище.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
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
