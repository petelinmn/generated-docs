---
title: "systemd-сервис для приложения: продвинутая теория"
lang: ru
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

# systemd-сервис для приложения: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Production unit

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

Процесс работает от числового UID из диапазона динамических пользователей (имя вместо числа показывается при наличии `nss-systemd`).

| Директива | Зачем |
|---|---|
| `Type=exec` | считать сервис запущенным после успешного `exec` |
| `DynamicUser=yes` | временный непривилегированный пользователь |
| `EnvironmentFile=` | настройки вне unit; читает systemd (root), поэтому права `600` |
| `ProtectSystem=strict` | вся файловая система только для чтения |
| `StateDirectory=hello` | доступный на запись `/var/lib/hello` |
| `MemoryMax=`, `TasksMax=` | лимиты cgroup |
| `StartLimit*` | не перезапускать бесконечно |

> ⚠️ Проверить: переменные окружения видны root и могут попасть в дампы; для секретов предпочтительнее `LoadCredential=`. Здесь `LoadCredential=` не проверялся.

## Корректная остановка

`systemctl stop` посылает `SIGTERM`, ждёт `TimeoutStopSec` и только потом `SIGKILL`:

```console
$ systemctl stop hello
$ journalctl -u hello -o cat --no-pager | grep -E 'stopping|Stopped|Deactivated' | tail -3
stopping cleanly
hello.service: Deactivated successfully.
Stopped hello.service - Hello app.
$ systemctl start hello
```

## Drop-in

Чтобы изменить пакетный юнит, не редактируйте его, а добавьте фрагмент (`systemctl edit имя` делает это сам):

```console
$ mkdir -p /etc/systemd/system/hello.service.d
$ printf '%s\n' '[Service]' 'Environment=GREETING=from-drop-in' > /etc/systemd/system/hello.service.d/override.conf
$ systemctl daemon-reload && systemctl restart hello && sleep 1
$ curl -s 127.0.0.1:8100
hello from systemd
$ systemctl show hello -p DropInPaths --value
/etc/systemd/system/hello.service.d/override.conf
```

Drop-in прочитан, но ответ не изменился: переменные из `EnvironmentFile=` перекрывают `Environment=` (systemd.exec(5)). Чтобы поменять это значение, правят файл окружения.

## Когда не запускается

Сломаем путь к программе. После нескольких быстрых попыток systemd сдаётся (лимит `StartLimitBurst=5` за 60 секунд учитывает и ручные запуски):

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

Порядок разбора: `systemctl status`, `journalctl -u имя -b`, `systemd-analyze verify`.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [11 · systemd](../../modules/11-systemd/overview.ru.md)
- [08 · Пользователи и группы](../../modules/08-users-and-groups/overview.ru.md)
- [16 · Безопасность](../../modules/16-security/overview.ru.md)

## Источники

- [systemd.service(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.service.html)
- [systemd.exec(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.exec.html)
- [systemd.unit(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.unit.html)
- [systemd.resource-control(5)](https://www.freedesktop.org/software/systemd/man/latest/systemd.resource-control.html)
