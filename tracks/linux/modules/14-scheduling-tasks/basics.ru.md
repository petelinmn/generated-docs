---
title: "Планирование задач: базовая теория"
lang: ru
track: linux
kind: module
doc: basics
slug: 14-scheduling-tasks
part: 3
tags: [cron, systemd-timers, at, scheduling]
versions: "Ubuntu 26.04, systemd"
status: draft
updated: 2026-12-07
---

# Планирование задач: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Вывод получен в контейнере Ubuntu 26.04 с запущенным systemd. Выполняйте такие примеры в одноразовом окружении.

## Формат расписания

Пять полей и команда:

```text
┌───── minute (0-59)
│ ┌───── hour (0-23)
│ │ ┌───── day of month (1-31)
│ │ │ ┌───── month (1-12)
│ │ │ │ ┌───── day of week (0-7, 0 and 7 = Sunday)
│ │ │ │ │
* * * * * command
```

| Запись | Значение |
|---|---|
| `*/15 * * * *` | каждые 15 минут |
| `30 2 * * *` | ежедневно в 02:30 |
| `0 9-17 * * 1-5` | каждый час с 9 до 17 по будням |
| `0 0 1 * *` | первого числа каждого месяца |
| `@reboot`, `@daily` | при загрузке, раз в сутки |

Если заданы и день месяца, и день недели, задача запускается при совпадении **любого** из них.

## crontab

Пользовательскую таблицу редактируют `crontab -e`; здесь она устанавливается из stdin. За две минуты задача сработала на каждой границе минуты (символы `%` экранированы — почему, сказано в продвинутой теории):

```console
$ echo '* * * * * date +\%H:\%M >> /lab/tick.log' | crontab -
$ crontab -l
* * * * * date +\%H:\%M >> /lab/tick.log
$ sleep 125
$ wc -l < /lab/tick.log
2
```

`crontab -r` удаляет всю таблицу без подтверждения. Ошибка в расписании отклоняется целиком:

```console
$ echo '61 * * * * true' | crontab - ; echo "exit=$?"
"-":0: bad minute
errors in crontab file, can't install.
exit=1
```

## Системные задачи

```console
$ ls /etc/cron.daily /etc/cron.d
/etc/cron.d:
e2scrub_all

/etc/cron.daily:
apt-compat
dpkg
$ grep -v '^#' /etc/crontab | grep -v '^$'
SHELL=/bin/sh
17 *	* * *	root	cd / && run-parts --report /etc/cron.hourly
25 6	* * *	root	test -x /usr/sbin/anacron || { cd / && run-parts --report /etc/cron.daily; }
47 6	* * 7	root	test -x /usr/sbin/anacron || { cd / && run-parts --report /etc/cron.weekly; }
52 6	1 * *	root	test -x /usr/sbin/anacron || { cd / && run-parts --report /etc/cron.monthly; }
```

В `/etc/crontab` и `/etc/cron.d/*` между расписанием и командой указывается пользователь. Каталоги `cron.hourly`, `cron.daily` и другие содержат просто исполняемые скрипты.

## Разовый запуск at

```console
$ echo 'date +%A > /lab/at.txt' | at now + 1 minute 2>&1 | sed 's/at .*/at <time>/'
warning: commands will be executed using /bin/sh
job 1 at <time>
$ atq | wc -l
1
$ sleep 70
$ atq | wc -l
0
$ test -s /lab/at.txt && echo written
written
```

Задание выполняется один раз и исчезает из очереди (`atq`); `atrm` удаляет ещё не выполненное.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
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
