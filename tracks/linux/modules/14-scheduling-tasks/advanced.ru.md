---
title: "Планирование задач: продвинутая теория"
lang: ru
track: linux
kind: module
doc: advanced
slug: 14-scheduling-tasks
part: 3
tags: [cron, systemd-timers, at, scheduling]
versions: "Ubuntu 26.04, systemd"
status: draft
updated: 2026-12-28
---

# Планирование задач: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [базовую теорию](basics.ru.md).

## Окружение cron

Задача получает не то окружение, что ваша интерактивная оболочка:

```console
$ echo '* * * * * env | sort > /lab/cronenv.txt' | crontab -
$ sleep 65
$ grep -E '^(HOME|PATH|SHELL|LOGNAME)=' /lab/cronenv.txt
HOME=/root
LOGNAME=root
PATH=/usr/local/sbin:/usr/local/bin:/usr/sbin:/usr/bin:/sbin:/bin:/usr/games:/usr/local/games:/snap/bin
SHELL=/bin/sh
$ cat /etc/environment
PATH="/usr/local/sbin:/usr/local/bin:/usr/sbin:/usr/bin:/sbin:/bin:/usr/games:/usr/local/games:/snap/bin"
$ crontab -r
```

`~/.bashrc` и `~/.profile` не читаются, а оболочка — `/bin/sh`. Здесь `PATH` пришёл из `/etc/environment`; по crontab(5) без этого он может быть всего лишь `/usr/bin:/bin`. Поэтому команда, работающая в терминале, может не найти программу. Решения: полные пути, `PATH=` в начале crontab, обёртка-скрипт.

## Символ процента

В crontab неэкранированный `%` означает конец команды (остальное идёт ей на stdin). Первая строка ниже обрезана до `date +`, вторая — правильная:

```console
$ printf '%s\n' '* * * * * date +%H > /lab/a.txt' '* * * * * date +\%H > /lab/b.txt' | crontab -
$ sleep 65
$ wc -c /lab/a.txt /lab/b.txt
wc: /lab/a.txt: No such file or directory
3 /lab/b.txt
3 total
$ crontab -r
```

Файл `a.txt` так и не появился: перенаправление оказалось в отрезанной части. В `b.txt` — час. Экранируйте `\%` или переносите логику в скрипт.

## Таймеры systemd

Таймер запускает одноимённый сервис:

`/etc/systemd/system/report.service`:

```ini
[Unit]
Description=Write a report line

[Service]
Type=oneshot
ExecStart=/bin/sh -c 'echo "report $(date +%%S)" >> /lab/report.log'
```

`/etc/systemd/system/report.timer`:

```ini
[Unit]
Description=Run report every 20 seconds

[Timer]
OnActiveSec=1s
OnUnitActiveSec=20s
AccuracySec=1s

[Install]
WantedBy=timers.target
```

```console
$ systemctl daemon-reload
$ systemctl enable --now report.timer 2>&1 | sed 's/→.*/→ …/'
Created symlink '/etc/systemd/system/timers.target.wants/report.timer' → …
$ sleep 45
$ wc -l < /lab/report.log
3
$ systemctl show report.timer -p ActiveState -p Unit
ActiveState=active
Unit=report.service
```

Запуски идут от момента активации таймера и от предыдущего запуска сервиса. Логи — в журнале:

```console
$ journalctl -u report.service -o cat --no-pager | grep -E 'Finished|Started' | head -2
Finished report.service - Write a report line.
Finished report.service - Write a report line.
$ systemctl status report.service --no-pager | grep -E 'Active:|Loaded:' | sed 's/since .*//; s/; .*)/)/'
     Loaded: loaded (/etc/systemd/system/report.service)
     Active: inactive (dead) 
```

Календарные выражения проверяются без запуска:

```console
$ systemd-analyze calendar 'Mon..Fri *-*-* 09:30' | grep -E 'Original|Normalized'
  Original form: Mon..Fri *-*-* 09:30
Normalized form: Mon..Fri *-*-* 09:30:00
$ systemd-analyze calendar daily | grep Normalized
Normalized form: *-*-* 00:00:00
$ systemd-analyze calendar '*:0/15' | grep Normalized
Normalized form: *-*-* *:00/15:00
```

## Защита от наложения

cron запустит задачу снова, даже если предыдущая не закончилась. `flock -n` берёт блокировку или сразу выходит:

```console
$ printf '%s\n' '#!/bin/sh' 'exec 9>/lab/job.lock' 'flock -n 9 || { echo "already running"; exit 0; }' 'sleep 3; echo done' > /lab/job.sh
$ chmod +x /lab/job.sh
$ /lab/job.sh & sleep 1; /lab/job.sh; wait
already running
done
```

Таймер systemd не запускает уже активный сервис повторно.

## Частые ошибки

- **Вывод задач теряется** или уходит в почту: перенаправляйте в файл или используйте `logger`.
- **Относительные пути:** рабочий каталог — домашний.
- **Забытый перевод строки** в конце файла `cron.d`.
- **Имена файлов с точкой в `cron.daily`:** `run-parts` их пропускает.
- **Расчёт на то, что cron догонит пропуски:** обычный cron этого не делает.

> ⚠️ Проверить: поведение `run-parts` с точками в именах, перевод строки в `cron.d` и доставка вывода почтой — по документации; здесь не воспроизводились.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [11 · systemd](../../modules/11-systemd/overview.ru.md)
- [09 · Скрипты Bash](../../modules/09-bash-scripting/overview.ru.md)
- [Kubernetes: бэкапы через CronJob](../../../kubernetes/recipes/cronjob-backup/overview.ru.md)

## Источники

- [crontab(5)](https://man7.org/linux/man-pages/man5/crontab.5.html)
- [crontab(1)](https://man7.org/linux/man-pages/man1/crontab.1.html)
- [at(1)](https://man7.org/linux/man-pages/man1/at.1p.html)
- [systemd.timer(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.timer.html)
- [systemd.time(7)](https://www.freedesktop.org/software/systemd/man/latest/systemd.time.html)
- [flock(1)](https://man7.org/linux/man-pages/man1/flock.1.html)
