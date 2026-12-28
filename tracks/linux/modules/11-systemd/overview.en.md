---
title: "systemd and the journal"
lang: en
track: linux
kind: module
doc: overview
slug: 11-systemd
part: 2
levels: [1, 2, 3, 4]
tags: [linux,systemd,systemctl,journalctl,unit-file,systemd-timer,service]
versions: "Ubuntu 26.04 LTS, systemd 259"
status: draft
updated: 2026-12-28
---

# systemd and the journal

🌐 [Русский](overview.ru.md) · **English**

> systemd starts the system and services, restarts crashed ones, collects their logs and runs scheduled tasks.

## In short

**systemd** is PID 1 in most distributions. Everything it manages is described by **units**: `.service` — a service, `.timer` — a schedule, `.target` — a group of units, `.mount`, `.socket` and others. It is commanded with `systemctl`, and logs are read with `journalctl`.

## Key ideas

- **A unit file** is an INI file with `[Unit]`, `[Service]`, `[Install]` sections; your own units live in `/etc/systemd/system/`.
- **`start`/`stop`** act now, **`enable`/`disable`** act on boot (a symlink in `*.wants/`).
- **`daemon-reload`** is needed after editing files.
- **`Restart=on-failure`** restarts a service on failure.
- **A drop-in** (`name.service.d/*.conf`) changes a unit without editing the original.
- **The journal** (`journalctl -u name`) keeps services' stdout/stderr and systemd's messages.
- **Timers** replace cron: `OnCalendar=`, `OnUnitActiveSec=`.

## Minimal example

```console
$ systemctl start hello; systemctl is-active hello
active
$ journalctl -u hello --no-pager -o cat
Started hello.service - Hello demo service.
hello-app started, GREETING=hi
```

Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Task | Solution |
|---|---|
| A long-running service on a server | a `.service` with `Restart=` |
| A periodic task | a `.timer` (or cron, see module 14) |
| A one-off supervised run | `systemd-run` |
| An application in a container | no systemd inside: Docker or Kubernetes manages the process |

- ❌ Do not start services with `nohup … &` from `rc.local`: you lose restarts, logs and dependencies.

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | a service unit file, `systemctl`, `journalctl` |
| [2. Advanced theory](advanced.en.md) | restart, drop-ins, timers, `systemd-analyze` |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn linux 11-systemd level 5` |
| 6. Tests | not created yet — `/learn linux 11-systemd level 6` |

## Related materials

- Before: [06 · Processes and signals](../06-processes/overview.en.md), [08 · Users and groups](../08-users-and-groups/overview.en.md), [09 · Bash scripting](../09-bash-scripting/overview.en.md)
- Next: [12 · SSH](../12-ssh/overview.en.md)
- Analogues: [Docker: restart policies](../../../docker/modules/10-runtime-configuration/overview.en.md), [Kubernetes: Deployments](../../../kubernetes/modules/05-deployments/overview.en.md)
- [14 · Scheduling tasks](../../modules/14-scheduling-tasks/overview.en.md)
- [17 · Namespaces and cgroups](../../modules/17-namespaces-and-cgroups/overview.en.md)
- [18 · Boot and kernel](../../modules/18-boot-and-kernel/overview.en.md)
- [Recipe: a systemd service for an application](../../recipes/systemd-service-for-app/overview.en.md)
- [Recipe: Nginx as a reverse proxy](../../recipes/nginx-reverse-proxy/overview.en.md)
- [Tool: nginx](../../tools/nginx/overview.en.md)
- [Tool: Ansible](../../tools/ansible/overview.en.md)
