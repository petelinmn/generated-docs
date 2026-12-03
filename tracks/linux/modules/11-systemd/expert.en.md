---
title: "systemd: expert"
lang: en
track: linux
kind: module
doc: expert
slug: 11-systemd
part: 2
tags: [linux,systemd,systemctl,journalctl,unit-file,systemd-timer,service]
versions: "Ubuntu 26.04 LTS, systemd 259"
status: draft
updated: 2026-12-03
---

# systemd: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). Version: systemd 259 (Ubuntu 26.04).

## Reference

### Unit types

| Type | Purpose |
|---|---|
| `.service` | a service |
| `.timer` | a schedule for a service |
| `.target` | a synchronization point, a group of units (`multi-user.target`) |
| `.socket` | start a service on an incoming connection |
| `.mount`, `.automount` | mount points |
| `.path` | start on a file change |
| `.slice`, `.scope` | grouping processes by cgroup |

### `[Service]`

| Key | Meaning |
|---|---|
| `Type=simple/exec/forking/oneshot/notify` | how readiness is determined |
| `ExecStart`, `ExecStartPre`, `ExecReload`, `ExecStop` | commands |
| `User`, `Group`, `WorkingDirectory` | identity and directory |
| `Environment`, `EnvironmentFile` | variables |
| `Restart`, `RestartSec`, `StartLimitBurst`, `StartLimitIntervalSec` | restart and its limits |
| `TimeoutStartSec`, `TimeoutStopSec`, `KillSignal` | timeouts and the stop signal (default `SIGTERM`, 90 s) |
| `NoNewPrivileges`, `ProtectSystem`, `ProtectHome`, `PrivateTmp` | isolation |
| `MemoryMax`, `CPUQuota` | resources (cgroup) |

### `[Unit]` and `[Install]`

| Key | Meaning |
|---|---|
| `After`, `Before` | ordering only |
| `Wants`, `Requires`, `BindsTo` | a dependency (soft, hard, bound) |
| `WantedBy`, `RequiredBy` | where to attach on `enable` |

### `[Timer]`

| Key | Meaning |
|---|---|
| `OnCalendar` | calendar (`daily`, `Mon..Fri 09:00`) |
| `OnBootSec`, `OnActiveSec`, `OnUnitActiveSec` | relative time |
| `Persistent=true` | run a missed start after the machine is switched on |
| `RandomizedDelaySec`, `AccuracySec` | spread and accuracy |

### Commands

| Command | Purpose |
|---|---|
| `systemctl start/stop/restart/reload` | control |
| `systemctl enable/disable [--now]`, `mask/unmask` | autostart, forbid |
| `systemctl status/show -p/cat/is-active/is-enabled/is-failed` | state |
| `systemctl --failed`, `list-units`, `list-timers`, `reset-failed` | overview |
| `systemctl edit`, `daemon-reload` | changes |
| `journalctl -u -f -n -p --since -b -o` | journal |
| `systemd-analyze verify/calendar/blame/security` | analysis |
| `systemd-run [--unit] [--wait]` | transient units |

## Internals

- **PID 1:** systemd builds a dependency graph of units and starts them in parallel; `After=` sets the order, `Wants=`/`Requires=` what to pull in.
- **cgroups:** each service lives in its own cgroup, so systemd stops all its processes, not only the main one.
- **The journal** (`systemd-journald`) collects services' stdout/stderr, kernel messages and syslog into a binary indexed format.
- **Stopping:** `KillSignal` (default 15 = `SIGTERM`), after `TimeoutStopSec` (90 s) — `SIGKILL`.
- **Directory priority:** `/etc/systemd/system` > `/run/systemd/system` > `/usr/lib/systemd/system`.

## Gotchas

### `mask` does not work for a unit in `/etc`

```console
$ systemctl mask broken
Failed to mask unit: File '/etc/systemd/system/broken.service' already exists
$ systemctl mask cron && systemctl start cron; echo exit=$?
Created symlink '/etc/systemd/system/cron.service' → '/dev/null'.
Failed to start cron.service: Unit cron.service is masked.
exit=1
```

A mask is a symlink to `/dev/null` in `/etc/systemd/system`, so a unit whose file already lives there cannot be masked. For the packaged `cron` it worked.

### `verify` warns but returns 0

```console
$ systemd-analyze verify /tmp/bad.service; echo exit=$?
/tmp/bad.service:3: Failed to parse Restart=sometimes, ignoring: Invalid argument
exit=0
```

The invalid setting is ignored and the unit loads with the default. Read the output.

### `is-active` and `is-enabled` codes

`systemctl is-active` returned 3 for a stopped service, `is-enabled` returned 1 for a disabled one. In scripts check the code, not the text.

### `stop` versus `kill`

```console
$ systemctl kill -s TERM hello; sleep 0.5; systemctl is-active hello
inactive
```

