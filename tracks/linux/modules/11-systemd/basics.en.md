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
updated: 2026-12-28
---

# systemd: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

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

## What this module is about

In [module 06](../06-processes/basics.en.md) processes were started by hand and `kill` stopped them. A server must itself start services at boot, restart crashed ones and keep their logs. This job is done by systemd: the first process of the system (PID 1), which manages the others by descriptions in unit files.

By the end of the module the reader can:

- write a service unit file and start it through `systemctl`;
- enable autostart and read a service's state (`status`, `is-active`, `is-enabled`);
- configure a restart on failure and understand the restart rate limit;
- read a service's log through `journalctl`.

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

## An analogy: a shift dispatcher

systemd is a shift dispatcher. A unit file is a job description: what to start, as whom, after what and what to do if the performer has left. The dispatcher itself calls performers when the workshop opens (boot), calls back a fallen one (`Restart=`), but not endlessly: if a performer falls three times a minute, the dispatcher stops calling and writes it into the log so that a human sorts it out.

```mermaid
stateDiagram-v2
    [*] --> inactive
    inactive --> active: systemctl start
    active --> activating: failure, Restart=on-failure
    activating --> active: restart after RestartSec
    activating --> failed: the restart limit is exhausted
    failed --> inactive: reset-failed
    active --> inactive: systemctl stop
```

## A scenario: a service that crashes

The service `flaky` works for two seconds and ends with the code 3. Its unit file includes `Restart=on-failure` with a pause `RestartSec=1` and a limit: no more than three starts in 60 seconds. The experiment was run in a container with systemd from the module's preparation (`learn/systemd:1`), the commands were entered inside the container.

The application:

```bash
cat > /usr/local/bin/flaky-app <<'EOF'
#!/usr/bin/env bash
# Starts, works for 2 seconds, then crashes with exit code 3.
echo "flaky-app: started"
sleep 2
echo "flaky-app: fatal error" >&2
exit 3
EOF
chmod 755 /usr/local/bin/flaky-app
```

The unit file, start and the state after nine seconds:

```bash
cat > /etc/systemd/system/flaky.service <<'EOF'
[Unit]
Description=Flaky demo service
StartLimitIntervalSec=60
StartLimitBurst=3

[Service]
ExecStart=/usr/local/bin/flaky-app
Restart=on-failure
RestartSec=1
EOF
systemctl daemon-reload
systemctl start flaky
sleep 9
echo "--- state after ~9 s"
systemctl show flaky -p ActiveState,SubState,NRestarts,Result,ExecMainStatus
echo "--- journal"
journalctl -u flaky --no-pager -o cat | head -14
echo "--- status"
systemctl is-failed flaky
systemctl reset-failed flaky; systemctl is-active flaky; sleep 1; systemctl is-active flaky
```

```text
--- state after ~9 s
ActiveState=activating
SubState=auto-restart
Result=exit-code
NRestarts=2
ExecMainStatus=3
--- journal
Started flaky.service - Flaky demo service.
flaky-app: started
flaky-app: fatal error
flaky.service: Main process exited, code=exited, status=3/NOTIMPLEMENTED
flaky.service: Failed with result 'exit-code'.
flaky.service: Scheduled restart job, restart counter is at 1.
Started flaky.service - Flaky demo service.
flaky-app: started
flaky-app: fatal error
flaky.service: Main process exited, code=exited, status=3/NOTIMPLEMENTED
flaky.service: Failed with result 'exit-code'.
flaky.service: Scheduled restart job, restart counter is at 2.
Started flaky.service - Flaky demo service.
flaky-app: started
```

Continuation: after another five seconds the service stops for good.

```bash
systemctl stop flaky; systemctl reset-failed flaky
systemctl start flaky
sleep 14
systemctl show flaky -p ActiveState,SubState,NRestarts,Result
journalctl -u flaky --no-pager -o cat | tail -4
echo "--- is-failed:"; systemctl is-failed flaky
echo "--- after reset-failed and a manual start the loop begins again"
systemctl reset-failed flaky; systemctl start flaky; sleep 1; systemctl is-active flaky
systemctl stop flaky
```

```text
ActiveState=failed
SubState=failed
Result=exit-code
NRestarts=3
flaky.service: Scheduled restart job, restart counter is at 3.
flaky.service: Start request repeated too quickly.
flaky.service: Failed with result 'exit-code'.
Failed to start flaky.service - Flaky demo service.
--- is-failed:
failed
--- after reset-failed and a manual start the loop begins again
active
```

### Walkthrough

