---
title: "Docker Compose: экспертный уровень"
lang: ru
track: docker
kind: module
doc: expert
slug: 06-compose
part: 1
tags: [docker,docker-compose,compose-file,services,multi-container]
versions: "Docker Compose 5.3, Compose Specification, Docker Engine 29.6"
status: draft
updated: 2026-12-03
---

# Docker Compose: экспертный уровень

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Версии: Docker Compose 5.3, Compose Specification.

## Справочник

| Ключ сервиса | Назначение |
|---|---|
| `image`, `build` | образ или сборка |
| `command`, `entrypoint` | переопределить `CMD`/`ENTRYPOINT` образа |
| `environment`, `env_file` | переменные окружения |
| `ports`, `expose` | публикация и документирование портов |
| `volumes` | тома, bind mount, tmpfs |
| `networks` | подключение к сетям |
| `depends_on` | порядок и условия запуска |
| `healthcheck` | проверка здоровья |
| `restart` | политика перезапуска |
| `profiles` | группы запуска |
| `deploy.resources` | лимиты и резервы ресурсов |

| Команда | Назначение |
|---|---|
| `up`, `down`, `start`, `stop`, `restart` | жизненный цикл |
| `build`, `pull`, `push` | образы |
| `ps`, `logs`, `top`, `exec`, `run` | наблюдение и команды |
| `config`, `ls`, `cp`, `watch` | служебные |

Верхнеуровневые ключи: `name`, `services`, `networks`, `volumes`, `configs`, `secrets`, `include`.

## Внутреннее устройство

- **Compose** — клиент: он читает файл, строит модель проекта и вызывает API Docker Engine; своего демона у него нет.
- **Метки:** контейнеры получают метки `com.docker.compose.project`, `…service` и др.; по ним Compose находит ресурсы проекта (мы использовали эту метку в `docker ps --filter`).
- **Идемпотентность:** повторный `up` пересоздаёт только изменившиеся сервисы.
- **Имена:** `проект-сервис-номер` для контейнеров, `проект_сеть` и `проект_том` для сетей и томов.

## Подвохи

### 1. Тома после `down`

Без `-v` тома остаются: старые данные могут «воскреснуть» при следующем `up`.

### 2. Занятый порт

Если порт хоста занят, `up` завершится ошибкой; используйте переменную для порта.

### 3. `depends_on` без условия

Контейнер запустился — не значит, что сервис готов.

### 4. Изменение файла и `up`

Compose пересоздаёт сервисы с изменившейся конфигурацией, но не пересобирает образ без `--build`.

### 5. Имя проекта

Без `name:` имя берётся из папки; два проекта с одной папкой-именем конфликтуют.

## Компромиссы и альтернативы

- **Compose или Kubernetes:** простота и один хост против масштабирования и самовосстановления.
- **Compose или скрипты `docker run`:** декларативность и воспроизводимость против гибкости.
- **Compose в production:** возможен для небольших систем на одном хосте, но без распределения нагрузки между хостами.

## Вопросы с собеседований

<details><summary>1. Что такое проект Compose?</summary>

Набор сервисов, сети и томов под одним именем, созданный из compose-файла; имена ресурсов получают префикс проекта.

→ [Основы](basics.ru.md#жизненный-цикл-проекта)

</details>

<details><summary>2. Как сервисы Compose находят друг друга?</summary>

Compose создаёт пользовательскую сеть проекта, где работает DNS по имени сервиса.

→ [Основы](basics.ru.md#жизненный-цикл-проекта)

</details>

<details><summary>3. Что делает `depends_on` в короткой форме?</summary>

Задаёт порядок запуска, но не ждёт готовности сервиса.

→ [Продвинутый](advanced.ru.md#готовность-сервиса-healthcheck-и-depends_on)

</details>

<details><summary>4. Как дождаться готовности базы?</summary>

`healthcheck` у базы и `depends_on` с `condition: service_healthy`.

→ [Продвинутый](advanced.ru.md#готовность-сервиса-healthcheck-и-depends_on)

</details>

<details><summary>5. Чем `down` отличается от `down -v`?</summary>

`down` удаляет контейнеры и сети; `-v` ещё и тома проекта.

→ [Основы](basics.ru.md#жизненный-цикл-проекта)

</details>

<details><summary>6. Что такое профили?</summary>

Метки сервисов: сервис с `profiles` запускается только при включённом профиле.

→ [Продвинутый](advanced.ru.md#профили-и-override-файлы)

</details>

<details><summary>7. Как работает `compose.override.yaml`?</summary>

Читается автоматически вместе с `compose.yaml` и сливается с ним поверх основного файла.

→ [Продвинутый](advanced.ru.md#профили-и-override-файлы)

</details>

<details><summary>8. Подвох: `docker compose` и `docker-compose` — одно и то же?</summary>

Нет: `docker compose` — плагин Compose v2+, `docker-compose` — устаревшая отдельная программа v1.

→ [Основы](basics.ru.md#типичные-ошибки-новичков)

</details>

<details><summary>9. Как задать значение по умолчанию для переменной?</summary>

`${VAR:-значение}`; переменные берутся из окружения и `.env`.

→ [Продвинутый](advanced.ru.md#переменные-и-env)

</details>

<details><summary>10. Как проверить итоговую конфигурацию?</summary>

`docker compose config`: подставляет переменные и сливает файлы.

→ [Основы](basics.ru.md#основные-команды)

</details>

<details><summary>11. Можно ли использовать Compose для кластера?</summary>

Нет: он работает на одном хосте; для кластера — Kubernetes (или Swarm).

→ [Экспертный](expert.ru.md#компромиссы-и-альтернативы)

</details>

## Связанные материалы

- Раньше: [основы](basics.ru.md), [продвинутая теория](advanced.ru.md)
- В Kubernetes: [Deployments](../../../kubernetes/modules/05-deployments/overview.ru.md)

## Источники

- [Compose Specification](https://docs.docker.com/reference/compose-file/)
- [Docker Compose CLI reference](https://docs.docker.com/reference/cli/docker/compose/)
- [How Compose works — Docker Docs](https://docs.docker.com/compose/intro/compose-application-model/)
