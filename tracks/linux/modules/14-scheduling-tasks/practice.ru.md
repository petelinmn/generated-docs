---
title: "Практикум: задачи по расписанию"
lang: ru
track: linux
kind: module
doc: practice
slug: 14-scheduling-tasks
part: 3
tags: [cron, systemd-timers, at, scheduling]
versions: "Ubuntu 26.04, systemd"
status: draft
updated: 2026-12-28
---

# Практикум: задачи по расписанию

🌐 **Русский** · [English](practice.en.md)

crontab, системные каталоги cron, разовая задача `at`, окружение задач и защита от наложения запусков. Ожидание реальное: около трёх с половиной минут. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Всё выполняется в одноразовом контейнере без особых привилегий: ваша система не меняется, а `exit` удаляет контейнер вместе со всем созданным. Первая команда набирается на своей машине (нужен Docker), остальные — уже внутри контейнера, под `root`.

```bash
docker run --rm -it --hostname learn ubuntu:26.04 bash
```

```bash
export DEBIAN_FRONTEND=noninteractive
apt-get update -qq > /dev/null && apt-get install -y -qq cron at > /dev/null 2>&1    # tools used below
mkdir -p /lab && cd /lab
grep PRETTY_NAME /etc/os-release
```

```text
PRETTY_NAME="Ubuntu 26.04.1 LTS"
```

## Часть 1. Синтаксис и системные расписания

Пять полей: минута, час, день месяца, месяц, день недели.

```bash
grep -v '^#' /etc/crontab | grep -v '^$'
ls /etc/cron.daily /etc/cron.d
echo '61 * * * * true' | crontab - ; echo "exit=$?"     # a wrong field is rejected
```

```text
SHELL=/bin/sh
17 *	* * *	root	cd / && run-parts --report /etc/cron.hourly
25 6	* * *	root	test -x /usr/sbin/anacron || { cd / && run-parts --report /etc/cron.daily; }
47 6	* * 7	root	test -x /usr/sbin/anacron || { cd / && run-parts --report /etc/cron.weekly; }
52 6	1 * *	root	test -x /usr/sbin/anacron || { cd / && run-parts --report /etc/cron.monthly; }
/etc/cron.d:
e2scrub_all

/etc/cron.daily:
apt-compat
dpkg
"-":0: bad minute
errors in crontab file, can't install.
exit=1
```

## Часть 2. Задачи и их окружение

```bash
printf '#!/bin/sh\necho "report done"\n' > /usr/local/bin/shop-report; chmod +x /usr/local/bin/shop-report
printf '#!/bin/sh\necho "start $(date +%%S)" >> /lab/$1.log\nsleep 90\n' > /usr/local/bin/slow-job; chmod +x /usr/local/bin/slow-job
cat > jobs.cron <<'JOBS'
* * * * * shop-report >> /lab/bare.log 2>&1
* * * * * /usr/local/bin/shop-report >> /lab/full.log 2>&1
* * * * * echo $PATH >> /lab/path.log
* * * * * /usr/local/bin/slow-job plain
* * * * * flock -n /lab/slow.lock /usr/local/bin/slow-job locked
JOBS
crontab jobs.cron; crontab -l
cron                                                   # in a container the daemon is started by hand
```

```text
* * * * * shop-report >> /lab/bare.log 2>&1
* * * * * /usr/local/bin/shop-report >> /lab/full.log 2>&1
* * * * * echo $PATH >> /lab/path.log
* * * * * /usr/local/bin/slow-job plain
* * * * * flock -n /lab/slow.lock /usr/local/bin/slow-job locked
```

## Часть 3. Разовая задача at

```bash
atd
echo 'date +%A > /lab/at.txt' | at now + 1 minute 2>&1 | sed 's/at .*/at <time>/'
atq | wc -l
sleep 130                                              # two cron runs and the at task
atq | wc -l
cat /lab/at.txt
```

```text
warning: commands will be executed using /bin/sh
job 1 at <time>
1
0
Monday
```

## Часть 4. Что получилось

```bash
for f in bare full path; do echo "--- $f.log"; sort -u /lab/$f.log; done
for f in plain locked; do echo "--- $f.log: $(wc -l < /lab/$f.log) starts"; done
crontab -r; crontab -l; echo "exit=$?"
```

```text
--- bare.log
/bin/sh: 1: shop-report: not found
--- full.log
report done
--- path.log
/usr/bin:/bin
--- plain.log: 2 starts
--- locked.log: 1 starts
no crontab for root
exit=1
```

**Проверка:** в `plain.log` запусков больше, чем в `locked.log`: `flock -n` пропускает запуск, пока не закончился прошлый.

## Убрать за собой

```bash
exit      # the container was started with --rm, so it is deleted
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
