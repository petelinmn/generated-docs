---
title: "Диагностика проблем Docker: экспертный уровень"
lang: ru
track: docker
kind: module
doc: expert
slug: 14-troubleshooting
part: 3
tags: [docker,troubleshooting,debugging,docker-logs,docker-inspect,oom,exit-codes,docker-events]
versions: "Docker Engine 29.6"
status: draft
updated: 2026-12-03
---

# Диагностика проблем Docker: экспертный уровень

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Версии: Docker Engine 29.6.

## Справочник

| Команда | Что показывает |
|---|---|
| `docker ps -a` | все контейнеры и статус |
| `docker logs [--tail] [-f] [--since]` | вывод главного процесса |
| `docker inspect -f '{{…}}'` | `State.ExitCode`, `State.OOMKilled`, `State.Health`, `HostConfig`, `NetworkSettings` |
| `docker top` | процессы контейнера |
| `docker stats [--no-stream]` | CPU, память, сеть |
| `docker diff` | изменения файловой системы |
| `docker events` | события демона |
| `docker system df` | использование диска |
| `docker exec -it … sh` | оболочка в запущенном контейнере |
| `docker run --rm -it --entrypoint sh образ` | оболочка в образе |
| `docker port` | опубликованные порты |
| `docker network inspect` | подключённые контейнеры и адреса |

Чек-лист: код выхода → логи → `OOMKilled` → конфигурация (`inspect`) → сеть → тома → ресурсы хоста.

## Внутреннее устройство

- **Состояние контейнера** хранится в Engine; `inspect` выдаёт его JSON.
- **OOM:** ядро убивает процесс при превышении `memory.max` в cgroup; Engine фиксирует признак `OOMKilled`.
- **Логи:** драйвер (`json-file` по умолчанию) хранит stdout/stderr отдельно от файловой системы контейнера.
- **События:** Engine публикует поток событий (create, start, die, oom и т. д.).

## Подвохи

### 1. Код 137 не всегда OOM

Это и `kill`, и таймаут `stop`; проверяйте `OOMKilled`.

### 2. Логи пропадают при `docker rm`

Для сохранения логов используйте внешний сборщик.

### 3. `Created` после ошибки сети

Контейнер создан, но не запущен: ошибка при настройке сети; удалите его.

### 4. Диагностика на Docker Desktop

Файлы Docker внутри VM: путь `/var/lib/docker` не виден на хосте Windows.

### 5. Ограничения `exec`

Для образов без оболочки (`scratch`, distroless) `exec sh` не работает; используйте отладочный образ или `docker cp`.

## Компромиссы и альтернативы

- **Отладочные образы или шелл в продакшене:** удобство против поверхности атаки.
- **Логи в Docker или внешний сборщик:** простота против долговременного хранения.
- **Ручная диагностика или мониторинг:** скорость расследования против автоматизации.

## Вопросы с собеседований

<details><summary>1. Контейнер сразу `Exited`. Что делать?</summary>

`docker ps -a` (код), `docker logs` (причина), `docker inspect` (`ExitCode`, `OOMKilled`), затем воспроизвести с оболочкой.

→ [Основы](basics.ru.md#алгоритм)

</details>

<details><summary>2. Как заглянуть внутрь образа, если контейнер падает при старте?</summary>

Запустить образ с другой командой: `docker run --rm -it --entrypoint sh образ`.

→ [Основы](basics.ru.md#контейнер-упал-статус-логи-код-выхода)

</details>

<details><summary>3. Что значит код 137 и как отличить OOM?</summary>

137 = SIGKILL; OOM подтверждает `docker inspect -f '{{.State.OOMKilled}}'`.

→ [Продвинутый](advanced.ru.md#нехватка-памяти-oom)

</details>

<details><summary>4. Можно ли читать логи остановленного контейнера?</summary>

Да, `docker logs` работает для остановленных (пока контейнер не удалён).

→ [Основы](basics.ru.md#контейнер-упал-статус-логи-код-выхода)

</details>

<details><summary>5. Почему `docker exec` в упавший контейнер не работает?</summary>

`exec` выполняется в запущенном контейнере; у остановленного нет процессов.

→ [Основы](basics.ru.md#контейнер-упал-статус-логи-код-выхода)

</details>

<details><summary>6. Что означает `port is already allocated`?</summary>

Порт хоста уже занят другим процессом или контейнером; выберите другой порт.

→ [Продвинутый](advanced.ru.md#конфликты-портов-и-имён)

</details>

<details><summary>7. Что остаётся после неудачного `docker run` из-за порта?</summary>

Контейнер в состоянии `Created`; его нужно удалить.

→ [Продвинутый](advanced.ru.md#конфликты-портов-и-имён)

</details>

<details><summary>8. Как узнать, что занимает диск?</summary>

`docker system df` по категориям (Images, Containers, Local Volumes, Build Cache).

→ [Продвинутый](advanced.ru.md#события-и-место-на-диске)

</details>

<details><summary>9. Как увидеть события демона?</summary>

`docker events` с фильтрами по типу, событию и времени.

→ [Продвинутый](advanced.ru.md#события-и-место-на-диске)

</details>

<details><summary>10. Приложение «не видит» соседнее по имени. Куда смотреть?</summary>

Сеть: имена разрешаются только в пользовательской сети (см. модуль 05).

→ [Экспертный](expert.ru.md#справочник)

</details>

## Связанные материалы

- Раньше: [основы](basics.ru.md), [продвинутая теория](advanced.ru.md)
- В Kubernetes: [Диагностика](../../../kubernetes/modules/21-troubleshooting/overview.ru.md)

## Источники

- [docker container inspect — Docker Docs](https://docs.docker.com/reference/cli/docker/container/inspect/)
- [docker events — Docker Docs](https://docs.docker.com/reference/cli/docker/system/events/)
- [Troubleshoot Docker Engine — Docker Docs](https://docs.docker.com/engine/daemon/troubleshoot/)
