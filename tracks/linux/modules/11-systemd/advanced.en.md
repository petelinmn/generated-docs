---
title: "systemd: advanced"
lang: en
track: linux
kind: module
doc: advanced
slug: 11-systemd
part: 2
tags: [linux,systemd,systemctl,journalctl,unit-file,systemd-timer,service]
versions: "Ubuntu 26.04 LTS, systemd 259"
status: draft
updated: 2026-12-28
---

# systemd: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basics](basics.en.md). The output is from real runs in the same environment.

## Restart on failure

```console
$ pid=$(systemctl show -p MainPID --value hello); kill -9 $pid; sleep 2.5; systemctl show hello -p NRestarts -p ActiveState
ActiveState=active
NRestarts=1
$ journalctl -u hello --no-pager -o cat | tail -4
hello.service: Failed with result 'signal'.
hello.service: Scheduled restart job, restart counter is at 1.
Started hello.service - Hello demo service.
hello-app started, GREETING=hi
```

`Restart=on-failure` fired after `SIGKILL`: systemd recorded the reason (`signal`) and after `RestartSec` brought up a new process. A normal `systemctl stop` or an exit with code 0 does not cause a restart.

| `Restart=` | When to restart |
|---|---|
| `no` (default) | never |
| `on-failure` | non-zero code, signal, timeout, watchdog |
| `on-abnormal` | signal, timeout, watchdog (but not a non-zero code) |
| `always` | always, including code 0 |

## A failed service

```console
$ systemctl start broken; systemctl is-failed broken; systemctl --failed --no-legend --plain | grep broken
failed
broken.service               loaded failed failed broken.service
$ systemctl status broken --no-pager | grep -E "Active|Process"
     Active: failed (Result: exit-code) since <t>; 483ms ago
    Process: 224 ExecStart=/bin/false (code=exited, status=1/FAILURE)
$ systemctl reset-failed broken; systemctl is-failed broken
inactive
```

`systemctl --failed` is the first look when there are problems; `reset-failed` clears the state after a fix.

## A drop-in: change without editing the original

```console
$ mkdir -p /etc/systemd/system/hello.service.d
$ printf '[Service]\nEnvironment=GREETING=override\n' > /etc/systemd/system/hello.service.d/override.conf
$ systemctl daemon-reload; systemctl restart hello; journalctl -u hello --no-pager -o cat | tail -1
hello-app started, GREETING=override
$ systemctl cat hello --no-pager | grep -E "^#|GREETING"
# /etc/systemd/system/hello.service
Environment=GREETING=hi
# /etc/systemd/system/hello.service.d/override.conf
Environment=GREETING=override
```

`systemctl cat` shows the resulting set of files. Interactively `systemctl edit hello` does the same. This is also how units from packages (`/usr/lib/systemd/system/`) are overridden without touching their files.

## Timers

`/etc/systemd/system/tick.service` and `tick.timer`:

```ini
[Unit]
Description=Tick
[Service]
Type=oneshot
ExecStart=/bin/sh -c 'echo tick at $(date +%%s)'
```

```ini
[Unit]
Description=Tick every 2 seconds
[Timer]
OnActiveSec=1
OnUnitActiveSec=2
AccuracySec=100ms
[Install]
WantedBy=timers.target
```

```console
$ systemctl start tick.timer; sleep 5.5; journalctl -u tick --no-pager -o cat | head -6
Starting tick.service - Tick...
tick at <ts>
tick.service: Deactivated successfully.
Finished tick.service - Tick.
Starting tick.service - Tick...
tick at <ts>
$ journalctl -u tick --no-pager -o cat | grep -c "^tick at"
3
```

- A timer starts the service of the same name (`tick.timer` → `tick.service`).
- `OnActiveSec`/`OnUnitActiveSec` are relative time, `OnCalendar` is calendar time.
- `%` is a special character in a unit file, hence `date +%%s`.

```console
$ systemd-analyze calendar "Mon..Fri 09:00" --iterations=2
Normalized form: Mon..Fri *-*-* 09:00:00
    Next elapse: <date>
$ systemd-analyze calendar daily | grep Normalized
Normalized form: *-*-* 00:00:00
$ systemd-analyze calendar "*-*-* *:00/15:00" | grep Normalized
Normalized form: *-*-* *:00/15:00
```

`systemd-analyze calendar` checks an expression before you enable it. The list of timers is `systemctl list-timers`.

## One-off tasks: systemd-run

```console
$ systemd-run --unit=learn-once --wait --quiet /bin/sh -c "echo transient; exit 3"; echo exit=$?
exit=3
$ journalctl -u learn-once --no-pager -o cat | head -1
Started learn-once.service - [systemd-run] /bin/sh -c "echo transient; exit 3".
```

A transient unit gets a journal and resource accounting; with `--wait` it returns the command's exit code.

## Best practices

- Your units go to `/etc/systemd/system/`, changes to packaged ones go through drop-ins.
- `User=` and security restrictions (`NoNewPrivileges=`, `ProtectSystem=`, see the [expert theory](expert.en.md#reference)).
- `Restart=on-failure` with a reasonable `RestartSec`.
- Logs to stdout/stderr, read them with `journalctl -u`.
- Check files with `systemd-analyze verify`, schedules with `systemd-analyze calendar`.

## Common mistakes

- ❌ `Restart=always` for one-off tasks → ✅ `Type=oneshot` without restart.
- ❌ Editing files in `/usr/lib/systemd/system/` → ✅ a drop-in in `/etc`.
- ❌ Forgetting `%%` in `ExecStart` → ✅ escape `%`.
- ❌ Expecting `stop` to trigger a restart → ✅ only failures restart (per `Restart=`).

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md)

## Sources

- [systemd.service(5): Restart=](https://www.freedesktop.org/software/systemd/man/latest/systemd.service.html#Restart=)
- [systemd.timer(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.timer.html)
- [systemd.time(7): calendar events](https://www.freedesktop.org/software/systemd/man/latest/systemd.time.html)
- [systemd-run(1)](https://www.freedesktop.org/software/systemd/man/latest/systemd-run.html)
- [systemd-analyze(1)](https://www.freedesktop.org/software/systemd/man/latest/systemd-analyze.html)
