---
title: "systemd и журнал"
lang: ru
track: linux
kind: module
doc: overview
slug: 11-systemd
part: 2
levels: [1, 2, 3, 4]
tags: [linux,systemd,systemctl,journalctl,unit-file,systemd-timer,service]
versions: "Ubuntu 26.04 LTS, systemd 259"
status: draft
updated: 2026-12-28
---

# systemd и журнал

🌐 **Русский** · [English](overview.en.md)

> systemd запускает систему и службы, перезапускает упавшие, собирает их логи и выполняет задачи по расписанию.

## Коротко

**systemd** — PID 1 в большинстве дистрибутивов. Всё, чем он управляет, описано **юнитами** (unit): `.service` — служба, `.timer` — расписание, `.target` — группа юнитов, `.mount`, `.socket` и другие. Командуют им через `systemctl`, а логи читают через `journalctl`.

## Ключевые идеи

- **Unit-файл** — INI-файл с секциями `[Unit]`, `[Service]`, `[Install]`; свои юниты лежат в `/etc/systemd/system/`.
- **`start`/`stop`** действуют сейчас, **`enable`/`disable`** — на загрузку (симлинк в `*.wants/`).
- **`daemon-reload`** нужен после правки файлов.
- **`Restart=on-failure`** перезапускает службу при сбое.
- **Drop-in** (`имя.service.d/*.conf`) меняет юнит без правки оригинала.
- **Журнал** (`journalctl -u имя`) хранит stdout/stderr служб и сообщения systemd.
- **Таймеры** заменяют cron: `OnCalendar=`, `OnUnitActiveSec=`.

## Минимальный пример

```console
$ systemctl start hello; systemctl is-active hello
active
$ journalctl -u hello --no-pager -o cat
Started hello.service - Hello demo service.
hello-app started, GREETING=hi
```

Подробности — в [базовой теории](basics.ru.md).

## Когда нужно и когда нет

| Задача | Решение |
|---|---|
| Долгоживущая служба на сервере | `.service` с `Restart=` |
| Периодическая задача | `.timer` (или cron, см. модуль 14) |
| Разовый запуск под присмотром | `systemd-run` |
| Приложение в контейнере | systemd внутри не нужен: процессом управляет Docker или Kubernetes |

- ❌ Не запускайте службы через `nohup … &` из `rc.local`: пропадут перезапуск, логи и зависимости.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | unit-файл сервиса, `systemctl`, `journalctl` |
| [2. Продвинутая теория](advanced.ru.md) | перезапуск, drop-in, таймеры, `systemd-analyze` |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn linux 11-systemd level 5` |
| 6. Тесты | пока не создан — `/learn linux 11-systemd level 6` |

## Связанные материалы

- Раньше: [06 · Процессы и сигналы](../06-processes/overview.ru.md), [08 · Пользователи и группы](../08-users-and-groups/overview.ru.md), [09 · Bash-скрипты](../09-bash-scripting/overview.ru.md)
- Дальше: [12 · SSH](../12-ssh/overview.ru.md)
- Аналоги: [Docker: политики перезапуска](../../../docker/modules/10-runtime-configuration/overview.ru.md), [Kubernetes: Deployments](../../../kubernetes/modules/05-deployments/overview.ru.md)
- [14 · Планирование задач](../../modules/14-scheduling-tasks/overview.ru.md)
- [17 · Namespaces и cgroups](../../modules/17-namespaces-and-cgroups/overview.ru.md)
- [18 · Загрузка и ядро](../../modules/18-boot-and-kernel/overview.ru.md)
- [Рецепт: systemd-сервис для приложения](../../recipes/systemd-service-for-app/overview.ru.md)
- [Рецепт: Nginx как reverse proxy](../../recipes/nginx-reverse-proxy/overview.ru.md)
- [Инструмент: nginx](../../tools/nginx/overview.ru.md)
- [Инструмент: Ansible](../../tools/ansible/overview.ru.md)
