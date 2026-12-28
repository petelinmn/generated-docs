---
title: "Практикум: systemd"
lang: ru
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

# Практикум: systemd

🌐 **Русский** · [English](practice.en.md)

Свой сервис, управление им, журнал и перезапуски после сбоя. systemd запускается в отдельном контейнере, потому что обычный контейнер его не содержит. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка: контейнер с systemd

⚠️ Проверить: команды этого практикума требуют контейнера с `--privileged` и при его составлении не перезапускались; выводы взяты из прогона примеров [базовой части](basics.ru.md). Привилегированный контейнер имеет полный доступ к ядру виртуальной машины Docker (в Linux — вашего компьютера), поэтому запускайте его только на учебной машине и удаляйте после опытов.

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

## Часть 1. Программа и unit-файл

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

## Часть 2. Запуск, автозапуск, журнал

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

## Часть 3. Перезапуски и их предел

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

## Убрать за собой

```bash
exit                                  # leave the container
docker rm -f learn-sysd
docker rmi learn/systemd:1
cd .. && rm -r learn-systemd
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
