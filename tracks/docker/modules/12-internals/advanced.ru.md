---
title: "Внутреннее устройство Docker: продвинутый уровень"
lang: ru
track: docker
kind: module
doc: advanced
slug: 12-internals
part: 3
tags: [docker,internals,namespaces,cgroups,overlayfs,runc,containerd,oci]
versions: "Docker Engine 29.6 (containerd image store, runc, cgroup v2)"
status: draft
updated: 2026-12-28
---

# Внутреннее устройство Docker: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [основы](basics.ru.md). Вывод — из реальных запусков.

## Общие пространства имён

```console
$ docker run -d --name learn-a alpine:3.20 sleep 300
$ docker run -d --name learn-b --network container:learn-a alpine:3.20 sleep 300
$ # compare readlink /proc/self/ns/net and /proc/self/ns/uts inside both containers
net namespace: same
uts namespace: different
```

Флаг `--network container:learn-a` запускает второй контейнер в том же сетевом пространстве имён: обе ссылки `/proc/self/ns/net` совпали, а `uts` у контейнеров разные (у каждого своё имя хоста). Так работают «sidecar»-контейнеры, а в Kubernetes — контейнеры одного пода делят сеть.

## Создание namespace вручную: unshare

```console
$ docker run --rm --privileged alpine:3.20 unshare --pid --fork --mount-proc ps   # disposable container only
PID USER TIME COMMAND
 1 root 0:00 ps
$ docker run --rm alpine:3.20 unshare --pid --fork ps   # without extra privileges
unshare: unshare(0x20000000): Operation not permitted
```

> ⚠️ Предупреждение: команда с `--privileged` запускалась в одноразовом контейнере; не используйте `--privileged` на общей машине.

`unshare --pid --fork --mount-proc` создаёт новое пространство имён PID: `ps` увидел только себя (PID 1). Без дополнительных прав системный вызов `unshare` для создания namespace отклоняется (`Operation not permitted`): профиль seccomp и отсутствие возможности `CAP_SYS_ADMIN` защищают от этого. Это демонстрирует, что namespaces — обычные возможности ядра, а Docker лишь использует их и ограничивает доступ.

## Жизненный цикл запуска

1. `docker run` → запрос в API `dockerd`.
2. `dockerd` готовит образ (при необходимости загружает), сеть и тома.
3. `containerd` создаёт задачу и вызывает `runc`.
4. `runc` создаёт namespaces и cgroup, монтирует overlay, применяет лимиты, capabilities и seccomp, запускает процесс.
5. Главный процесс получает PID 1 в своём пространстве имён.

## Лучшие практики

- Для отладки заходите в namespace контейнера (`docker exec`), а не угадывайте.
- Не давайте контейнерам `SYS_ADMIN` и `--privileged`.
- Знайте различия Docker Desktop (Linux-VM) и Linux-хоста.

## Частые ошибки

- ❌ Считать, что `--privileged` безвреден → ✅ он снимает ключевые барьеры изоляции.
- ❌ Искать файлы контейнера на хосте Windows → ✅ они внутри VM.

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)

## Источники

- [namespaces(7) — Linux man page](https://man7.org/linux/man-pages/man7/namespaces.7.html)
- [unshare(1) — Linux man page](https://man7.org/linux/man-pages/man1/unshare.1.html)
- [Seccomp security profiles — Docker Docs](https://docs.docker.com/engine/security/seccomp/)
