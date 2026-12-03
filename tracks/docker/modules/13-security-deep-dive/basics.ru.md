---
title: "Безопасность Docker: основы углублённого курса"
lang: ru
track: docker
kind: module
doc: basics
slug: 13-security-deep-dive
part: 3
tags: [docker,security,seccomp,no-new-privileges,pids-limit,least-privilege,docker-socket,threat-model]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2)"
status: draft
updated: 2026-12-03
---

# Безопасность Docker: основы углублённого курса

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [модуль 08](../08-image-optimization-and-security/advanced.ru.md). Вывод — из реальных запусков (Docker Desktop, WSL2).

## Модель угроз

| Угроза | Основные меры |
|---|---|
| Взломанное приложение внутри контейнера | не root, `--cap-drop ALL`, `--read-only`, `no-new-privileges` |
| Выход из контейнера через ядро | актуальное ядро, seccomp, sandbox-рантайм |
| Вредоносный или уязвимый образ | проверенные источники, закрепление по дайджесту, сканирование |
| Исчерпание ресурсов соседом | `--memory`, `--cpus`, `--pids-limit` |
| Утечка секретов | секреты сборки и запуска, не `ENV` |

## no-new-privileges и seccomp

```console
$ docker run --rm alpine:3.20 grep NoNewPrivs /proc/self/status
NoNewPrivs:	0
$ docker run --rm --security-opt no-new-privileges alpine:3.20 grep NoNewPrivs /proc/self/status
NoNewPrivs:	1
$ docker run --rm alpine:3.20 grep Seccomp: /proc/self/status
Seccomp:	2
```

- `NoNewPrivs` равен `0`, пока не включён `--security-opt no-new-privileges`; после этого процесс и его потомки не могут получить больше прав (например, через setuid-программы).
- `Seccomp: 2` означает, что к процессу применён фильтр системных вызовов: у Docker есть профиль по умолчанию, блокирующий опасные вызовы.

## Лимит процессов

```console
$ docker run --rm --pids-limit 20 alpine:3.20 sh -c 'for i in $(seq 1 40); do sleep 2 & done; wait' 2>&1 | grep -c -i "resource temporarily"
1
```

С `--pids-limit 20` оболочка не смогла породить 40 процессов: появились сообщения `Resource temporarily unavailable`. Лимит защищает хост от «форк-бомбы» в контейнере.

## Типичные ошибки новичков

- ❌ Считать, что достаточно одного флага → ✅ несколько барьеров вместе.
- ❌ Оставлять профили безопасности «по умолчанию» отключёнными из-за мелкой проблемы → ✅ найдите конкретный вызов и разрешите только его.
- ❌ Не ставить лимиты → ✅ память, CPU, процессы.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [08 · Оптимизация и безопасность образов](../08-image-optimization-and-security/basics.ru.md)

## Источники

- [Docker security — Docker Docs](https://docs.docker.com/engine/security/)
- [Seccomp security profiles — Docker Docs](https://docs.docker.com/engine/security/seccomp/)
- [no_new_privs — документация ядра Linux](https://docs.kernel.org/userspace-api/no_new_privs.html)
