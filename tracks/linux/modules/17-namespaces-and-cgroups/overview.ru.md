---
title: "Namespaces и cgroups"
lang: ru
track: linux
kind: module
doc: overview
slug: 17-namespaces-and-cgroups
part: 3
levels: [1, 2, 3, 4]
tags: [namespaces, cgroups, containers, isolation]
versions: "Ubuntu 26.04, util-linux, cgroup v2"
status: draft
updated: 2026-12-28
---

# Namespaces и cgroups

🌐 **Русский** · [English](overview.en.md)

> Модуль: два механизма ядра, на которых построены контейнеры, — изоляция (namespaces) и ограничение ресурсов (cgroups).

## Коротко

**Контейнер — это обычный процесс**, которому показывают ограниченную картину системы. **Namespaces** отвечают на вопрос «что процесс видит»: свои PID, сеть, точки монтирования, имя хоста, пользователи. **Cgroups** отвечают на вопрос «сколько ему можно»: память, CPU, число процессов, ввод-вывод. Docker и Kubernetes настраивают эти механизмы за вас; `resources.limits` в Kubernetes превращаются в значения cgroup.

## Ключевые идеи

- Namespace изолирует один вид ресурса; их восемь.
- `unshare` создаёт namespace, `nsenter` входит в существующий.
- cgroup v2 — одно дерево каталогов в `/sys/fs/cgroup`.
- Превышение `memory.max` приводит к OOM внутри группы.
- `cpu.max` не убивает, а притормаживает.
- Изоляция не равна виртуальной машине: ядро общее.

## Минимальный пример

```console
$ unshare --pid --fork --mount-proc ps -o pid,comm
    PID COMMAND
      1 ps
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| Ограничить память сервиса | `MemoryMax=` в systemd |
| Запустить приложение изолированно | Docker, Podman |
| Отладить сеть контейнера | `nsenter --net` |
| Нужна изоляция ядра | виртуальная машина |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | что изолируют namespaces и ограничивают cgroups |
| [2. Продвинутая теория](advanced.ru.md) | unshare, nsenter, лимиты cgroup v2, user namespaces |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn linux 17-namespaces-and-cgroups level 5` |
| 6. Тесты | пока не создан — `/learn linux 17-namespaces-and-cgroups level 6` |

## Связанные материалы

- [06 · Процессы и сигналы](../../modules/06-processes/overview.ru.md)
- [11 · systemd](../../modules/11-systemd/overview.ru.md)
- [Kubernetes: ресурсы и QoS](../../../kubernetes/modules/11-probes-and-resources/overview.ru.md)
- [Docker: основы контейнеров](../../../docker/modules/01-containers-and-docker/overview.ru.md)
