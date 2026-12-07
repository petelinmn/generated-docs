---
title: "Namespaces и cgroups: экспертная теория"
lang: ru
track: linux
kind: module
doc: expert
slug: 17-namespaces-and-cgroups
part: 3
tags: [namespaces, cgroups, containers, isolation]
versions: "Ubuntu 26.04, util-linux, cgroup v2"
status: draft
updated: 2026-12-07
---

# Namespaces и cgroups: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Справочник файлов cgroup v2

| Файл | Назначение |
|---|---|
| `cgroup.procs` | процессы группы; запись PID переносит процесс |
| `cgroup.controllers`, `cgroup.subtree_control` | доступные и включённые для потомков контроллеры |
| `memory.current`, `memory.max`, `memory.high` | расход, жёсткий и мягкий лимит |
| `memory.min`, `memory.low` | защита памяти от вытеснения |
| `memory.events` | счётчики `high`, `max`, `oom`, `oom_kill` |
| `cpu.max`, `cpu.weight` | квота и относительный вес (по умолчанию 100) |
| `cpu.stat` | `usage_usec`, `nr_throttled`, `throttled_usec` |
| `pids.max`, `pids.current` | лимит и число задач |
| `io.max`, `io.weight` | ограничения ввода-вывода |
| `*.pressure` | PSI: сколько времени задачи ждали ресурс |

Системные вызовы: `clone`, `unshare`, `setns`.

## Внутреннее устройство

Контейнерный runtime делает по сути следующее: создаёт новые namespaces (`clone` с флагами), помещает процесс в cgroup с лимитами, меняет корень файловой системы (`pivot_root`) на слои образа, настраивает сеть (пара `veth`), сбрасывает capabilities, включает seccomp и выполняет `exec` приложения. Отдельного объекта «контейнер» в ядре нет.

## Подвохи

- **`unshare --pid` без `--fork`** не работает как ожидается: новый namespace достаётся только потомкам.
- **Без `--mount-proc`** `ps` читает старый `/proc` и показывает все процессы.
- **PID 1** не получает действия сигналов по умолчанию: без обработчика `SIGTERM` игнорируется.
- **`free` и `nproc` в контейнере** показывают хост, а не лимиты.
- **Группа с процессами не может включать контроллеры для потомков** (кроме корня).
- **Каталог cgroup удаляется `rmdir`**, только когда в нём нет процессов.
- **Throttling по CPU** увеличивает задержки даже при низкой средней загрузке.

## Компромиссы

- **Контейнеры** легче виртуальных машин, но делят ядро: уязвимость ядра затрагивает всех.
- **gVisor, Kata** усиливают изоляцию ценой производительности.
- **Жёсткий CPU-лимит** даёт предсказуемость, **вес** — использует простаивающие ядра.
- **cgroup v1** устарела; новые системы используют v2.

## Вопросы с собеседований

<details><summary>1. Чем namespaces отличаются от cgroups?</summary>

Первые ограничивают видимость, вторые — расход ресурсов.

→ [основы](basics.ru.md#виды-namespaces)

</details>

<details><summary>2. Какой namespace даёт свои порты?</summary>

`net`.

→ [основы](basics.ru.md#виды-namespaces)

</details>

<details><summary>3. Что видно в новом PID namespace?</summary>

Только процессы этого namespace, первый получает PID 1.

→ [основы](basics.ru.md#unshare)

</details>

<details><summary>4. Что означает код 137?</summary>

Процесс убит `SIGKILL`, часто из-за OOM.

→ [основы](basics.ru.md#cgroups)

</details>

<details><summary>5. Для чего `nsenter`?</summary>

Выполнить команду в namespaces другого процесса.

→ [продвинутая](advanced.ru.md#монтирование-и-вход-в-namespace)

</details>

<details><summary>6. На чём основаны rootless-контейнеры?</summary>

На user namespaces.

→ [продвинутая](advanced.ru.md#user-namespaces)

</details>

<details><summary>7. Что значит `cpu.max` = `50000 100000`?</summary>

Не больше половины одного ядра за период 100 мс.

→ [продвинутая](advanced.ru.md#лимиты-процессов-и-cpu)

</details>

<details><summary>8. Есть ли в ядре объект «контейнер»?</summary>

Нет: это сочетание namespaces, cgroups и других механизмов.

→ [эксперт](expert.ru.md#внутреннее-устройство)

</details>

<details><summary>9. Почему приложение с PID 1 не реагирует на `SIGTERM`?</summary>

Для PID 1 не действуют обработчики по умолчанию.

→ [эксперт](expert.ru.md#подвохи)

</details>

<details><summary>10. Зачем `--mount-proc`?</summary>

Чтобы `ps` видел новый `/proc`.

→ [эксперт](expert.ru.md#подвохи)

</details>

<details><summary>11. Главное отличие контейнера от VM?</summary>

Общее ядро.

→ [эксперт](expert.ru.md#компромиссы)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [06 · Процессы и сигналы](../../modules/06-processes/overview.ru.md)
- [11 · systemd](../../modules/11-systemd/overview.ru.md)
- [Kubernetes: ресурсы и QoS](../../../kubernetes/modules/11-probes-and-resources/overview.ru.md)
- [Docker: основы контейнеров](../../../docker/modules/01-containers-and-docker/overview.ru.md)

## Источники

- [namespaces(7)](https://man7.org/linux/man-pages/man7/namespaces.7.html)
- [cgroups(7)](https://man7.org/linux/man-pages/man7/cgroups.7.html)
- [unshare(1)](https://man7.org/linux/man-pages/man1/unshare.1.html)
- [nsenter(1)](https://man7.org/linux/man-pages/man1/nsenter.1.html)
- [Control Group v2](https://docs.kernel.org/admin-guide/cgroup-v2.html)
- [user_namespaces(7)](https://man7.org/linux/man-pages/man7/user_namespaces.7.html)
