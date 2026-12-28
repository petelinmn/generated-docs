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
updated: 2026-12-28
---

# Scheduling tasks: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

The output was obtained in an Ubuntu 26.04 container with systemd running. Run such examples in a disposable environment.

## What this module is about

Backups, log rotation, reports and cleanup must run by themselves, on a schedule, without a person. The module shows the classic scheduler cron, the one-off `at` and the place of systemd timers. It builds on [systemd services](../11-systemd/basics.en.md) and [Bash scripts](../09-bash-scripting/basics.en.md): a scheduler launches what already knows how to work without a person.

By the end of the module the reader can:

- write a schedule in five fields and install it through `crontab`;
- explain why a task that works in a terminal does not work in cron;
- protect a task from overlapping runs through `flock`;
- choose between cron, `at` and a systemd timer.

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

## An analogy: an alarm clock and a duty officer

Cron is an alarm clock that wakes a duty officer at the right minute and hands them a slip with a command. The officer wakes in an empty room: they have no access to your desk, your settings or your shell, only a minimal set of things. So a command that works in your terminal as usual may not be found by the officer. The alarm clock does not check whether the officer finished the previous task: if it dragged on, it wakes the next one. A systemd timer is a smarter alarm clock that knows about services, the journal and dependencies.

```mermaid
flowchart LR
    C["cron (every minute)"] --> E["minimal environment: PATH=/usr/bin:/bin"]
    E --> J["/bin/sh -c command"]
    J --> L["log or mail"]
```

## A scenario: a report that works in a terminal and is silent in cron

The script `shop-report` lies in `/usr/local/bin` and prints `report done` in a terminal. It is scheduled in two ways: by its short name and by its full path. The `PATH` that cron sees is also checked, along with two variants of a long task that works for 90 seconds but starts every minute: unprotected and under `flock -n`. The scenario runs in an Ubuntu 26.04 container with the `cron` package installed (`apt-get install -y cron`), takes two minutes and does not need systemd:

```bash
printf '#!/bin/sh\necho "report done"\n' > /usr/local/bin/shop-report; chmod +x /usr/local/bin/shop-report
printf '#!/bin/sh\necho "start $(date +%%S)" >> /lab/$1.log\nsleep 90\n' > /usr/local/bin/slow-job; chmod +x /usr/local/bin/slow-job
echo "=== interactive"; shop-report
cat > jobs.cron <<'JOBS'
* * * * * shop-report >> /lab/bare.log 2>&1
* * * * * /usr/local/bin/shop-report >> /lab/full.log 2>&1
* * * * * echo $PATH >> /lab/path.log
* * * * * /usr/local/bin/slow-job plain
* * * * * flock -n /lab/slow.lock /usr/local/bin/slow-job locked
JOBS
crontab jobs.cron; crontab -l | wc -l
cron
echo "=== wait"; sleep 125
for f in bare full path; do echo "--- $f.log"; cat /lab/$f.log | sort -u; done
for f in plain locked; do echo "--- $f.log: $(wc -l < /lab/$f.log) starts"; done
```

```text
=== interactive
report done
5
=== wait
--- bare.log
/bin/sh: 1: shop-report: not found
--- full.log
report done
--- path.log
/usr/bin:/bin
--- plain.log: 2 starts
--- locked.log: 1 starts
```

### Walkthrough

- In a terminal `shop-report` works because the shell's `PATH` contains `/usr/local/bin`. The line `crontab -l | wc -l` shows `5`: all five jobs were installed by one command `crontab jobs.cron`, and the `cron` daemon picks up the table itself.
- `bare.log` contains `/bin/sh: 1: shop-report: not found`. Cron runs the command through `/bin/sh -c` with a minimal `PATH`: `path.log` shows `/usr/bin:/bin`, and `/usr/local/bin` is not there. Without `2>&1` this error would not reach the file but go to local mail that nobody usually reads. Hence the practical rule: write full paths in cron (`full.log` contains `report done`) or set `PATH=...` in the first line of the table.
- The long task `slow-job` works for 90 seconds but starts every minute. Without protection `plain.log` got 2 starts in two minutes: the second began while the first was still working, that is the copies overlapped. Under `flock -n /lab/slow.lock` there is one start in `locked.log`: the second could not take the lock and exited at once. For backups that write the same file, overlap is dangerous.
- The schedule is checked at installation: a mistake in one field rejects the whole table, so a working table is not broken halfway.

