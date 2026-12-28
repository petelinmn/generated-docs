---
title: "Scheduling tasks: advanced"
lang: en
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

# Scheduling tasks: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basics](basics.en.md). Ubuntu 26.04 in a container with systemd.

## The cron environment

A job gets a different environment from your interactive shell:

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

`~/.bashrc` and `~/.profile` are not read, and the shell is `/bin/sh`. Here `PATH` came from `/etc/environment`; per crontab(5), without that it may be just `/usr/bin:/bin`. So a command that works in a terminal may fail to find a program. Remedies: full paths, `PATH=` at the top of the crontab, a wrapper script.

## The percent sign

In a crontab an unescaped `%` means the end of the command (the rest goes to its stdin). The first line below is cut to `date +`, the second is correct:

```console
$ printf '%s\n' '* * * * * date +%H > /lab/a.txt' '* * * * * date +\%H > /lab/b.txt' | crontab -
$ sleep 65
$ wc -c /lab/a.txt /lab/b.txt
wc: /lab/a.txt: No such file or directory
3 /lab/b.txt
3 total
$ crontab -r
```

The file `a.txt` never appeared: the redirection ended up in the cut-off part. `b.txt` holds the hour. Escape `\%` or move the logic into a script.

## systemd timers

A timer starts the service of the same name:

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

Runs count from the moment the timer is activated and from the previous service start. Logs are in the journal:

```console
$ journalctl -u report.service -o cat --no-pager | grep -E 'Finished|Started' | head -2
Finished report.service - Write a report line.
Finished report.service - Write a report line.
$ systemctl status report.service --no-pager | grep -E 'Active:|Loaded:' | sed 's/since .*//; s/; .*)/)/'
     Loaded: loaded (/etc/systemd/system/report.service)
     Active: inactive (dead) 
```

Calendar expressions can be checked without running anything:

```console
$ systemd-analyze calendar 'Mon..Fri *-*-* 09:30' | grep -E 'Original|Normalized'
  Original form: Mon..Fri *-*-* 09:30
Normalized form: Mon..Fri *-*-* 09:30:00
$ systemd-analyze calendar daily | grep Normalized
Normalized form: *-*-* 00:00:00
$ systemd-analyze calendar '*:0/15' | grep Normalized
Normalized form: *-*-* *:00/15:00
```

## Preventing overlaps

cron starts a job again even if the previous run has not finished. `flock -n` takes a lock or exits at once:

```console
$ printf '%s\n' '#!/bin/sh' 'exec 9>/lab/job.lock' 'flock -n 9 || { echo "already running"; exit 0; }' 'sleep 3; echo done' > /lab/job.sh
$ chmod +x /lab/job.sh
$ /lab/job.sh & sleep 1; /lab/job.sh; wait
already running
done
```

A systemd timer does not start an already active service again.

## Common mistakes

- **Job output is lost** or goes to mail: redirect it to a file or use `logger`.
- **Relative paths:** the working directory is the home directory.
- **A missing newline** at the end of a `cron.d` file.
- **File names with a dot in `cron.daily`:** `run-parts` skips them.
- **Expecting cron to catch up missed runs:** plain cron does not.

> ⚠️ Check: the behaviour of `run-parts` with dots in names, the newline in `cron.d` and mailing of output — see the documentation; not reproduced here.

## Related materials

- [Expert theory](expert.en.md)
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
