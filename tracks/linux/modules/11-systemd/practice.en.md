---
title: "Practicum: systemd"
lang: en
track: linux
kind: module
doc: practice
slug: 11-systemd
part: 2
tags: [linux,systemd,systemctl,journalctl,unit-file,systemd-timer,service]
versions: "Ubuntu 26.04 LTS, systemd 259"
status: draft
updated: 2026-12-28
---

# Practicum: systemd

🌐 [Русский](practice.ru.md) · **English**

A service of your own, managing it, the journal and restarts after a failure. systemd runs in a dedicated container, because an ordinary one does not include it. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation: a container with systemd

⚠️ Check: the commands of this practicum need a `--privileged` container and were not rerun while it was written; the outputs come from the runs of the [basics](basics.en.md) examples. A privileged container has full access to the kernel of the Docker virtual machine (on Linux, of your computer), so run it on a practice machine only and remove it afterwards.

```bash
mkdir learn-systemd && cd learn-systemd
cat > Dockerfile <<'EOF'
FROM ubuntu:26.04
ENV DEBIAN_FRONTEND=noninteractive
RUN apt-get update && apt-get install -y --no-install-recommends systemd systemd-sysv dbus procps cron at && rm -rf /var/lib/apt/lists/*
STOPSIGNAL SIGRTMIN+3
CMD ["/sbin/init"]
EOF
docker build -t learn/systemd:1 .
docker run -d --name learn-sysd --privileged --cgroupns=host -v /sys/fs/cgroup:/sys/fs/cgroup:rw --tmpfs /run --tmpfs /run/lock learn/systemd:1
docker exec -it learn-sysd bash     # everything below is typed inside the container
```

## Part 1. A program and a unit file

```bash
useradd -r hello                     # a system user for the service
cat > /usr/local/bin/hello-app <<'EOF'
#!/usr/bin/env bash
echo "hello-app started, GREETING=${GREETING:-none}"
trap 'echo "got SIGTERM, bye"; exit 0' TERM
while true; do sleep 1; done
EOF
chmod 755 /usr/local/bin/hello-app
cat > /etc/systemd/system/hello.service <<'EOF'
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
EOF
```

## Part 2. Start, enable, journal

```bash
systemctl daemon-reload; systemctl start hello; systemctl is-active hello
systemctl enable hello               # start at boot
systemctl is-enabled hello
journalctl -u hello --no-pager -o cat
systemctl stop hello; systemctl is-active hello; echo exit=$?
```

```text
active
Created symlink '/etc/systemd/system/multi-user.target.wants/hello.service' → '/etc/systemd/system/hello.service'.
enabled
Started hello.service - Hello demo service.
hello-app started, GREETING=hi
inactive
exit=3
```

## Part 3. Restarts and their limit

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
systemctl start flaky; sleep 14
systemctl show flaky -p ActiveState,SubState,NRestarts,Result
journalctl -u flaky --no-pager -o cat | tail -4
systemctl reset-failed flaky         # clear the counter so that the service can be started again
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
```

## Cleaning up

```bash
exit                                  # leave the container
docker rm -f learn-sysd
docker rmi learn/systemd:1
cd .. && rm -r learn-systemd
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
