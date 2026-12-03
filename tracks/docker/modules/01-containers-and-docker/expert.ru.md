---
title: "Контейнеры и Docker: экспертный уровень"
lang: ru
track: docker
kind: module
doc: expert
slug: 01-containers-and-docker
part: 1
tags: [docker,containers,namespaces,cgroups,docker-run,container-lifecycle]
versions: "Docker Engine 29.6 (checked on Docker Desktop, WSL2)"
status: draft
updated: 2026-12-03
---

# Контейнеры и Docker: экспертный уровень

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Версии: Docker Engine 29.6.

## Справочник

| Флаг `docker run` | Назначение | Значение по умолчанию |
|---|---|---|
| `-d` | фоновый режим | выкл. |
| `-it` | интерактивный терминал (stdin + tty) | выкл. |
| `--rm` | удалить контейнер после выхода | выкл. |
| `--name` | имя контейнера | случайное |
| `-e`, `--env-file` | переменные окружения | — |
| `-p хост:контейнер` | публикация порта | не публикуются |
| `--hostname` | имя хоста внутри | id контейнера |
| `--memory`, `--cpus` | лимиты ресурсов | без лимитов |
| `--restart` | политика перезапуска | `no` |
| `--entrypoint` | заменить ENTRYPOINT образа | из образа |
| `--init` | PID 1 — `docker-init`, пересылает сигналы и собирает зомби | выкл. |
| `--user` | пользователь внутри | из образа (часто root) |
| `--read-only` | корневая ФС только для чтения | выкл. |

| Команда | Назначение |
|---|---|
| `create`, `start`, `stop`, `kill`, `restart`, `pause` | жизненный цикл |
| `ps`, `inspect`, `top`, `stats`, `diff` | наблюдение |
| `logs`, `exec`, `cp`, `attach` | работа с работающим контейнером |
| `rm`, `container prune` | удаление |

Статусы контейнера (`State.Status`): `created`, `running`, `paused`, `restarting`, `removing`, `exited`, `dead`.

## Внутреннее устройство

- **Namespaces:** `pid` (свои номера процессов — внутри ваш процесс PID 1), `net` (свой сетевой стек), `mnt` (свои точки монтирования), `uts` (имя хоста — поэтому `--hostname` работает), `ipc`, `user`, `cgroup`.
- **cgroups:** иерархия, в которой ядро учитывает и ограничивает CPU, память, ввод-вывод. Флаги `--memory`/`--cpus` записываются в файлы `memory.max`/`cpu.max` (мы прочитали их изнутри контейнера).
- **Рантайм:** демон `dockerd` управляет образами и сетями, делегирует запуск `containerd`, а тот — низкоуровневому рантайму (`runc`), который создаёт namespaces и cgroups.
- **Файловая система:** образ — набор слоёв только для чтения, контейнер добавляет сверху записываемый слой (copy-on-write). См. [модуль 02](../02-images-and-registries/basics.ru.md).
- **Docker Desktop:** на Windows и macOS контейнеры работают в Linux-VM; поэтому `uname -s` — `Linux`.

## Подвохи

### 1. Контейнер завершился сразу

```console
$ docker run -d alpine:3.20 echo hi
```

`echo` выходит — контейнер `exited`. Чтобы контейнер «жил», главный процесс должен работать (`sleep`, сервер).

### 2. `docker stop` не мгновенен

Процесс PID 1 без обработчика SIGTERM игнорирует сигнал: Docker ждёт 10 с и шлёт SIGKILL (код 137). Исправления — см. [модуль 03](../03-dockerfile/advanced.ru.md): exec-форма, `--init`.

### 3. Имя контейнера занято

`docker run --name learn-x …` второй раз даёт конфликт имён, пока старый контейнер не удалён (`docker rm`).

### 4. Порт хоста занят

`-p 8080:80` падает, если 8080 уже используется (например, другим контейнером). Выберите другой порт хоста.

### 5. Ошибка в `docker rm` для работающего контейнера

Нужен `stop` или `rm -f`: без этого получите `container is running`.

## Компромиссы и альтернативы

- **Контейнер или ВМ:** скорость и плотность против изоляции.
- **Docker или Podman:** Podman работает без демона и по умолчанию без root; CLI почти совместим.
- **Один контейнер или несколько процессов:** по умолчанию один процесс на контейнер; несколько — через init или несколько контейнеров (модуль 06 · Compose).
- **Docker или Kubernetes:** Docker запускает контейнеры на одном хосте; Kubernetes оркестрирует их на кластере.

