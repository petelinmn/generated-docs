---
title: "Безопасность Docker: углублённо"
lang: ru
track: docker
kind: module
doc: overview
slug: 13-security-deep-dive
part: 3
levels: [1, 2, 3, 4]
tags: [docker,security,seccomp,no-new-privileges,pids-limit,least-privilege,docker-socket,threat-model]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2)"
status: draft
updated: 2026-12-28
---

# Безопасность Docker: углублённо

🌐 **Русский** · [English](overview.en.md)

> Безопасность контейнера — это несколько независимых барьеров; сильная защита собирается из них, а не из одного флага.

## Коротко

Контейнер делит ядро с хостом, поэтому безопасность строится как **эшелонированная защита** (defense in depth): непривилегированный пользователь, минимум capabilities, профиль seccomp, `no-new-privileges`, лимиты процессов и памяти, файловая система только для чтения, безопасная сеть и чистая цепочка поставки образов. Модуль [08](../08-image-optimization-and-security/overview.ru.md) дал основу; здесь — модель угроз и тонкие места.

## Ключевые идеи

- **Модель угроз:** что защищаем и от кого (взломанное приложение, вредоносный образ, соседний контейнер).
- **Seccomp:** фильтр системных вызовов; в нашем запуске режим `2` (фильтр включён).
- **`no-new-privileges`:** флаг ядра `NoNewPrivs` меняется с `0` на `1`.
- **Лимит процессов:** `--pids-limit` останавливает «форк-бомбу».
- **Порты < 1024:** в контейнерах sysctl `ip_unprivileged_port_start` равен `0`, поэтому не-root может занять порт 80.
- **`docker.sock` и `--privileged`:** практически отдают хост.

## Минимальный пример

```console
$ docker run --rm alpine:3.20 grep NoNewPrivs /proc/self/status
NoNewPrivs:	0
$ docker run --rm --security-opt no-new-privileges alpine:3.20 grep NoNewPrivs /proc/self/status
NoNewPrivs:	1
$ docker run --rm alpine:3.20 grep Seccomp: /proc/self/status
Seccomp:	2
```

Подробности — в [базовой теории](basics.ru.md).

## Когда нужно и когда нет

| Ситуация | Что делать |
|---|---|
| Любой сервис, доступный извне | всё из модуля |
| Выполнение чужого кода | sandbox-рантайм (gVisor, Kata) или VM |
| Локальная разработка | достаточно не-root и без `--privileged` |

- ❌ Не считайте контейнер границей безопасности уровня виртуальной машины.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | модель угроз, `no-new-privileges`, seccomp, лимит процессов |
| [2. Продвинутая теория](advanced.ru.md) | порты и пользователи, `docker.sock`, секреты, цепочка поставки |
| [3. Экспертная теория](expert.ru.md) | справочник, внутренние механизмы, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn docker 13-security-deep-dive level 5` |
| 6. Тесты | пока не создан — `/learn docker 13-security-deep-dive level 6` |

## Связанные материалы

- Раньше: [08 · Оптимизация и безопасность образов](../08-image-optimization-and-security/overview.ru.md), [12 · Внутреннее устройство](../12-internals/overview.ru.md)
- Дальше: [14 · Диагностика проблем](../14-troubleshooting/overview.ru.md)
- В Kubernetes: [Безопасность](../../../kubernetes/modules/17-security/overview.ru.md)
- Дальше: [14](../14-troubleshooting/overview.ru.md), [15](../15-multi-platform-and-supply-chain/overview.ru.md)
- Основа: [Linux: пользователи и группы](../../../linux/modules/08-users-and-groups/overview.ru.md)
- Безопасность CI: [CI/CD: безопасность конвейера](../../../cicd/modules/14-pipeline-security/overview.ru.md)
- Как работает подпись образов: [цифровые подписи](../../../cryptography/modules/06-digital-signatures/overview.ru.md)
