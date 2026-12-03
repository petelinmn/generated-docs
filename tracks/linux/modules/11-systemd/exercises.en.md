---
title: "Exercises: systemd and the journal"
lang: en
track: linux
kind: module
doc: exercises
slug: 11-systemd
part: 2
tags: [linux,systemd,systemctl,journalctl,unit-file,systemd-timer,service]
versions: "Ubuntu 26.04 LTS, systemd 259"
status: draft
updated: 2026-12-03
---

# Exercises: systemd and the journal

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Use names with the `learn-` prefix and free ports; do not touch other containers.

## 1. 🟢 Your own service

**Task:** create the `hello` service from the basic theory, start it and show the journal.

**Expected result:** `active` and `hello-app started, GREETING=hi`.

<details><summary>Hint</summary>

The application and unit files, `daemon-reload`, `start`, `journalctl -u`.

</details>

<details><summary>Solution</summary>

```bash
cat > /usr/local/bin/hello-app <<'EOF'
#!/usr/bin/env bash
echo "hello-app started, GREETING=${GREETING:-none}"
trap 'echo "got SIGTERM, bye"; exit 0' TERM
while true; do sleep 1; done
EOF
chmod +x /usr/local/bin/hello-app
useradd -r -s /usr/sbin/nologin hello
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
systemctl daemon-reload
systemctl start hello
systemctl is-active hello
sleep 1
journalctl -u hello --no-pager -o cat
```

</details>

## 2. 🟡 Self-healing

**Task:** kill the service's main process with `kill -9` and prove systemd restarted it.

**Expected result:** `NRestarts=1`, `ActiveState=active`.

<details><summary>Hint</summary>

`systemctl show -p MainPID --value`, `-p NRestarts`.

</details>

<details><summary>Solution</summary>

```bash
pid=$(systemctl show -p MainPID --value hello)
kill -9 "$pid"
sleep 2.5
systemctl show hello -p NRestarts -p ActiveState
```

</details>

## 3. 🟡 An override

**Task:** change `GREETING` to `override` through a drop-in and show the resulting configuration.

**Expected result:** `GREETING=override` in the journal and both lines in `systemctl cat`.

<details><summary>Hint</summary>

`hello.service.d/override.conf`, `daemon-reload`, `restart`.

</details>

<details><summary>Solution</summary>

```bash
mkdir -p /etc/systemd/system/hello.service.d
printf '[Service]\nEnvironment=GREETING=override\n' > /etc/systemd/system/hello.service.d/override.conf
systemctl daemon-reload
systemctl restart hello
sleep 0.5
journalctl -u hello --no-pager -o cat | tail -1
systemctl cat hello --no-pager | grep -E '^#|GREETING'
```

</details>

## 4. 🔴 A timer

**Task:** create a timer that starts `tick.service` every 2 seconds and count the runs after 5.5 seconds.

**Expected result:** `3`.

<details><summary>Hint</summary>

`OnActiveSec=1`, `OnUnitActiveSec=2`, `%%` in `ExecStart`.

</details>

<details><summary>Solution</summary>

```bash
cat > /etc/systemd/system/tick.service <<'EOF'
[Unit]
Description=Tick
[Service]
Type=oneshot
ExecStart=/bin/sh -c 'echo tick at $(date +%%s)'
EOF
cat > /etc/systemd/system/tick.timer <<'EOF'
[Unit]
Description=Tick every 2 seconds
[Timer]
OnActiveSec=1
OnUnitActiveSec=2
AccuracySec=100ms
[Install]
WantedBy=timers.target
EOF
systemctl daemon-reload
systemctl start tick.timer
sleep 5.5
journalctl -u tick --no-pager -o cat | grep -c '^tick at'
systemctl stop tick.timer
```

</details>
