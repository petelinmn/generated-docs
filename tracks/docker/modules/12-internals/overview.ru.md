---
title: "Внутреннее устройство Docker"
lang: ru
track: docker
kind: module
doc: overview
slug: 12-internals
part: 3
levels: [1, 2, 3, 4]
tags: [docker,internals,namespaces,cgroups,overlayfs,runc,containerd,oci]
versions: "Docker Engine 29.6 (containerd image store, runc, cgroup v2)"
status: draft
updated: 2026-12-28
---

# Внутреннее устройство Docker

🌐 **Русский** · [English](overview.en.md)

> Контейнер — это процесс с набором пространств имён, группой cgroup и слоистой файловой системой; Docker лишь собирает всё это вместе.

## Коротко

Docker — это клиент, демон `dockerd`, менеджер `containerd` и низкоуровневый рантайм `runc`. Контейнер строится из четырёх кирпичей ядра Linux: **namespaces** (что процесс видит), **cgroups** (сколько ресурсов получает), **overlayfs** (слоистая файловая система) и **capabilities/seccomp** (что разрешено). Формат образов и рантайма стандартизирован OCI.

## Ключевые идеи

- **Архитектура:** `docker` (CLI) → `dockerd` → `containerd` → `runc`.
- **Namespaces:** у процесса контейнера свои `pid`, `net`, `mnt`, `uts`, `ipc`, `user`, `cgroup`, `time`.
- **cgroups v2:** единая иерархия; изнутри контейнера процесс видит корень (`0::/`).
- **overlayfs:** корневая ФС контейнера — `overlay` из слоёв образа и записываемого слоя.
- **Совместное использование namespace:** `--network container:имя` — общий `net`.
- **OCI:** спецификации образа, рантайма и распространения.

## Минимальный пример

```console
$ docker info --format 'storage={{.Driver}} runtime={{.DefaultRuntime}} cgroup={{.CgroupVersion}} os={{.OSType}}'
storage=overlayfs runtime=runc cgroup=2 os=linux
$ docker run --rm alpine:3.20 ls /proc/self/ns   # namespaces of the container process
cgroup ipc mnt net pid pid_for_children time time_for_children user uts
$ docker run --rm alpine:3.20 cat /proc/self/cgroup
0::/
$ docker run --rm alpine:3.20 sh -c 'grep " / / " /proc/self/mountinfo | cut -d" " -f9'
overlay
```

Подробности — в [базовой теории](basics.ru.md).

## Когда нужно и когда нет

| Ситуация | Зачем знать устройство |
|---|---|
| Отладка «странного» поведения контейнера | понять, что изолировано, а что общее |
| Безопасность | границы изоляции и их слабые места |
| Выбор между Docker, Podman, containerd | понимание общих компонентов |

- ❌ Не полагайтесь на детали внутреннего устройства в прикладном коде: они зависят от версии.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | компоненты, namespaces, cgroups, overlayfs на практике |
| [2. Продвинутая теория](advanced.ru.md) | общие namespace, `unshare`, жизненный цикл запуска |
| [3. Экспертная теория](expert.ru.md) | справочник, OCI, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn docker 12-internals level 5` |
| 6. Тесты | пока не создан — `/learn docker 12-internals level 6` |

## Связанные материалы

- Раньше: [01 · Контейнеры и Docker](../01-containers-and-docker/overview.ru.md), [08 · Оптимизация и безопасность образов](../08-image-optimization-and-security/overview.ru.md)
- Фундамент: [трек Linux](../../../linux/overview.ru.md)
- В Kubernetes: [Контейнеры](../../../kubernetes/modules/01-containers/overview.ru.md)
- [dive](../../tools/dive/overview.ru.md)
