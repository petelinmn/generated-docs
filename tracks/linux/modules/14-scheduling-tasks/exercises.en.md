---
title: "Exercises: Scheduling tasks"
lang: en
track: linux
kind: module
doc: exercises
slug: 14-scheduling-tasks
part: 3
tags: [cron, systemd-timers, at, scheduling]
versions: "Ubuntu 26.04, systemd"
status: draft
updated: 2026-12-07
---

# Exercises: Scheduling tasks

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. A weekday schedule

**Task:** write a crontab line: script `/opt/report.sh` at 09:15 on weekdays.

**Expected result:** one line of six parts.

<details><summary>Hint</summary>

weekdays are 1-5.

</details>

<details><summary>Solution</summary>

```console
$ echo '15 9 * * 1-5 /opt/report.sh' | crontab -
$ crontab -l
15 9 * * 1-5 /opt/report.sh
$ crontab -r
```

</details>

## 2. Catching up

**Task:** write a `[Timer]` section for a daily run that catches up missed ones.

**Expected result:** two directives.

<details><summary>Hint</summary>

`OnCalendar` and `Persistent`.

</details>

<details><summary>Solution</summary>

```console
$ printf '%s\n' '[Timer]' 'OnCalendar=daily' 'Persistent=true' '[Install]' 'WantedBy=timers.target' > /etc/systemd/system/daily.timer
$ printf '%s\n' '[Service]' 'Type=oneshot' 'ExecStart=/bin/true' > /etc/systemd/system/daily.service
$ systemctl daemon-reload
$ systemctl enable --now daily.timer 2>/dev/null
$ systemctl show daily.timer -p Persistent -p ActiveState
ActiveState=active
Persistent=yes
```

</details>

## 3. A single instance

**Task:** run a command so that a second run does not wait and returns code 1.

**Expected result:** the second returns 1.

<details><summary>Hint</summary>

`flock -n <file> <command>`.

</details>

<details><summary>Solution</summary>

```console
$ flock -n /lab/x.lock sleep 3 & sleep 1; flock -n /lab/x.lock true; echo "exit=$?"; wait
exit=1
```

</details>
