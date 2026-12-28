---
title: "Scheduling tasks"
lang: en
track: linux
kind: module
doc: overview
slug: 14-scheduling-tasks
part: 3
levels: [1, 2, 3, 4]
tags: [cron, systemd-timers, at, scheduling]
versions: "Ubuntu 26.04, systemd"
status: draft
updated: 2026-12-28
---

# Scheduling tasks

🌐 [Русский](overview.ru.md) · **English**

> Module: running tasks on a schedule and once — cron, `at` and systemd timers.

## In short

For repeating tasks Linux has **cron**: a daemon reads schedule tables (crontabs) and runs commands by the minute. For a one-off deferred run there is **at**. On systems with systemd the alternative is **timers** (`.timer`) that start ordinary services: with logs in the journal, dependencies and limits. The main cron traps are a stripped environment, the special meaning of `%` and silently lost output. Verified on Ubuntu 26.04.

## Key ideas

- A cron schedule has five fields: minute, hour, day of month, month, day of week.
- `crontab -e/-l/-r` manages a user's table; system jobs live in `/etc/crontab` and `/etc/cron.d` (which have a user field).
- The cron environment is not your shell's environment; write full paths.
- A systemd timer = `.timer` + `.service`; `OnCalendar` for schedules, `On*Sec` for intervals.
- `Persistent=true` catches up a missed timer run.
- `flock` protects against overlapping runs.

## Minimal example

```console
$ echo '* * * * * date +\%H:\%M >> /lab/tick.log' | crontab -
$ crontab -l
* * * * * date +\%H:\%M >> /lab/tick.log
$ sleep 125
$ wc -l < /lab/tick.log
2
```

## When to use and when not

| Task | Tool |
|---|---|
| A simple schedule on any Unix | cron |
| Logs, dependencies, resource limits needed | a systemd timer |
| Once, "in an hour" | `at` |
| A schedule in Kubernetes | CronJob |

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | cron and crontab, the schedule format, at |
| [2. Advanced theory](advanced.en.md) | systemd timers, the cron environment, locking, missed runs |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn linux 14-scheduling-tasks level 5` |
| 6. Tests | not created yet — `/learn linux 14-scheduling-tasks level 6` |

## Related materials

- [11 · systemd](../../modules/11-systemd/overview.en.md)
- [09 · Bash scripting](../../modules/09-bash-scripting/overview.en.md)
- [Kubernetes: backups with a CronJob](../../../kubernetes/recipes/cronjob-backup/overview.en.md)
- [Recipe: a backup script](../../recipes/backup-script/overview.en.md)
