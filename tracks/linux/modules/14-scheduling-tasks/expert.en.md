---
title: "Scheduling tasks: expert"
lang: en
track: linux
kind: module
doc: expert
slug: 14-scheduling-tasks
part: 3
tags: [cron, systemd-timers, at, scheduling]
versions: "Ubuntu 26.04, systemd"
status: draft
updated: 2026-12-07
---

# Scheduling tasks: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

## cron reference

| Element | Purpose |
|---|---|
| `*`, `a-b`, `a,b`, `*/n` | any, range, list, step |
| `jan`–`dec`, `mon`–`sun` | month and day names |
| `@reboot`, `@yearly`, `@monthly`, `@weekly`, `@daily`, `@hourly` | shortcuts |
| `MAILTO`, `SHELL`, `PATH`, `CRON_TZ` | variables in a crontab |
| `/var/spool/cron/crontabs/` | user tables (Debian/Ubuntu) |
| `/etc/cron.allow`, `/etc/cron.deny` | who may use crontab |
| `anacron` | runs daily tasks on machines that are not always on |

## Timer reference

| `[Timer]` directive | Meaning |
|---|---|
| `OnCalendar=` | a calendar schedule |
| `OnBootSec=`, `OnStartupSec=` | after boot, after the manager starts |
| `OnActiveSec=`, `OnUnitActiveSec=`, `OnUnitInactiveSec=` | relative to the timer's and the service's activation |
| `AccuracySec=` | the tolerance for coalescing wake-ups (1 min by default) |
| `RandomizedDelaySec=` | a random offset |
| `Persistent=` | run a missed `OnCalendar` after power-on |
| `Unit=` | which unit to start (the same-named `.service` by default) |

> ⚠️ Check: `Persistent=`, `RandomizedDelaySec=`, `anacron` and the allow/deny files are described from the man pages and were not run here.

## Internals

The cron daemon looks through the tables once a minute and runs matching lines via `/bin/sh` as their owner. It keeps no run history, so it does not know about missed runs. A systemd timer is a unit that computes the next trigger time and activates the target unit; everything else (environment, cgroup, limits, logs) comes from the service.

## Gotchas

- **Day of month and day of week are OR-ed.** `0 0 13 * 5` is every 13th **and** every Friday.
- **`*/40` in minutes** means 0 and 40, not "every 40 minutes".
- **A daylight-saving switch** may skip or repeat a run.
- **`crontab -r` sits next to `-e` on the keyboard.**
- **The default `AccuracySec`** can shift a frequent timer by almost a minute.

> ⚠️ Check: behaviour at daylight-saving switches depends on the cron implementation; not checked.

## Trade-offs

- **cron:** one line, available everywhere; but no logs, dependencies or catch-up.
- **systemd timers:** more files, but a journal, `systemctl status`, limits and `Persistent`.
- **Application schedulers and orchestrators** (Kubernetes CronJob, Airflow): distribution and retries, but more complex.

## Interview questions

<details><summary>1. What does a cron schedule consist of?</summary>

Minute, hour, day of month, month, day of week.

→ [basics](basics.en.md#the-schedule-format)

</details>

<details><summary>2. When does `0 0 13 * 5` fire?</summary>

On every 13th and every Friday: the day fields are OR-ed.

→ [basics](basics.en.md#the-schedule-format)

</details>

<details><summary>3. How does `/etc/crontab` differ from a user table?</summary>

It has a user field.

→ [basics](basics.en.md#system-jobs)

</details>

<details><summary>4. How to run a command once later?</summary>

`at now + 1 hour`.

→ [basics](basics.en.md#one-off-runs-with-at)

</details>

<details><summary>5. Why does a script work in a terminal but not in cron?</summary>

A different environment (profiles are not read, `PATH` may differ) and another directory.

→ [advanced](advanced.en.md#the-cron-environment)

</details>

<details><summary>6. What does `%` do in a crontab line?</summary>

It ends the command; the rest goes to stdin. Escape it as `\%`.

→ [advanced](advanced.en.md#the-percent-sign)

</details>

<details><summary>7. What does a systemd timer consist of?</summary>

A `.timer` and the `.service` it starts.

→ [advanced](advanced.en.md#systemd-timers)

</details>

<details><summary>8. How to stop a job from running twice?</summary>

`flock -n`; a systemd timer does not restart an active service.

→ [advanced](advanced.en.md#preventing-overlaps)

</details>

<details><summary>9. What does `Persistent=true` do?</summary>

It runs a missed calendar job after the machine is powered on.

→ [expert](expert.en.md#timer-reference)

</details>

<details><summary>10. Does cron catch up missed runs?</summary>

No: it keeps no history.

→ [expert](expert.en.md#internals)

</details>

<details><summary>11. What does `*/40` in the minute field mean?</summary>

Minutes 0 and 40 of every hour.

→ [expert](expert.en.md#gotchas)

</details>


## Related materials

- [Quiz](quiz.en.md)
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
