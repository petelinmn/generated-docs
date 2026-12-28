---
title: "Оптимизация и безопасность образов: продвинутый уровень"
lang: ru
track: docker
kind: module
doc: advanced
slug: 08-image-optimization-and-security
part: 2
tags: [docker,image-size,non-root,read-only,capabilities,hardening,least-privilege]
versions: "Docker Engine 29.6"
status: draft
updated: 2026-12-28
---

# Оптимизация и безопасность образов: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [основы](basics.ru.md). Вывод — из реальных запусков.

## Возможности ядра (capabilities)

```console
$ docker run --rm --cap-drop ALL alpine:3.20 sh -c "chown 1:1 /etc/passwd"
chown: /etc/passwd: Operation not permitted
$ docker run --rm alpine:3.20 sh -c "chown 1:1 /tmp && echo allowed"
allowed
$ docker run --rm alpine:3.20 grep CapEff /proc/self/status
CapEff:	00000000a80425fb
$ docker run --rm --cap-drop ALL alpine:3.20 grep CapEff /proc/self/status
CapEff:	0000000000000000
```

Root в контейнере по умолчанию имеет урезанный набор возможностей (`CapEff` ненулевой): например, `chown` разрешён. `--cap-drop ALL` обнуляет набор, и такой `chown` отклоняется. Практика: сбросить все, добавить нужные (`--cap-add NET_BIND_SERVICE`).

## Дополнительные защиты

- `--security-opt no-new-privileges` — процесс не получит новых прав через setuid-программы.
- `--pids-limit`, `--memory`, `--cpus` — ограничение ресурсов ([модуль 01](../01-containers-and-docker/advanced.ru.md)).
- Профили seccomp и AppArmor/SELinux ограничивают системные вызовы; у Docker есть профиль по умолчанию.
- Не монтируйте `/var/run/docker.sock` в контейнеры: это эквивалент root на хосте.

## Уменьшение образа

- Многоэтапная сборка ([модуль 07](../07-multi-stage-and-buildkit/basics.ru.md)).
- `apk add --no-cache`, удаление кэша менеджера пакетов в том же `RUN`.
- `.dockerignore`, `COPY` только нужного.
- `distroless` и `scratch` для минимальных образов.

## Сканирование и обновления

Сканеры уязвимостей (например, Docker Scout, Trivy) сравнивают пакеты образа с базами уязвимостей. Базовые образы нужно регулярно пересобирать, закрепляя версии ([модуль 02](../02-images-and-registries/advanced.ru.md#закрепление-по-дайджесту)).

## Лучшие практики

- Не root + `--cap-drop ALL` + `--read-only` как исходная точка.
- Фиксированные версии и регулярная пересборка.
- Секреты — через секреты сборки и внешние хранилища.
- Лимиты ресурсов.

## Частые ошибки

- ❌ `--privileged` и `docker.sock` внутри контейнера → ✅ узкие права.
- ❌ Образ с шеллом и пакетным менеджером «на всякий случай» → ✅ минимальный финальный этап.
- ❌ Один раз собранный образ на годы → ✅ регулярные обновления.

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)

## Источники

- [Runtime privilege and Linux capabilities — Docker Docs](https://docs.docker.com/engine/containers/run/#runtime-privilege-and-linux-capabilities)
- [Docker security — Docker Docs](https://docs.docker.com/engine/security/)
- [capabilities(7) — Linux man page](https://man7.org/linux/man-pages/man7/capabilities.7.html)
