---
title: "Practicum: scheduled tasks"
lang: en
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

# Practicum: scheduled tasks

🌐 [Русский](practice.ru.md) · **English**

crontab, the system cron directories, a one-off `at` task, the environment of jobs and protection against overlapping runs. The waiting is real: about three and a half minutes. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

Everything runs in a disposable container without extra privileges: your system is not changed, and `exit` removes the container with everything in it. The first command is typed on your machine (Docker is required), the rest inside the container, as `root`.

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

## Part 1. Syntax and the system schedules

Five fields: minute, hour, day of month, month, day of week.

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

## Part 2. Jobs and their environment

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

## Part 3. A one-off at task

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

## Part 4. The results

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

**Check:** `plain.log` has more starts than `locked.log`: `flock -n` skips a run while the previous one is still going.

## Cleaning up

```bash
exit      # the container was started with --rm, so it is deleted
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
