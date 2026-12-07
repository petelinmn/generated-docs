---
title: "systemd-сервис для приложения"
lang: ru
track: linux
kind: recipe
doc: overview
slug: systemd-service-for-app
part: 2
levels: [1, 2, 3, 4]
tags: [systemd, service, deployment, journald]
versions: "Ubuntu 26.04, systemd, Python 3"
status: draft
updated: 2026-12-07
---

# systemd-сервис для приложения

🌐 **Русский** · [English](overview.en.md)

> Рецепт: превратить программу в службу, которая стартует при загрузке, перезапускается после сбоя и пишет логи в журнал.

## Коротко

Чтобы приложение работало на сервере без открытого терминала, его описывают unit-файлом systemd. Достаточно `ExecStart`, `Restart` и `WantedBy`. Затем сервис доводят до production: отдельный непривилегированный пользователь (`DynamicUser`), настройки из `EnvironmentFile`, изоляция файловой системы, лимиты ресурсов и корректная реакция на `SIGTERM`.

## Ключевые идеи

- Приложение работает на переднем плане и пишет в stdout; демонизацию делает systemd.
- `enable` — запуск при загрузке, `start` — сейчас.
- После правки unit-файла — `daemon-reload`.
- `Restart=on-failure` переживает падения, `StartLimit*` останавливает бесконечный цикл.
- Секреты и настройки — вне unit-файла.
- Изменения пакетного юнита — через drop-in.

## Минимальный пример

`/etc/systemd/system/hello.service`:

```ini
[Unit]
Description=Hello app
After=network.target

[Service]
ExecStart=/usr/bin/python3 /opt/hello/app.py
Restart=on-failure

[Install]
WantedBy=multi-user.target
```

```console
$ systemctl daemon-reload
$ systemctl enable --now hello.service 2>&1 | sed 's/→.*/→ …/'
Created symlink '/etc/systemd/system/multi-user.target.wants/hello.service' → …
$ sleep 1
$ systemctl is-active hello; systemctl is-enabled hello
active
enabled
$ curl -s 127.0.0.1:8000
hello
$ journalctl -u hello -o cat --no-pager | tail -3
Started hello.service - Hello app.
listening on 8000
request "GET / HTTP/1.1" 200 -
```

## Когда использовать и когда нет

| Ситуация | Решение |
|---|---|
| Одно приложение на VM | systemd-сервис |
| Периодическая задача | service + timer |
| Много сервисов на нескольких машинах | оркестратор (Kubernetes) |
| Приложение уже в контейнере | Compose или Quadlet |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | минимальный unit, автозапуск, рестарт, логи |
| [2. Продвинутая теория](advanced.ru.md) | отдельный пользователь, конфигурация, изоляция, корректная остановка |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn linux systemd-service-for-app level 5` |
| 6. Тесты | пока не создан — `/learn linux systemd-service-for-app level 6` |

## Связанные материалы

- [11 · systemd](../../modules/11-systemd/overview.ru.md)
- [08 · Пользователи и группы](../../modules/08-users-and-groups/overview.ru.md)
- [16 · Безопасность](../../modules/16-security/overview.ru.md)
