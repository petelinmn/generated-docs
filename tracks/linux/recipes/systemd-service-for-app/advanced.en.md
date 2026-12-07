---
title: "A systemd service for an application: advanced"
lang: en
track: linux
kind: recipe
doc: advanced
slug: systemd-service-for-app
part: 2
tags: [systemd, service, deployment, journald]
versions: "Ubuntu 26.04, systemd, Python 3"
status: draft
updated: 2026-12-07
---

# A systemd service for an application: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). The same service brought to production.

## A production unit

`/etc/systemd/system/hello.service`:

```ini
[Unit]
Description=Hello app
After=network.target
StartLimitIntervalSec=60
StartLimitBurst=5

[Service]
Type=exec
DynamicUser=yes
WorkingDirectory=/opt/hello
EnvironmentFile=/etc/hello/app.env
ExecStart=/usr/bin/python3 /opt/hello/app.py
Restart=on-failure
RestartSec=2
TimeoutStopSec=10
NoNewPrivileges=yes
ProtectSystem=strict
ProtectHome=yes
PrivateTmp=yes
StateDirectory=hello
MemoryMax=200M
TasksMax=64

[Install]
WantedBy=multi-user.target
```

`/etc/hello/app.env`:

```ini
APP_PORT=8100
GREETING=hello from systemd
```

```console
$ chmod 600 /etc/hello/app.env
$ systemctl daemon-reload
$ systemctl restart hello
$ sleep 1
$ curl -s 127.0.0.1:8100
hello from systemd
$ ps -o user=,comm= -p $(systemctl show hello -p MainPID --value)
61895    python3
$ systemctl show hello -p MemoryMax -p TasksMax
MemoryMax=209715200
TasksMax=64
```

The process runs under a numeric UID from the dynamic user range (a name is shown instead of the number when `nss-systemd` is present).

| Directive | Why |
|---|---|
| `Type=exec` | consider the service started after a successful `exec` |
| `DynamicUser=yes` | a temporary unprivileged user |
| `EnvironmentFile=` | settings outside the unit; read by systemd (root), hence mode `600` |
| `ProtectSystem=strict` | the whole file system read-only |
| `StateDirectory=hello` | a writable `/var/lib/hello` |
| `MemoryMax=`, `TasksMax=` | cgroup limits |
| `StartLimit*` | do not restart forever |

> ⚠️ Check: environment variables are visible to root and may end up in dumps; for secrets `LoadCredential=` is preferable. `LoadCredential=` was not checked here.

## Graceful shutdown

`systemctl stop` sends `SIGTERM`, waits `TimeoutStopSec` and only then `SIGKILL`:

```console
$ systemctl stop hello
$ journalctl -u hello -o cat --no-pager | grep -E 'stopping|Stopped|Deactivated' | tail -3
stopping cleanly
hello.service: Deactivated successfully.
Stopped hello.service - Hello app.
$ systemctl start hello
```

## Drop-in

To change a packaged unit do not edit it but add a fragment (`systemctl edit name` does this itself):

```console
$ mkdir -p /etc/systemd/system/hello.service.d
$ printf '%s\n' '[Service]' 'Environment=GREETING=from-drop-in' > /etc/systemd/system/hello.service.d/override.conf
$ systemctl daemon-reload && systemctl restart hello && sleep 1
$ curl -s 127.0.0.1:8100
hello from systemd
$ systemctl show hello -p DropInPaths --value
/etc/systemd/system/hello.service.d/override.conf
```

The drop-in was read, yet the response did not change: variables from `EnvironmentFile=` override `Environment=` (systemd.exec(5)). To change this value, edit the environment file.

## When it does not start

Break the program path. After several quick attempts systemd gives up (the `StartLimitBurst=5` per 60 seconds limit counts manual starts too):

```console
$ sed -i 's|app.py|missing.py|' /etc/systemd/system/hello.service
$ systemctl daemon-reload; systemctl restart hello
$ sleep 14
$ systemctl is-active hello
failed
$ systemctl show hello -p Result -p NRestarts
Result=exit-code
NRestarts=2
$ journalctl -u hello -o cat --no-pager | grep -E "No such file|repeated too quickly" | tail -2 | sed 's/hello.service: //'
/usr/bin/python3: can't open file '/opt/hello/missing.py': [Errno 2] No such file or directory
Start request repeated too quickly.
$ sed -i 's|missing.py|app.py|' /etc/systemd/system/hello.service
$ systemctl daemon-reload; systemctl reset-failed hello; systemctl start hello; systemctl is-active hello
active
```

The order of investigation: `systemctl status`, `journalctl -u name -b`, `systemd-analyze verify`.

## Related materials

- [Expert theory](expert.en.md)
- [11 · systemd](../../modules/11-systemd/overview.en.md)
- [08 · Users and groups](../../modules/08-users-and-groups/overview.en.md)
- [16 · Security](../../modules/16-security/overview.en.md)

## Sources

- [systemd.service(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.service.html)
- [systemd.exec(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.exec.html)
- [systemd.unit(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.unit.html)
- [systemd.resource-control(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.resource-control.html)
