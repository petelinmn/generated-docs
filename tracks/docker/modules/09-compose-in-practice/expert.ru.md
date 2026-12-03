---
title: "Compose на практике: экспертный уровень"
lang: ru
track: docker
kind: module
doc: expert
slug: 09-compose-in-practice
part: 2
tags: [docker,docker-compose,healthcheck,profiles,env-file,override]
versions: "Docker Compose 5.3, Compose Specification, Docker Engine 29.6"
status: draft
updated: 2026-12-03
---

# Compose на практике: экспертный уровень

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Версии: Docker Compose 5.3, Compose Specification.

## Справочник

| Ключ | Назначение |
|---|---|
| `healthcheck.test` | `["CMD", …]` или `["CMD-SHELL", "…"]` |
| `healthcheck.interval`, `timeout`, `retries`, `start_period` | параметры проверки |
| `depends_on.<svc>.condition` | `service_started`, `service_healthy`, `service_completed_successfully` |
| `profiles` | группы запуска |
| `env_file`, `environment` | переменные контейнера |
| `secrets`, `configs` | секреты и конфигурации как файлы |
| `include`, `extends` | повторное использование файлов и сервисов |
| `deploy.resources` | лимиты и резервы |
| `restart` | `no`, `always`, `on-failure`, `unless-stopped` |

| Переменная | Назначение |
|---|---|
| `COMPOSE_PROJECT_NAME` | имя проекта |
| `COMPOSE_FILE` | список файлов |
| `COMPOSE_PROFILES` | активные профили |

## Внутреннее устройство

- **Подстановка** переменных в `compose.yaml` делает сам Compose до отправки в Engine; переменные внутри контейнера — отдельный механизм (`environment`).
- **Здоровье:** Docker Engine периодически выполняет команду в контейнере; статус `starting`/`healthy`/`unhealthy` виден в `docker ps` и используется условием `service_healthy`.
- **Слияние файлов:** последующий файл перекрывает ключи предыдущего; списки (например, `ports`) объединяются, скаляры заменяются.
- **Профили:** сервисы без профилей запускаются всегда; с профилем — только если профиль активен.

## Подвохи

### 1. `service_healthy` без `healthcheck`

Если у зависимости нет проверки здоровья, условие нельзя выполнить: `up` завершается ошибкой `dependency failed to start: container … has no healthcheck configured`.

### 2. Проверка здоровья внутри контейнера

Команда `healthcheck` выполняется внутри контейнера: нужны утилиты (`wget`, `curl`) в образе.

### 3. `$` в значениях

Одиночный `$` воспринимается как подстановка Compose; для литерала — `$$`.

### 4. Порядок файлов

Меняется результат: `-f a -f b` и `-f b -f a` не равны.

### 5. Профили и `depends_on`

Если `b` зависит от сервиса `a` с неактивным профилем, `up` выдаёт `service "b" depends on undefined service "a": invalid compose project` (проверено в нашем запуске).

## Компромиссы и альтернативы

- **Секреты в Compose или внешнее хранилище:** простота против централизованного управления.
- **Один compose-файл или несколько:** прозрачность против гибкости под окружения.
- **Compose или Kubernetes:** одиночный хост против кластера.

## Вопросы с собеседований

<details><summary>1. Как дождаться готовности сервиса перед запуском зависимого?</summary>

`healthcheck` у сервиса и `depends_on: {сервис: {condition: service_healthy}}` у зависимого.

→ [Основы](basics.ru.md#запуск-и-результаты)

</details>

<details><summary>2. Зачем `$$` в `command`?</summary>

Compose подставляет `${…}` сам; `$$` передаёт одиночный `$` оболочке контейнера.

→ [Основы](basics.ru.md#проект-с-проверкой-здоровья-переменными-и-профилем)

</details>

<details><summary>3. Какой приоритет у переменных оболочки и `.env`?</summary>

У оболочки выше: `GREETING=shell` перекрыл значение из `.env`.

→ [Основы](basics.ru.md#запуск-и-результаты)

</details>

<details><summary>4. Как включить профиль?</summary>

`docker compose --profile debug up` (или переменная `COMPOSE_PROFILES`).

→ [Основы](basics.ru.md#запуск-и-результаты)

</details>

<details><summary>5. Когда читается `compose.override.yaml`?</summary>

Автоматически вместе с `compose.yaml`, если не заданы явные `-f`.

→ [Основы](basics.ru.md#проект-с-проверкой-здоровья-переменными-и-профилем)

</details>

<details><summary>6. Как проверить итоговую конфигурацию?</summary>

`docker compose config`: слияние файлов, подстановка переменных, профили.

→ [Основы](basics.ru.md#запуск-и-результаты)

</details>

<details><summary>7. Чем `secrets` лучше `environment`?</summary>

Секрет монтируется как файл в `/run/secrets`, не виден в переменных окружения и `inspect`.

→ [Продвинутый](advanced.ru.md#секреты-и-конфигурации)

</details>

<details><summary>8. Как объединить несколько compose-файлов?</summary>

`-f a.yaml -f b.yaml`, `include:` или `extends:`; поздние перекрывают ранние.

→ [Продвинутый](advanced.ru.md#несколько-файлов-и-include)

</details>

<details><summary>9. Что делает `restart: unless-stopped` в Compose?</summary>

Перезапускает контейнер после сбоя и перезапуска демона, но не после ручной остановки.

→ [Продвинутый](advanced.ru.md#ресурсы-и-перезапуск)

</details>

<details><summary>10. Подвох: `up -d client` завершился, а `client` в состоянии `exited`. Это ошибка?</summary>

Нет: команда-однократка закончила работу; код выхода смотрите в `docker compose ps -a`.

→ [Основы](basics.ru.md#запуск-и-результаты)

</details>

## Связанные материалы

- Раньше: [основы](basics.ru.md), [продвинутая теория](advanced.ru.md)
- В Kubernetes: [Пробы и ресурсы](../../../kubernetes/modules/11-probes-and-resources/overview.ru.md)

## Источники

- [Compose Specification — services](https://docs.docker.com/reference/compose-file/services/)
- [Healthcheck — Dockerfile reference](https://docs.docker.com/reference/dockerfile/#healthcheck)
- [Pre-defined environment variables — Docker Docs](https://docs.docker.com/compose/how-tos/environment-variables/envvars/)