## Вопросы с собеседований

<details><summary>1. Чем контейнер отличается от виртуальной машины?</summary>

У контейнера нет собственного ядра: это изолированный процесс на ядре хоста. ВМ запускает гостевую ОС со своим ядром поверх гипервизора. Поэтому контейнер стартует быстрее и легче, но изоляция слабее.

→ [Основы](basics.ru.md)

</details>

<details><summary>2. Что даёт изоляцию в контейнере?</summary>

Пространства имён (pid, net, mnt, uts, ipc, user, cgroup) ограничивают, что процесс видит; cgroups ограничивают потребление ресурсов; плюс ограничения возможностей (capabilities), seccomp и AppArmor/SELinux.

→ [Справочник](expert.ru.md#справочник)

</details>

<details><summary>3. Когда контейнер завершается?</summary>

Когда завершается его главный процесс (PID 1). Если команда сразу выходит, контейнер сразу переходит в `exited`.

→ [Основы](basics.ru.md#фоновые-контейнеры-и-жизненный-цикл)

</details>

<details><summary>4. Что означает код выхода 137?</summary>

128 + 9: процесс убит SIGKILL — `docker kill`, таймаут `docker stop` или OOM killer.

→ [Продвинутый](advanced.ru.md#коды-выхода)

</details>

<details><summary>5. В чём разница между `docker run` и `docker exec`?</summary>

`run` создаёт новый контейнер из образа и запускает в нём команду; `exec` запускает дополнительную команду в уже работающем контейнере.

→ [Основы](basics.ru.md#фоновые-контейнеры-и-жизненный-цикл)

</details>

<details><summary>6. Подвох: `docker run -d alpine echo hi` — контейнер работает?</summary>

Нет. `echo` завершается сразу, контейнер переходит в `exited`; вывод останется в `docker logs`.

→ [Основы](basics.ru.md)

</details>

<details><summary>7. Что делает `docker stop`?</summary>

Посылает SIGTERM главному процессу, ждёт таймаут (10 с по умолчанию, `-t`), затем посылает SIGKILL.

→ [Основы](basics.ru.md#фоновые-контейнеры-и-жизненный-цикл)

</details>

<details><summary>8. Подвох: `uname -s` в контейнере на Windows печатает `Linux`. Почему?</summary>

Docker Desktop запускает контейнеры в Linux-VM (WSL2), и контейнеры используют её ядро.

→ [Основы](basics.ru.md#что-видит-процесс-внутри)

</details>

<details><summary>9. Чем `--restart unless-stopped` отличается от `always`?</summary>

Оба перезапускают контейнер после сбоя и после перезапуска демона, но `unless-stopped` не поднимает контейнер, который был остановлен вручную.

→ [Продвинутый](advanced.ru.md#политики-перезапуска)

</details>

<details><summary>10. Сохраняются ли файлы, записанные в контейнер, после его удаления?</summary>

Нет: записываемый слой удаляется вместе с контейнером. Для данных нужны тома или bind mount.

→ [Продвинутый](advanced.ru.md#эфемерность-и-чистка)

</details>

<details><summary>11. Что значит `-p 8080:80`?</summary>

Порт 8080 хоста пробрасывается на порт 80 контейнера. Формат — `хост:контейнер`.

→ [Основы](basics.ru.md#публикация-портов)

</details>

<details><summary>12. Как ограничить память контейнера и что будет при превышении?</summary>

`--memory=64m`: ядро выставляет `memory.max` в cgroup; при превышении процесс убивается OOM killer, код выхода 137.

→ [Продвинутый](advanced.ru.md#лимиты-ресурсов)

</details>

## Связанные материалы

- Раньше: [основы](basics.ru.md), [продвинутая теория](advanced.ru.md)
- В Kubernetes: [Контейнеры](../../../kubernetes/modules/01-containers/overview.ru.md)
- Фундамент: [трек Linux](../../../linux/overview.ru.md)

## Источники

- [Docker Engine overview — Docker Docs](https://docs.docker.com/engine/)
- [Resource constraints — Docker Docs](https://docs.docker.com/engine/containers/resource_constraints/)
- [namespaces(7) — Linux man page](https://man7.org/linux/man-pages/man7/namespaces.7.html)
- [cgroups(7) — Linux man page](https://man7.org/linux/man-pages/man7/cgroups.7.html)
