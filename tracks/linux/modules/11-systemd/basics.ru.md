---
title: "systemd: базовая теория"
lang: ru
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

# systemd: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [процессы](../06-processes/basics.ru.md) и [пользователей](../08-users-and-groups/basics.ru.md). Вывод получен в контейнере с настоящим systemd 259 (Ubuntu 26.04). Обычный контейнер systemd не запускает, поэтому среда собиралась так:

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

> ⚠️ `--privileged` и монтирование cgroup допустимы только в одноразовой среде для обучения. Удаление: `docker rm -f learn-sysd`. На обычной машине с systemd (виртуалка, WSL с включённым systemd) контейнер не нужен.

## Служба: приложение и unit-файл

Приложение `/usr/local/bin/hello-app` (права `755`) и системный пользователь `hello` (`useradd -r -s /usr/sbin/nologin hello`):

```bash
#!/usr/bin/env bash
echo "hello-app started, GREETING=${GREETING:-none}"
trap 'echo "got SIGTERM, bye"; exit 0' TERM
while true; do sleep 1; done
```

Файл `/etc/systemd/system/hello.service`:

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

| Секция | Ключ | Смысл |
|---|---|---|
| `[Unit]` | `Description`, `After` | описание; порядок запуска (после сети) |
| `[Service]` | `Type=simple` | главный процесс — тот, что в `ExecStart` |
| | `User`, `Environment` | от кого и с какими переменными |
| | `Restart`, `RestartSec` | перезапуск при сбое через 1 с |
| `[Install]` | `WantedBy` | к какой цели подключить при `enable` |

## Запуск и состояние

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

- `Loaded: … disabled` — файл загружен, но в автозагрузку не включён.
- Процесс работает от `hello`, как указано в `User=`.

## Автозагрузка: enable

```console
$ systemctl is-enabled hello; echo exit=$?
disabled
exit=1
$ systemctl enable hello
Created symlink '/etc/systemd/system/multi-user.target.wants/hello.service' → '/etc/systemd/system/hello.service'.
$ systemctl is-enabled hello
enabled
```

`enable` создаёт симлинк в каталоге `*.wants/` цели из `WantedBy`; служба стартует при загрузке. Запустить и включить сразу — `systemctl enable --now hello`.

## Журнал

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

| Флаг `journalctl` | Смысл |
|---|---|
| `-u юнит` | только этот юнит |
| `-f` | следить в реальном времени |
| `-n N` | последние N строк |
| `--since "10 min ago"` | за период |
| `-p err` | приоритет не ниже `err` |
| `-o cat`, `-o short-iso` | без метаданных, с ISO-временем |
| `-b` | с текущей загрузки |

## Типичные ошибки новичков

- ❌ Править unit-файл и не делать `daemon-reload` → ✅ `systemctl daemon-reload`.
- ❌ Путать `start` и `enable` → ✅ `enable --now` для обоих действий.
- ❌ Писать логи службы в свой файл без ротации → ✅ stdout/stderr в журнал.
- ❌ Запускать службу от root без нужды → ✅ `User=`.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [06 · Процессы и сигналы](../06-processes/basics.ru.md)

## Источники

- [systemd.service(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.service.html)
- [systemd.unit(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.unit.html)
- [systemctl(1)](https://www.freedesktop.org/software/systemd/man/latest/systemctl.html)
- [journalctl(1)](https://www.freedesktop.org/software/systemd/man/latest/journalctl.html)