- After nine seconds the service is in the state `activating (auto-restart)`: systemd waits `RestartSec` before the next start. `NRestarts=2` and `ExecMainStatus=3` record two restarts and the exit code of the last run.
- The journal keeps both the application's output (`flaky-app: started`) and systemd's decisions: the exit code (`status=3/NOTIMPLEMENTED` is the name of code 3 in systemd's exit code table, not an error of systemd itself), `Failed with result 'exit-code'` and `Scheduled restart job, restart counter is at N`. All this is available with one command `journalctl -u flaky`.
- After the third crash within 60 seconds systemd writes `Start request repeated too quickly` and moves the service to `failed`: restarts stop until a human intervenes. Without such a limit a faulty service would start endlessly and load the machine.
- The way out of the `failed` state is `systemctl reset-failed flaky` followed by `start`; once the cause is fixed the service starts normally. The message `Unit flaky.service not loaded` after stopping in the first line of the second fragment is harmless: the reset was run for an already unloaded service.
- `Restart=on-failure` restarts the service on a non-zero code, a signal and a timeout, but not on a clean exit (code 0) and not after a manual `systemctl stop`. For services that must work all the time `Restart=always` is often chosen, and the rate limit is kept.

## Units, targets and start order

systemd manages not only services but "units" of several kinds: a service (`.service`), a timer (`.timer`), a mount point (`.mount`), a socket (`.socket`) and a target (`.target`). A target is a named set of units, for example `multi-user.target` means "the system is booted and works in multi-user mode". The line `WantedBy=multi-user.target` in the `[Install]` section says: on `enable` attach the service to this target so that it starts together with it.

The start order is set separately from dependencies. `After=network.target` means "start after the network" but does not turn the network on by itself, while `Requires=` and `Wants=` describe what must be started together. These two concepts are combined: a service that needs a database writes `Wants=postgresql.service` and `After=postgresql.service`. The full description of dependencies and socket activation is in the [advanced theory](advanced.en.md).

## A service with restrictions

A unit file not only starts a program but also restricts it. The directive `User=` lowers privileges, `MemoryMax=` sets a memory ceiling, `NoNewPrivileges=true` forbids gaining extra privileges and `ProtectSystem=strict` makes almost the whole file system read-only. Such settings turn a unit file into a first line of defence: a compromised application ends up in tight bounds. The command `systemd-analyze security name` rates a service by these parameters. For permanent services the rule is simple: start with minimal rights and widen them only when needed, not the other way round ([users and groups](../08-users-and-groups/basics.en.md), [security](../16-security/basics.en.md)).

## When to use what

| Task | Solution | Why |
|---|---|---|
| an application must work all the time | a systemd service | start at boot, restart, journal |
| run on a schedule | a systemd timer or cron ([module 14](../14-scheduling-tasks/basics.en.md)) | no permanent process |
| a one-off task now | `systemd-run` or an ordinary start | no unit file needed |
| an application crashes at start | `Restart=on-failure` with a limit | recovery without an endless loop |
| logs are needed | `journalctl -u name` | a single journal, time filters |
| one process in a container | the process itself as PID 1, without systemd | a container is not a full OS |
| an application in a cluster | a Deployment ([Kubernetes](../../../kubernetes/modules/05-deployments/basics.en.md)) | restart and scaling at the cluster level |

Comparison: the older systems (SysV init) started services with scripts in order, did not watch them and kept no common log. systemd starts independent services in parallel, watches them, restarts them and collects a journal. The analogue in Windows is services and the service control manager; in Kubernetes the same role at the cluster level is played by controllers ([Kubernetes: Deployment](../../../kubernetes/modules/05-deployments/basics.en.md)).

## Try it yourself

1. Why did the service `flaky` move to `failed` and how to start it again?
2. Which settings limit the restart rate?
3. What does `NRestarts` show?

<details>
<summary>Answers</summary>

1. The service crashed three times in a row faster than within 60 seconds (`StartLimitBurst=3`, `StartLimitIntervalSec=60`), and systemd stopped restarts: "Start request repeated too quickly". To start it again the state is reset with `systemctl reset-failed flaky` and then `start`.
2. The limit is set by `StartLimitBurst` (the number of starts) and `StartLimitIntervalSec` (the time window). Without them endless restarts of a crashed service would load the machine and clog the journal.
3. `NRestarts` is the number of automatic restarts done by systemd; the value grows on each failure (`restart counter is at N` in the journal) and shows that the service "lives" unstably even if it is `active` now.

</details>

## Common beginner mistakes

- ❌ Editing a unit file without `daemon-reload` → ✅ `systemctl daemon-reload`.
- ❌ Confusing `start` and `enable` → ✅ `enable --now` for both.
- ❌ Writing service logs to your own file without rotation → ✅ stdout/stderr to the journal.
- ❌ Running a service as root without need → ✅ `User=`.

## Summary

- systemd is the first process of the system, which starts services by unit files and watches them.
- A service unit file consists of the sections `[Unit]`, `[Service]` and `[Install]`; `systemctl daemon-reload` rereads the files, `start` and `stop` manage the service, `enable` turns on autostart.
- `Restart=on-failure` with `RestartSec` restarts a crashed service, and `StartLimitBurst` and `StartLimitIntervalSec` keep it from restarting endlessly; the way out of `failed` is `reset-failed`.
- The application's output and systemd's messages are gathered in the journal: `journalctl -u name`.
- State is read through `systemctl status`, `is-active`, `is-enabled` and `show -p`.

**Next:** services work on one machine, and they must be managed remotely. [Module 12](../12-ssh/basics.en.md) explains SSH: keys, configuration and tunnels.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Before: [06 · Processes and signals](../06-processes/basics.en.md)

## Sources

- [systemd.service(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.service.html)
- [systemd.unit(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.unit.html)
- [systemctl(1)](https://www.freedesktop.org/software/systemd/man/latest/systemctl.html)
- [journalctl(1)](https://www.freedesktop.org/software/systemd/man/latest/journalctl.html)
