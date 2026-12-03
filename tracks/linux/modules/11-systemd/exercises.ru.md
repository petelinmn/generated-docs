---
title: "Упражнения: systemd и журнал"
lang: ru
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

# Упражнения: systemd и журнал

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Используйте имена с префиксом `learn-` и свободные порты; чужие контейнеры не трогайте.

## 1. 🟢 Своя служба

**Задача:** создайте службу `hello` из базовой теории, запустите её и покажите журнал.

**Ожидаемый результат:** `active` и `hello-app started, GREETING=hi`.

<details><summary>Подсказка</summary>

Файлы приложения и юнита, `daemon-reload`, `start`, `journalctl -u`.

</details>

<details><summary>Решение</summary>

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

## 2. 🟡 Самовосстановление

**Задача:** убейте главный процесс службы `kill -9` и докажите, что systemd её перезапустил.

**Ожидаемый результат:** `NRestarts=1`, `ActiveState=active`.

<details><summary>Подсказка</summary>

`systemctl show -p MainPID --value`, `-p NRestarts`.

</details>

<details><summary>Решение</summary>

```bash
pid=$(systemctl show -p MainPID --value hello)
kill -9 "$pid"
sleep 2.5
systemctl show hello -p NRestarts -p ActiveState
```

</details>

## 3. 🟡 Переопределение

**Задача:** через drop-in поменяйте `GREETING` на `override` и покажите итоговую конфигурацию.

**Ожидаемый результат:** `GREETING=override` в журнале и обе строки в `systemctl cat`.

<details><summary>Подсказка</summary>

`hello.service.d/override.conf`, `daemon-reload`, `restart`.

</details>

<details><summary>Решение</summary>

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

## 4. 🔴 Таймер

**Задача:** создайте таймер, запускающий `tick.service` каждые 2 секунды, и через 5,5 секунды посчитайте запуски.

**Ожидаемый результат:** `3`.

<details><summary>Подсказка</summary>

`OnActiveSec=1`, `OnUnitActiveSec=2`, `%%` в `ExecStart`.

</details>

<details><summary>Решение</summary>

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
