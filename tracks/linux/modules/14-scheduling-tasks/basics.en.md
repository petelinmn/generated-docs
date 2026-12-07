---
title: "Scheduling tasks: basics"
lang: en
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

# Scheduling tasks: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The output was obtained in an Ubuntu 26.04 container with systemd running. Run such examples in a disposable environment.

## The schedule format

Five fields and a command:

```text
┌───── minute (0-59)
│ ┌───── hour (0-23)
│ │ ┌───── day of month (1-31)
│ │ │ ┌───── month (1-12)
│ │ │ │ ┌───── day of week (0-7, 0 and 7 = Sunday)
│ │ │ │ │
* * * * * command
```

| Entry | Meaning |
|---|---|
| `*/15 * * * *` | every 15 minutes |
| `30 2 * * *` | daily at 02:30 |
| `0 9-17 * * 1-5` | every hour from 9 to 17 on weekdays |
| `0 0 1 * *` | on the first of every month |
| `@reboot`, `@daily` | at boot, once a day |

If both the day of month and the day of week are given, the job runs when **either** matches.

## crontab

A user's table is edited with `crontab -e`; here it is installed from stdin. In two minutes the job fired at each minute boundary (the `%` characters are escaped — the advanced level explains why):

```console
$ echo '* * * * * date +\%H:\%M >> /lab/tick.log' | crontab -
$ crontab -l
* * * * * date +\%H:\%M >> /lab/tick.log
$ sleep 125
$ wc -l < /lab/tick.log
2
```

`crontab -r` removes the whole table without confirmation. A bad schedule is rejected as a whole:

```console
$ echo '61 * * * * true' | crontab - ; echo "exit=$?"
"-":0: bad minute
errors in crontab file, can't install.
exit=1
```

## System jobs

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

In `/etc/crontab` and `/etc/cron.d/*` a user is given between the schedule and the command. The directories `cron.hourly`, `cron.daily` and others hold plain executable scripts.

## One-off runs with at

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

The job runs once and disappears from the queue (`atq`); `atrm` removes a pending one.

## Related materials

- [Advanced theory](advanced.en.md)
- [11 · systemd](../../modules/11-systemd/overview.en.md)
- [09 · Bash scripting](../../modules/09-bash-scripting/overview.en.md)
- [Kubernetes: backups with a CronJob](../../../kubernetes/recipes/cronjob-backup/overview.en.md)

## Sources

- [crontab(5)](https://man7.org/linux/man-pages/man5/crontab.5.html)
- [crontab(1)](https://man7.org/linux/man-pages/man1/crontab.1.html)
- [at(1)](https://man7.org/linux/man-pages/man1/at.1p.html)
- [systemd.timer(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.timer.html)
- [systemd.time(7)](https://www.freedesktop.org/software/systemd/man/latest/systemd.time.html)
- [flock(1)](https://man7.org/linux/man-pages/man1/flock.1.html)
