---
title: "systemd: basics"
lang: en
track: linux
kind: module
doc: basics
slug: 11-systemd
part: 2
tags: [linux,systemd,systemctl,journalctl,unit-file,systemd-timer,service]
versions: "Ubuntu 26.04 LTS, systemd 259"
status: draft
updated: 2026-12-03
---

# systemd: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [processes](../06-processes/basics.en.md) and [users](../08-users-and-groups/basics.en.md). The output was obtained in a container with real systemd 259 (Ubuntu 26.04). An ordinary container does not run systemd, so the environment was built like this:

```dockerfile
FROM ubuntu:26.04
ENV DEBIAN_FRONTEND=noninteractive
RUN apt-get update && apt-get install -y --no-install-recommends systemd systemd-sysv dbus procps cron at && rm -rf /var/lib/apt/lists/*
STOPSIGNAL SIGRTMIN+3
CMD ["/sbin/init"]
```

```bash
docker build -t learn/systemd:1 .
docker run -d --name learn-sysd --privileged --cgroupns=host -v /sys/fs/cgroup:/sys/fs/cgroup:rw --tmpfs /run --tmpfs /run/lock learn/systemd:1
docker exec -it learn-sysd bash
```

> ⚠️ `--privileged` and mounting cgroups are acceptable only in a disposable learning environment. Removal: `docker rm -f learn-sysd`. On a regular machine with systemd (a VM, WSL with systemd enabled) no container is needed.

## A service: the application and the unit file

The application `/usr/local/bin/hello-app` (mode `755`) and the system user `hello` (`useradd -r -s /usr/sbin/nologin hello`):

```bash
#!/usr/bin/env bash
echo "hello-app started, GREETING=${GREETING:-none}"
trap 'echo "got SIGTERM, bye"; exit 0' TERM
while true; do sleep 1; done
```

The file `/etc/systemd/system/hello.service`:

```ini
[Unit]
Description=Hello demo service
After=network.target

[Service]
Type=simple
User=hello
Environment=GREETING=hi
ExecStart=/usr/local/bin/hello-app
Restart=on-failure
RestartSec=1

[Install]
WantedBy=multi-user.target
```

| Section | Key | Meaning |
|---|---|---|
| `[Unit]` | `Description`, `After` | description; start order (after the network) |
| `[Service]` | `Type=simple` | the main process is the one in `ExecStart` |
| | `User`, `Environment` | as whom and with which variables |
| | `Restart`, `RestartSec` | restart on failure after 1 s |
| `[Install]` | `WantedBy` | which target to attach to on `enable` |

## Start and state

```console
$ systemctl daemon-reload; systemctl start hello; systemctl is-active hello
active
$ systemctl status hello --no-pager | sed -n "1,4p"
● hello.service - Hello demo service
     Loaded: loaded (/etc/systemd/system/hello.service; disabled; preset: enabled)
     Active: active (running) since <t>; 41ms ago
 Invocation: a8e617e22ec64e2d915c85645a47fcca
$ ps -o user=,comm= -p $(systemctl show -p MainPID --value hello)
hello    bash
```

- `Loaded: … disabled` — the file is loaded but not enabled for boot.
- The process runs as `hello`, as set in `User=`.

## Boot start: enable

```console
$ systemctl is-enabled hello; echo exit=$?
disabled
exit=1
$ systemctl enable hello
Created symlink '/etc/systemd/system/multi-user.target.wants/hello.service' → '/etc/systemd/system/hello.service'.
$ systemctl is-enabled hello
enabled
```

`enable` creates a symlink in the `*.wants/` directory of the target from `WantedBy`; the service starts on boot. Start and enable at once — `systemctl enable --now hello`.

## The journal

```console
$ journalctl -u hello --no-pager -o cat
Started hello.service - Hello demo service.
hello-app started, GREETING=hi
$ systemctl stop hello; systemctl is-active hello; echo exit=$?
inactive
exit=3
$ journalctl -u hello --no-pager -o cat | tail -2
hello.service: Deactivated successfully.
Stopped hello.service - Hello demo service.
```

| `journalctl` flag | Meaning |
|---|---|
| `-u unit` | only this unit |
| `-f` | follow in real time |
| `-n N` | the last N lines |
| `--since "10 min ago"` | for a period |
| `-p err` | priority `err` and above |
| `-o cat`, `-o short-iso` | without metadata, with ISO time |
| `-b` | since the current boot |

## Common beginner mistakes

- ❌ Editing a unit file without `daemon-reload` → ✅ `systemctl daemon-reload`.
- ❌ Confusing `start` and `enable` → ✅ `enable --now` for both.
- ❌ Writing service logs to your own file without rotation → ✅ stdout/stderr to the journal.
- ❌ Running a service as root without need → ✅ `User=`.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [06 · Processes and signals](../06-processes/basics.en.md)

## Sources

- [systemd.service(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.service.html)
- [systemd.unit(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.unit.html)
- [systemctl(1)](https://www.freedesktop.org/software/systemd/man/latest/systemctl.html)
- [journalctl(1)](https://www.freedesktop.org/software/systemd/man/latest/journalctl.html)
