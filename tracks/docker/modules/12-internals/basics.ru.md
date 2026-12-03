---
title: "Внутреннее устройство Docker: основы"
lang: ru
track: docker
kind: module
doc: basics
slug: 12-internals
part: 3
tags: [docker,internals,namespaces,cgroups,overlayfs,runc,containerd,oci]
versions: "Docker Engine 29.6 (containerd image store, runc, cgroup v2)"
status: draft
updated: 2026-12-03
---

# Внутреннее устройство Docker: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [модуль 01](../01-containers-and-docker/expert.ru.md#внутреннее-устройство). Вывод — из реальных запусков (Docker Engine 29.6 на Docker Desktop, WSL2).

## Компоненты

| Компонент | Роль |
|---|---|
| `docker` (CLI) | отправляет команды по API |
| `dockerd` | демон: образы, сети, тома, API |
| `containerd` | управляет жизненным циклом контейнеров и хранилищем образов |
| `runc` | создаёт namespaces и cgroups и запускает процесс (эталонный рантайм OCI) |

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

- `runtime=runc` — рантайм по умолчанию; `cgroup=2` — cgroups v2; `storage=overlayfs` — в нашем окружении образы хранит containerd с снапшоттером `overlayfs`.
- В контейнере видны десять ссылок в `/proc/self/ns`: `cgroup ipc mnt net pid pid_for_children time time_for_children user uts`.
- `/proc/self/cgroup` внутри показывает `0::/`: контейнер видит свою cgroup как корень.
- Корневая файловая система контейнера — `overlay`: слои образа только для чтения плюс записываемый слой.

## Что это значит на практике

- Изоляция — свойство ядра, не гостевой ОС ([модуль 01](../01-containers-and-docker/basics.ru.md#что-видит-процесс-внутри)).
- Лимиты ресурсов — файлы cgroup ([модуль 01](../01-containers-and-docker/advanced.ru.md#лимиты-ресурсов)).
- Слои образа и записываемый слой — overlayfs ([модуль 02](../02-images-and-registries/expert.ru.md#внутреннее-устройство)).

## Типичные ошибки новичков

- ❌ Считать Docker «виртуальной машиной» → ✅ процессы на общем ядре.
- ❌ Путать `dockerd` и `containerd` → ✅ первый — API и сети, второй — исполнение и образы.
- ❌ Ожидать одинаковое поведение на Windows/macOS и Linux → ✅ там контейнеры в Linux-VM.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [01 · Контейнеры и Docker](../01-containers-and-docker/expert.ru.md)

## Источники

- [Docker Engine overview — Docker Docs](https://docs.docker.com/engine/)
- [containerd — документация](https://containerd.io/docs/)
- [runc — репозиторий](https://github.com/opencontainers/runc)