## The schedule: fields, lists and steps

Each of the five fields accepts several notations. An asterisk means "any value", a comma lists values (`0,30` — at minutes 0 and 30), a hyphen sets a range (`9-17`), and `/` sets a step (`*/15` — every 15 units, `10-50/10` — 10, 20, 30, 40, 50). Months and weekdays can be written as names (`mon-fri`). The most common mistake when reading a schedule is mixing the field order: minute first, then hour. The entry `0 30 * * *` means "at hour 30" and is rejected, while the intended `30 0 * * *` runs the task at 00:30.

By default cron sends a job's output to the table owner's local mail. On servers without a mail system it vanishes, so output is redirected to a file (`>> /var/log/shop-report.log 2>&1`) or to the journal through `logger`. The time zone is the system one: a zone change or a clock shift moves the runs, and a job at 02:30 on the night of the shift may be skipped or run twice. For critical tasks the schedule is set in UTC.

Permissions matter too. A user table runs on behalf of its owner, and access to `crontab` can be allowed or denied with the files `/etc/cron.allow` and `/etc/cron.deny`. A script in `cron.daily` must be executable and named without a dot, otherwise `run-parts` skips it ([advanced theory](advanced.en.md)).

## How to check that a job really runs

An installed table does not guarantee that the job ran. The first check is the journal: on systemd systems cron runs are visible in `journalctl -u cron` (the service is called `cron` on Debian and Ubuntu and `crond` on Red Hat), and there is a `CMD (...)` line for every run. The second is the job's own trace: a line with the time in a log, a marker file, an exit code. For critical jobs it is convenient to write a success marker at the end and watch that it does not go stale. The third is a trial run by hand the same way cron does it: `env -i PATH=/usr/bin:/bin /bin/sh -c 'shop-report'` reproduces the cron environment and shows `not found` at once. This finds the problem in seconds, without waiting for the next minute.

## When to use what

| Task | Solution | Why |
|---|---|---|
| a periodic user job | `crontab -e` | simple, available everywhere |
| a system job on behalf of a user | `/etc/cron.d/*` | there is a user field |
| hourly, daily, weekly without exact time | `/etc/cron.daily` etc. | just a script |
| a one-off job for later | `at` | runs once |
| a journal, dependencies, resource limits are needed | a systemd timer | ([advanced theory](advanced.en.md#systemd-timers)) |
| a laptop that is sometimes off | anacron or `Persistent=true` in a timer | catches up missed runs |
| a task may drag on | `flock -n` | no overlap |

Comparison: cron is simple and available everywhere but keeps no journal, knows no dependencies and does not catch up missed runs. systemd timers give all of that but need two files (a service and a timer). In Kubernetes the same role is played by a [CronJob](../../../kubernetes/modules/12-workloads/basics.en.md), in Windows by Task Scheduler, in CI by `schedule` in a [workflow](../../../cicd/overview.en.md).

## Try it yourself

1. What does `0 9-17 * * 1-5` mean and what happens if the day of month `1` is added to the line?
2. How to fix the job `shop-report >> log 2>&1` so that it works in cron?
3. How does `flock -n` differ from `flock` without `-n`?

<details>
<summary>Answers</summary>

1. Every hour from 9 to 17 on weekdays, at the start of the hour. If both day of month and day of week are set, the job fires when either matches, that is both on the 1st and on weekdays.
2. Give the full path `/usr/local/bin/shop-report` or add `PATH=/usr/local/bin:/usr/bin:/bin` as the first line of the table: cron sees only `/usr/bin:/bin`.
3. `flock -n` exits at once if the lock is taken, while without `-n` it waits for the lock to be released, and the runs line up in a queue.

</details>

## Summary

- A cron schedule has five fields: minute, hour, day of month, month, day of week.
- Cron runs commands in a minimal environment (`PATH=/usr/bin:/bin`), so jobs use full paths and redirect output (`>> log 2>&1`).
- Cron does not protect against overlapping runs: long jobs are wrapped in `flock -n`.
- `at` runs a job once, system jobs lie in `/etc/cron.d` and `/etc/cron.daily`.
- When a journal, dependencies and catching up missed runs are needed, systemd timers are taken.

**Next:** jobs work, but sometimes the system slows down. [Module 15](../15-performance-troubleshooting/basics.en.md) teaches finding the bottleneck: processor, memory or disk.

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
