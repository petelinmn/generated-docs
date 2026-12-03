---
title: "Безопасность Docker: экспертный уровень"
lang: ru
track: docker
kind: module
doc: expert
slug: 13-security-deep-dive
part: 3
tags: [docker,security,seccomp,no-new-privileges,pids-limit,least-privilege,docker-socket,threat-model]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2)"
status: draft
updated: 2026-12-03
---

# Безопасность Docker: экспертный уровень

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Версии: Docker Engine 29.6.

## Справочник

| Механизм | Флаг / настройка | Что проверить |
|---|---|---|
| Пользователь | `USER`, `--user` | `id` внутри |
| Capabilities | `--cap-drop`, `--cap-add` | `CapEff` |
| Seccomp | `--security-opt seccomp=…` | `Seccomp:` в `/proc/self/status` |
| AppArmor/SELinux | `--security-opt apparmor=…`, `label=…` | зависит от хоста |
| No new privileges | `--security-opt no-new-privileges` | `NoNewPrivs:` |
| Лимит процессов | `--pids-limit` | сообщения `Resource temporarily unavailable` |
| Ресурсы | `--memory`, `--cpus` | cgroup |
| ФС только чтение | `--read-only`, `--tmpfs` | запись даёт `Read-only file system` |
| User namespace | `userns-remap` (демон) | UID на хосте |
| Rootless | отдельный режим демона | демон без root |
| Sysctl | `--sysctl` | параметры в namespace |

## Внутреннее устройство

- **Seccomp-bpf:** ядро фильтрует системные вызовы программой BPF; профиль Docker по умолчанию — список разрешённых вызовов.
- **NoNewPrivs:** бит в состоянии процесса; наследуется потомками и необратим; блокирует повышение прав при `execve` setuid-файлов.
- **Capabilities:** набор битов в нескольких множествах (`CapEff`, `CapPrm`, `CapBnd` и др.); `--cap-drop ALL` очищает их.
- **Sysctl в net-namespace:** `ip_unprivileged_port_start` — параметр сетевого пространства имён, поэтому Docker задаёт его для контейнера.
- **Rootless и userns:** сопоставляют UID контейнера с непривилегированным UID хоста, уменьшая ущерб при выходе.

## Подвохи

### 1. Профили по умолчанию не панацея

Они блокируют не все опасные возможности; нужна многослойная защита.

### 2. Docker Desktop отличается

Результаты проверок seccomp/AppArmor на Docker Desktop (WSL2) могут отличаться от Linux-хоста; проверяйте на целевой платформе.

### 3. Порт < 1024 без capabilities

Это работает из-за sysctl контейнера, но может отличаться с `--network host` или в других рантаймах.

### 4. `--cap-add` без `--cap-drop`

Добавление к набору по умолчанию расширяет права; сначала `--cap-drop ALL`.

### 5. `--privileged`

Включает все capabilities, доступ к устройствам и снимает seccomp/AppArmor профили.

## Компромиссы и альтернативы

- **Rootless или обычный Docker:** безопасность хоста против полноты функций.
- **runc или gVisor/Kata:** скорость и совместимость против усиленной изоляции.
- **Строгие профили или простота:** защита против трудоёмкости.

## Вопросы с собеседований

<details><summary>1. Что такое эшелонированная защита?</summary>

Несколько независимых барьеров (не root, capabilities, seccomp, лимиты, read-only и т. д.): обход одного не открывает всё.

→ [Основы](basics.ru.md#модель-угроз)

</details>

<details><summary>2. Что делает `no-new-privileges`?</summary>

Включает у процесса флаг ядра `NoNewPrivs=1`: потомки не могут получить больше прав, например через setuid.

→ [Основы](basics.ru.md#no-new-privileges-и-seccomp)

</details>

<details><summary>3. Что значит `Seccomp: 2` в `/proc/self/status`?</summary>

К процессу применён фильтр seccomp (режим filter).

→ [Основы](basics.ru.md#no-new-privileges-и-seccomp)

</details>

<details><summary>4. Зачем `--pids-limit`?</summary>

Ограничивает число процессов в контейнере и защищает хост от «форк-бомбы».

→ [Основы](basics.ru.md#лимит-процессов)

</details>

<details><summary>5. Почему не-root процесс слушает порт 80 без capabilities?</summary>

Docker задаёт в контейнере `net.ipv4.ip_unprivileged_port_start=0`.

→ [Продвинутый](advanced.ru.md#не-root-и-привилегированные-порты)

</details>

<details><summary>6. Чем опасен `docker.sock` внутри контейнера?</summary>

Это доступ к API демона: можно запустить привилегированный контейнер с корнем хоста — эквивалент root на хосте.

→ [Продвинутый](advanced.ru.md#сокет-docker-и-привилегированный-режим)

</details>

<details><summary>7. Как безопаснее запускать Docker в CI?</summary>

Изолированный демон (DinD, rootless, удалённый builder) вместо проброса `docker.sock` хоста.

→ [Продвинутый](advanced.ru.md#сокет-docker-и-привилегированный-режим)

</details>

<details><summary>8. Достаточно ли отключить seccomp, чтобы `unshare` заработал?</summary>

Нет: нужна ещё `CAP_SYS_ADMIN`; барьеры независимы.

→ [Продвинутый](advanced.ru.md#что-не-отключает-seccomp-на-этом-окружении)

</details>

<details><summary>9. Когда контейнера недостаточно для изоляции?</summary>

При выполнении недоверенного кода: нужны sandbox-рантайм (gVisor, Kata) или виртуальная машина.

→ [Основы](basics.ru.md#модель-угроз)

</details>

<details><summary>10. Как защититься от вредоносных образов?</summary>

Доверенные источники, закрепление по дайджесту, сканирование, подписи и аттестации.

→ [Продвинутый](advanced.ru.md#секреты-и-цепочка-поставки)

</details>

## Связанные материалы

- Раньше: [основы](basics.ru.md), [продвинутая теория](advanced.ru.md)
- В Kubernetes: [Безопасность](../../../kubernetes/modules/17-security/overview.ru.md)
- Фундамент: [трек Linux](../../../linux/overview.ru.md)

## Источники

- [Seccomp security profiles — Docker Docs](https://docs.docker.com/engine/security/seccomp/)
- [Docker security — Docker Docs](https://docs.docker.com/engine/security/)
- [seccomp(2) — Linux man page](https://man7.org/linux/man-pages/man2/seccomp.2.html)
- [capabilities(7) — Linux man page](https://man7.org/linux/man-pages/man7/capabilities.7.html)