`systemctl kill` sends a signal to all processes of the service. The application exited with code 0 through its handler, so `on-failure` did not restart it.

### `%` and specifiers

`ExecStart=/bin/sh -c 'echo $(date +%s)'` substitutes a systemd specifier for `%s` — the user's shell (in a check `echo spec=%s` gave `spec=/bin/bash`, while `%%s` gave a literal `%s`), not the `date` format. A literal is `%%`.

### Stop defaults

```console
$ systemctl show hello -p Restart -p KillSignal -p TimeoutStopUSec
Restart=on-failure
TimeoutStopUSec=1min 30s
KillSignal=15
```

If the application ignores `SIGTERM`, `stop` will wait 90 seconds.

## Trade-offs and alternatives

- **Timers or cron:** timers are richer (journal, dependencies, `Persistent=`), cron is simpler and familiar.
- **systemd or supervisord/runit:** systemd is already in the system; others are for containers and minimal systems.
- **A service on the host or a container:** a container packages dependencies; orchestrators take over restarts.
- **The journal or log files:** the journal is indexed and centralized; for long-term storage ship logs to an external system.

## Interview questions

<details><summary>1. How does `start` differ from `enable`?</summary>

`start` starts now, `enable` creates a symlink in `*.wants/` to start on boot; `enable --now` does both.

→ [Basics](basics.en.md#boot-start-enable)

</details>

<details><summary>2. Why `daemon-reload`?</summary>

systemd caches units; after editing files they must be re-read.

→ [Basics](basics.en.md#common-beginner-mistakes)

</details>

<details><summary>3. Where do your own units live, and where do packaged ones?</summary>

Yours and overrides — `/etc/systemd/system/`, packaged — `/usr/lib/systemd/system/`; `/etc` takes priority.

→ [Expert](expert.en.md#reference)

</details>

<details><summary>4. What is a drop-in?</summary>

A file `name.service.d/*.conf` that extends or overrides a unit's settings without editing the original.

→ [Advanced](advanced.en.md#a-drop-in-change-without-editing-the-original)

</details>

<details><summary>5. How does `Restart=on-failure` differ from `always`?</summary>

`on-failure` — on a non-zero code, signal, timeout; `always` — also on code 0.

→ [Advanced](advanced.en.md#restart-on-failure)

</details>

<details><summary>6. Will `on-failure` restart a service after `systemctl stop`?</summary>

No: a manual stop is not a failure.

→ [Advanced](advanced.en.md#restart-on-failure)

</details>

<details><summary>7. How to see a service's logs for the last 10 minutes?</summary>

`journalctl -u name --since "10 min ago"`.

→ [Basics](basics.en.md#the-journal)

</details>

<details><summary>8. How to find all failed units?</summary>

`systemctl --failed`; reset with `systemctl reset-failed`.

→ [Advanced](advanced.en.md#a-failed-service)

</details>

<details><summary>9. How is a systemd timer better than cron?</summary>

Logs in the journal, dependencies, `Persistent=` for missed runs, checking with `systemd-analyze calendar`, resource accounting.

→ [Advanced](advanced.en.md#timers)

</details>

<details><summary>10. What do the types `simple`, `forking`, `oneshot`, `notify` mean?</summary>

`simple` — the main process from `ExecStart`; `forking` — the process goes to the background, systemd tracks the child; `oneshot` — a one-off task; `notify` — the service reports readiness itself.

→ [Expert](expert.en.md#reference)

</details>

<details><summary>11. Why must `%` be doubled in `ExecStart`?</summary>

`%` is a systemd specifier (`%n`, `%i`…); a literal is written as `%%`.

→ [Advanced](advanced.en.md#timers)

</details>

<details><summary>12. How does `mask` differ from `disable`?</summary>

`disable` removes autostart, `mask` makes the unit impossible to start at all (a symlink to `/dev/null`).

→ [Expert](expert.en.md#gotchas)

</details>

<details><summary>13. What code does `systemctl is-active` return for a stopped service?</summary>

3 (`inactive`); handy in scripts.

→ [Expert](expert.en.md#gotchas)

</details>

<details><summary>14. Does `systemd-analyze verify` catch an invalid `Restart=` value?</summary>

It prints a warning, but in our run returned code 0 — look at the output, not just the code.

→ [Expert](expert.en.md#gotchas)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)
- Analogues: [Docker: runtime configuration](../../../docker/modules/10-runtime-configuration/overview.en.md)

## Sources

- [systemd.unit(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.unit.html)
- [systemd.exec(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.exec.html)
- [systemd.kill(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.kill.html)
- [systemd.timer(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.timer.html)
- [systemd-journald.service(8)](https://www.freedesktop.org/software/systemd/man/latest/systemd-journald.service.html)
