---
title: "A systemd service for an application"
lang: en
track: linux
kind: recipe
doc: overview
slug: systemd-service-for-app
part: 2
levels: [1, 2, 3, 4]
tags: [systemd, service, deployment, journald]
versions: "Ubuntu 26.04, systemd, Python 3"
status: draft
updated: 2026-12-07
---

# A systemd service for an application

🌐 [Русский](overview.ru.md) · **English**

> Recipe: turn a program into a service that starts at boot, restarts after a failure and logs to the journal.

## In short

For an application to run on a server without an open terminal it is described by a systemd unit file. `ExecStart`, `Restart` and `WantedBy` are enough. The service is then brought to production: a dedicated unprivileged user (`DynamicUser`), settings from an `EnvironmentFile`, file system isolation, resource limits and a proper reaction to `SIGTERM`.

## Key ideas

- The application runs in the foreground and writes to stdout; systemd does the daemonising.
- `enable` means start at boot, `start` means now.
- After editing a unit file run `daemon-reload`.
- `Restart=on-failure` survives crashes, `StartLimit*` stops an endless loop.
- Secrets and settings live outside the unit file.
- Changes to a packaged unit go through a drop-in.

## Minimal example

`/etc/systemd/system/hello.service`:

```ini
[Unit]
Description=Hello app
After=network.target

[Service]
ExecStart=/usr/bin/python3 /opt/hello/app.py
Restart=on-failure

[Install]
WantedBy=multi-user.target
```

```console
$ systemctl daemon-reload
$ systemctl enable --now hello.service 2>&1 | sed 's/→.*/→ …/'
Created symlink '/etc/systemd/system/multi-user.target.wants/hello.service' → …
$ sleep 1
$ systemctl is-active hello; systemctl is-enabled hello
active
enabled
$ curl -s 127.0.0.1:8000
hello
$ journalctl -u hello -o cat --no-pager | tail -3
Started hello.service - Hello app.
listening on 8000
request "GET / HTTP/1.1" 200 -
```

## When to use and when not

| Situation | Solution |
|---|---|
| One application on a VM | a systemd service |
| A periodic task | service + timer |
| Many services on several machines | an orchestrator (Kubernetes) |
| The app is already a container | Compose or Quadlet |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | a minimal unit, autostart, restart, logs |
| [2. Advanced theory](advanced.en.md) | a dedicated user, configuration, sandboxing, graceful shutdown |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn linux systemd-service-for-app level 5` |
| 6. Tests | not created yet — `/learn linux systemd-service-for-app level 6` |

## Related materials

- [11 · systemd](../../modules/11-systemd/overview.en.md)
- [08 · Users and groups](../../modules/08-users-and-groups/overview.en.md)
- [16 · Security](../../modules/16-security/overview.en.md)
