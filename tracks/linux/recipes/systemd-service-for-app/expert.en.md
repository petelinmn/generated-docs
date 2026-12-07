---
title: "A systemd service for an application: expert"
lang: en
track: linux
kind: recipe
doc: expert
slug: systemd-service-for-app
part: 2
tags: [systemd, service, deployment, journald]
versions: "Ubuntu 26.04, systemd, Python 3"
status: draft
updated: 2026-12-07
---

# A systemd service for an application: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md).

## Directive reference

| Group | Directives |
|---|---|
| Type | `Type=simple/exec/forking/oneshot/notify/dbus/idle` |
| Commands | `ExecStartPre=`, `ExecStart=`, `ExecStartPost=`, `ExecReload=`, `ExecStop=`, `ExecStopPost=` |
| Restarting | `Restart=`, `RestartSec=`, `RestartSteps=`, `WatchdogSec=`, `SuccessExitStatus=` |
| Order and dependencies | `After=`, `Before=`, `Wants=`, `Requires=`, `BindsTo=` |
| Identity | `User=`, `Group=`, `DynamicUser=`, `SupplementaryGroups=`, `AmbientCapabilities=` |
| Directories | `StateDirectory=`, `CacheDirectory=`, `LogsDirectory=`, `RuntimeDirectory=` |
| Isolation | `ProtectSystem=`, `ProtectHome=`, `PrivateTmp=`, `PrivateDevices=`, `RestrictAddressFamilies=`, `SystemCallFilter=`, `CapabilityBoundingSet=` |
| Resources | `MemoryMax=`, `CPUQuota=`, `TasksMax=`, `LimitNOFILE=` |

Rating the isolation:

```console
$ systemd-analyze verify /etc/systemd/system/hello.service; echo "exit=$?"
exit=0
$ systemd-analyze security hello --no-pager | tail -1
→ Overall exposure level for hello.service: 8.1 EXPOSED :-(
```

Even after the settings above the score is high: there is room to tighten further.

> ⚠️ Check: not all listed directives were run; the semantics follow the man pages.

## Scale and upgrades

- **Several instances:** a template unit `hello@.service` with `%i` (for example the port).
- **Without downtime:** socket activation, or two instances behind a reverse proxy restarted in turn.
- **Readiness:** `Type=notify`, where the application itself reports "ready" through `sd_notify`.
- **Rollout:** new versions in separate directories with a symlink switch; rollback switches back.

> ⚠️ Check: template units, socket activation and `Type=notify` were not checked here.

## Gotchas

- **No shell in `ExecStart`:** `|`, `>`, `&&` do not work; use `/bin/sh -c`.
- **The user's `~/.profile` and `PATH` are not read** — give full paths.
- **Buffered stdout** hides logs (`flush=True`, `PYTHONUNBUFFERED=1`).
- **An app that daemonises itself** looks finished to systemd.
- **`After=network.target` does not mean "the network is up"** — use `network-online.target` with `Wants=`.
- **`Restart=on-failure` does not restart** after exit code 0.
- **A forgotten `daemon-reload`** keeps the old file in effect.

## Alternatives

- **`systemd-run`** creates a transient unit without a file.
- **User units** (`systemctl --user`) need no root.
- **supervisord** where there is no systemd.
- **A container** when environment portability matters.

## Interview questions

<details><summary>1. How does `enable` differ from `start`?</summary>

The former sets up autostart, the latter starts now.

→ [basics](basics.en.md#a-minimal-unit)

</details>

<details><summary>2. What to do after editing a unit file?</summary>

`daemon-reload`, then `restart`.

→ [basics](basics.en.md#a-minimal-unit)

</details>

<details><summary>3. What does `Restart=on-failure` give?</summary>

A restart after a non-zero code or a signal.

→ [basics](basics.en.md#restart-after-a-failure)

</details>

<details><summary>4. Why `DynamicUser=yes`?</summary>

The service runs unprivileged without creating a user by hand.

→ [advanced](advanced.en.md#a-production-unit)

</details>

<details><summary>5. Where can it write with `ProtectSystem=strict`?</summary>

Into `StateDirectory=` and similar, or `ReadWritePaths=`.

→ [advanced](advanced.en.md#a-production-unit)

</details>

<details><summary>6. What happens on `stop`?</summary>

`SIGTERM`, a wait, then `SIGKILL`.

→ [advanced](advanced.en.md#graceful-shutdown)

</details>

<details><summary>7. What limits endless restarts?</summary>

`StartLimitIntervalSec` and `StartLimitBurst`.

→ [advanced](advanced.en.md#when-it-does-not-start)

</details>

<details><summary>8. Why does a pipeline fail in `ExecStart`?</summary>

The command runs without a shell.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>9. Why is the app's output missing from the journal?</summary>

The output is buffered.

→ [expert](expert.en.md#gotchas)

</details>

<details><summary>10. What does `Type=notify` give?</summary>

Dependants start after the readiness message.

→ [expert](expert.en.md#scale-and-upgrades)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [11 · systemd](../../modules/11-systemd/overview.en.md)
- [08 · Users and groups](../../modules/08-users-and-groups/overview.en.md)
- [16 · Security](../../modules/16-security/overview.en.md)

## Sources

- [systemd.service(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.service.html)
- [systemd.exec(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.exec.html)
- [systemd.unit(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.unit.html)
- [systemd.resource-control(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.resource-control.html)
