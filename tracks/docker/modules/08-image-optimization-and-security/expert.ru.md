---
title: "Оптимизация и безопасность образов: экспертный уровень"
lang: ru
track: docker
kind: module
doc: expert
slug: 08-image-optimization-and-security
part: 2
tags: [docker,image-size,non-root,read-only,capabilities,hardening,least-privilege]
versions: "Docker Engine 29.6"
status: draft
updated: 2026-12-03
---

# Оптимизация и безопасность образов: экспертный уровень

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Версии: Docker Engine 29.6.

## Справочник

| Флаг / инструкция | Назначение |
|---|---|
| `USER uid[:gid]` | пользователь для следующих шагов и запуска |
| `--user` | переопределить пользователя при запуске |
| `--read-only` | корневая ФС только для чтения |
| `--tmpfs путь` | запись в память для временных файлов |
| `--cap-drop`, `--cap-add` | убрать/добавить capabilities |
| `--security-opt` | `no-new-privileges`, `seccomp=…`, `apparmor=…` |
| `--pids-limit` | ограничение числа процессов |
| `--privileged` | почти все права хоста (избегать) |
| `--userns-remap` (демон) | отображение root контейнера в непривилегированного пользователя хоста |

## Внутреннее устройство

- **Capabilities:** ядро делит привилегии root на отдельные биты; поле `CapEff` в `/proc/self/status` показывает действующие. Docker по умолчанию оставляет урезанный набор.
- **seccomp:** фильтр системных вызовов; профиль по умолчанию блокирует опасные вызовы.
- **User namespace:** при включении root контейнера отображается в обычного пользователя хоста; по умолчанию выключен, и UID 0 контейнера — это UID 0 хоста (с ограниченным набором прав).
- **Rootless-режим:** демон и контейнеры запускаются без root на хосте.
- **Размер:** размер образа — сумма слоёв; удаление файлов в следующем слое его не уменьшает ([модуль 03](../03-dockerfile/expert.ru.md)).

## Подвохи

### 1. Нечитаемые файлы после `USER`

Файлы, скопированные от root, могут быть недоступны пользователю; используйте `COPY --chown`.

### 2. Порты ниже 1024

Непривилегированный процесс не может занять порт < 1024 без нужной возможности; слушайте высокий порт и пробросьте через `-p`.

### 3. `--read-only` и запись в `/tmp`

Многие программы пишут во временные каталоги: добавьте `--tmpfs /tmp` или том.

### 4. Сброс capabilities ломает программу

Начните с `--cap-drop ALL` и добавляйте по одной возможности, пока не заработает.

### 5. Alpine и glibc

Предсобранные бинарники и колёса Python под glibc на Alpine могут требовать сборки из исходников.

## Компромиссы и альтернативы

- **alpine, slim или distroless:** размер и поверхность атаки против совместимости и удобства отладки.
- **Rootless-Docker или Podman:** безопасность хоста против совместимости функций.
- **Строгие профили или простота:** безопасность против трудоёмкости настройки.

## Вопросы с собеседований

<details><summary>1. Почему нельзя запускать процесс от root в контейнере?</summary>

Компрометация приложения даёт root-права внутри контейнера, что упрощает выход за его пределы и порчу данных.

→ [Основы](basics.ru.md#запуск-не-от-root)

</details>

<details><summary>2. Как запустить процесс не от root?</summary>

`USER` в Dockerfile (лучше числовой UID) или `--user` при запуске.

→ [Основы](basics.ru.md#запуск-не-от-root)

</details>

<details><summary>3. Что делает `--read-only`?</summary>

Делает корневую файловую систему только для чтения; запись остаётся в томах и tmpfs.

→ [Основы](basics.ru.md#файловая-система-только-для-чтения)

</details>

<details><summary>4. Что такое capabilities?</summary>

Разбиение прав root на отдельные возможности ядра (смена владельца, привязка к портам < 1024 и т. д.).

→ [Продвинутый](advanced.ru.md#возможности-ядра-capabilities)

</details>

<details><summary>5. Что делает `--cap-drop ALL`?</summary>

Убирает все возможности: например, `chown` чужого файла даёт `Operation not permitted`.

→ [Продвинутый](advanced.ru.md#возможности-ядра-capabilities)

</details>

<details><summary>6. Чем опасен `--privileged`?</summary>

Даёт контейнеру почти все права хоста и доступ к устройствам; граница изоляции практически исчезает.

→ [Продвинутый](advanced.ru.md#дополнительные-защиты)

</details>

<details><summary>7. Почему опасно монтировать `docker.sock` в контейнер?</summary>

Доступ к API Docker равносилен root на хосте: можно запустить привилегированный контейнер.

→ [Продвинутый](advanced.ru.md#дополнительные-защиты)

</details>

<details><summary>8. Что делает `no-new-privileges`?</summary>

Запрещает процессу получать новые права (например, через setuid-бинарники).

→ [Продвинутый](advanced.ru.md#дополнительные-защиты)

</details>

<details><summary>9. Alpine или slim: как выбрать?</summary>

Alpine меньше (musl), но бинарные пакеты под glibc могут не работать; slim — Debian (glibc) и совместимее. Измеряйте и тестируйте.

→ [Основы](basics.ru.md#размер-базового-образа)

</details>

<details><summary>10. Зачем сканировать образы?</summary>

Чтобы найти известные уязвимости в пакетах и вовремя пересобрать образ.

→ [Продвинутый](advanced.ru.md#сканирование-и-обновления)

</details>

## Связанные материалы

- Раньше: [основы](basics.ru.md), [продвинутая теория](advanced.ru.md)
- В Kubernetes: [Безопасность](../../../kubernetes/modules/17-security/overview.ru.md)
- Фундамент: [трек Linux](../../../linux/overview.ru.md)

## Источники

- [Docker security — Docker Docs](https://docs.docker.com/engine/security/)
- [Seccomp security profiles — Docker Docs](https://docs.docker.com/engine/security/seccomp/)
- [Rootless mode — Docker Docs](https://docs.docker.com/engine/security/rootless/)
- [User namespace remap — Docker Docs](https://docs.docker.com/engine/security/userns-remap/)
