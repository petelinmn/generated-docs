---
title: "Пользователи и группы"
lang: ru
track: linux
kind: module
doc: overview
slug: 08-users-and-groups
part: 1
levels: [1, 2, 3, 4]
tags: [linux,users,groups,sudo,sudoers,passwd,shadow,useradd,uid]
versions: "Ubuntu 26.04 LTS, shadow (useradd), sudo-rs 0.2.13"
status: draft
updated: 2026-12-28
---

# Пользователи и группы

🌐 **Русский** · [English](overview.en.md)

> Каждый процесс и файл в Linux принадлежит пользователю и группе — на этом держатся права и безопасность.

## Коротко

Система различает пользователей по числам: **UID** (пользователь) и **GID** (группа). Имена — удобная надстройка над ними. Учётные записи лежат в `/etc/passwd`, группы — в `/etc/group`, хеши паролей — в `/etc/shadow`. Создают и меняют их `useradd`, `usermod`, `groupadd`, `passwd`. Административные действия выполняют через `sudo`, а не входом под root.

## Ключевые идеи

- **UID 0 — root**, он обходит проверки прав. Обычные пользователи начинаются с 1000.
- **Основная группа** задаётся при создании, **дополнительные** — через `usermod -aG`.
- **Флаг `-a` обязателен:** `usermod -G` без него заменяет весь список групп.
- **`/etc/passwd` читаем всеми, `/etc/shadow` — только root и группой `shadow`.**
- **Системные пользователи** (`useradd -r`) нужны службам и обычно не могут входить (`nologin`).
- **`sudo`** даёт выполнять команды от другого пользователя по правилам из `/etc/sudoers` и `/etc/sudoers.d/`; проверять их нужно `visudo`.
- **Блокировка:** `passwd -l`, `usermod -s /usr/sbin/nologin`.

## Минимальный пример

```console
$ useradd -m -s /bin/bash ann; id ann
uid=1001(ann) gid=1001(ann) groups=1001(ann)
```

Подробности — в [базовой теории](basics.ru.md).

## Когда нужно и когда нет

| Задача | Что делать |
|---|---|
| Дать человеку доступ | отдельная учётная запись + SSH-ключ |
| Запустить службу | системный пользователь без входа |
| Общий доступ к каталогу | группа и setgid-каталог ([модуль 04](../04-files-and-permissions/overview.ru.md)) |
| Административные команды | `sudo`, а не общий пароль root |

- ❌ Не работайте постоянно под root и не раздавайте `NOPASSWD: ALL` без необходимости.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | UID и GID, `/etc/passwd`, `useradd`, группы |
| [2. Продвинутая теория](advanced.ru.md) | `sudo`, `sudoers`, `su`, блокировка, системные пользователи |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn linux 08-users-and-groups level 5` |
| 6. Тесты | пока не создан — `/learn linux 08-users-and-groups level 6` |

## Связанные материалы

- Раньше: [04 · Файлы и права](../04-files-and-permissions/overview.ru.md), [07 · Пакеты](../07-packages/overview.ru.md)
- Дальше: [09 · Bash-скрипты](../09-bash-scripting/overview.ru.md)
- Контейнеры: [Docker: безопасность](../../../docker/modules/13-security-deep-dive/overview.ru.md) (запуск не от root)
- Удалённый вход: [12 · SSH](../12-ssh/overview.ru.md)
- [16 · Безопасность](../../modules/16-security/overview.ru.md)
- [Рецепт: systemd-сервис для приложения](../../recipes/systemd-service-for-app/overview.ru.md)
