---
title: "Внутреннее устройство Docker: экспертный уровень"
lang: ru
track: docker
kind: module
doc: expert
slug: 12-internals
part: 3
tags: [docker,internals,namespaces,cgroups,overlayfs,runc,containerd,oci]
versions: "Docker Engine 29.6 (containerd image store, runc, cgroup v2)"
status: draft
updated: 2026-12-03
---

# Внутреннее устройство Docker: экспертный уровень

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Версии: Docker Engine 29.6, runc, containerd, cgroup v2.

## Справочник

| Ядерный механизм | Что даёт | Где виден |
|---|---|---|
| `pid` namespace | своя нумерация процессов | `ps` внутри |
| `net` namespace | свои интерфейсы и маршруты | `ip addr`, `/proc/self/ns/net` |
| `mnt` namespace | свои точки монтирования | `/proc/self/mountinfo` |
| `uts` namespace | своё имя хоста | `hostname` |
| `ipc`, `time`, `cgroup`, `user` | изоляция IPC, времени, вида cgroup, UID | `/proc/self/ns` |
| cgroups v2 | учёт и лимиты CPU, памяти, I/O | `/sys/fs/cgroup` |
| overlayfs | слоистая ФС | `mountinfo` |
| capabilities | дробление прав root | `CapEff` |
| seccomp | фильтр системных вызовов | отказ `Operation not permitted` |

| Спецификация OCI | Что описывает |
|---|---|
| Image Spec | формат образа: манифест, конфигурация, слои |
| Runtime Spec | конфигурация контейнера и жизненный цикл для рантайма |
| Distribution Spec | HTTP API реестра |

## Внутреннее устройство

- **Конфигурация рантайма:** `containerd` формирует OCI-спецификацию (JSON: namespaces, cgroup, монтирования, capabilities, seccomp) и передаёт `runc`.
- **Образ → rootfs:** слои распаковываются снапшоттером и объединяются overlayfs (lowerdir — слои образа, upperdir — записываемый слой).
- **shim:** между `containerd` и `runc` работает небольшой процесс-посредник, позволяющий перезапускать демон без остановки контейнеров.
- **Другие рантаймы:** gVisor, Kata Containers подменяют `runc`, усиливая изоляцию.

## Подвохи

### 1. «Контейнер» в ядре не объект

В ядре нет сущности «контейнер»: это набор namespaces, cgroup и ограничений на обычном процессе.

### 2. Видимость cgroup

Внутри контейнера `/proc/self/cgroup` показывает `0::/`, но на хосте это путь под иерархией Docker.

### 3. Хранилище зависит от версии

Драйвер хранения (`overlay2` или containerd-снапшоттер) зависит от версии и настроек Docker.

### 4. Общее ядро

Уязвимость ядра затрагивает все контейнеры хоста; для сильной изоляции — VM или sandbox-рантаймы.

### 5. Docker Desktop

На Windows и macOS команды ядра видны внутри VM, а не на хосте.

## Компромиссы и альтернативы

- **runc или gVisor/Kata:** скорость и совместимость против изоляции.
- **Docker или Podman/containerd напрямую:** удобство и экосистема против минимализма и отсутствия демона.
- **overlayfs или другие снапшоттеры:** производительность и поддержка.

## Вопросы с собеседований

<details><summary>1. Из каких компонентов состоит Docker?</summary>

CLI `docker`, демон `dockerd`, менеджер `containerd` и рантайм `runc`.

→ [Основы](basics.ru.md#компоненты)

</details>

<details><summary>2. Что делает `runc`?</summary>

Создаёт namespaces и cgroup по спецификации OCI и запускает процесс контейнера.

→ [Продвинутый](advanced.ru.md#жизненный-цикл-запуска)

</details>

<details><summary>3. Какие namespaces есть у контейнера?</summary>

`cgroup`, `ipc`, `mnt`, `net`, `pid`, `time`, `user`, `uts` (и `*_for_children`).

→ [Основы](basics.ru.md#компоненты)

</details>

<details><summary>4. Что показывает `/proc/self/cgroup` внутри контейнера на cgroup v2?</summary>

`0::/` — корень своей cgroup.

→ [Основы](basics.ru.md#компоненты)

</details>

<details><summary>5. Какая файловая система у корня контейнера?</summary>

`overlay` (overlayfs): слои образа только для чтения плюс записываемый слой.

→ [Основы](basics.ru.md#компоненты)

</details>

<details><summary>6. Как два контейнера разделяют сеть?</summary>

`--network container:имя` — общее net-пространство имён; `uts` остаётся разным.

→ [Продвинутый](advanced.ru.md#общие-пространства-имён)

</details>

<details><summary>7. Почему `unshare` не работает в обычном контейнере?</summary>

Нет `CAP_SYS_ADMIN` и профиль seccomp запрещает вызов; в одноразовом `--privileged` работает.

→ [Продвинутый](advanced.ru.md#создание-namespace-вручную-unshare)

</details>

<details><summary>8. Что такое OCI?</summary>

Открытые спецификации: формат образа, рантайм и распространение образов.

→ [Экспертный](expert.ru.md#справочник)

</details>

<details><summary>9. Где хранятся образы в Docker 29?</summary>

В нашем окружении — в хранилище containerd (`storage=overlayfs`).

→ [Основы](basics.ru.md#компоненты)

</details>

<details><summary>10. Почему на Windows `uname -s` в контейнере — Linux?</summary>

Docker Desktop запускает контейнеры в Linux-VM (WSL2), ядро общее с VM.

→ [Основы](basics.ru.md#типичные-ошибки-новичков)

</details>

## Связанные материалы

- Раньше: [основы](basics.ru.md), [продвинутая теория](advanced.ru.md)
- В Kubernetes: [Контейнеры](../../../kubernetes/modules/01-containers/overview.ru.md)
- Фундамент: [трек Linux](../../../linux/overview.ru.md)

## Источники

- [OCI Runtime Specification](https://github.com/opencontainers/runtime-spec/blob/main/spec.md)
- [OCI Image Format Specification](https://github.com/opencontainers/image-spec/blob/main/spec.md)
- [overlayfs — документация ядра Linux](https://docs.kernel.org/filesystems/overlayfs.html)
- [cgroups v2 — документация ядра Linux](https://docs.kernel.org/admin-guide/cgroup-v2.html)
