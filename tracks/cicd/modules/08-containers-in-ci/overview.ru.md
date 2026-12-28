---
title: "Контейнеры в CI"
lang: ru
track: cicd
kind: module
doc: overview
slug: 08-containers-in-ci
part: 2
levels: [1, 2, 3, 4]
tags: [ci,docker,github-actions,buildx,ghcr,service-containers,container-registry]
versions: "GitHub Actions, docker/build-push-action@v7, setup-buildx-action@v4, login-action@v4, metadata-action@v6, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-28
---

# Контейнеры в CI

🌐 **Русский** · [English](overview.en.md)

> Как CI собирает Docker-образ, публикует его в реестр и поднимает базы данных для интеграционных тестов.

## Коротко

Образ в GitHub Actions собирают `docker/build-push-action` поверх Buildx; теги генерирует `docker/metadata-action`, вход в реестр — `docker/login-action`. Для GHCR достаточно `GITHUB_TOKEN` с правом `packages: write`. Кэш слоёв хранится в кэше GitHub Actions (`type=gha`). Для тестов с базой данных job поднимает **service containers** — контейнеры, которые живут, пока идёт job.

## Ключевые идеи

- `push` и `load` по умолчанию `false`: без них образ только собирается.
- На PR — собрать, на `main` и тегах — опубликовать.
- Теги: хеш коммита для трассируемости, semver для релизов; `latest` — только для релизов.
- Кэш `type=gha,mode=max` кэширует все слои; разным образам — разный `scope`.
- По умолчанию action берёт код из Git сам, игнорируя изменения файлов в предыдущих шагах.
- Service container: имя хоста — метка сервиса (job в контейнере) или `localhost` с `ports` (job на раннере); готовность — через health check.
- Всё это работает только на Linux-раннерах.

## Минимальный пример

```yaml
name: Services
on: workflow_dispatch
jobs:
  db-test:
    runs-on: ubuntu-latest
    container: postgres:17-alpine
    services:
      postgres:
        image: postgres:17-alpine
        env:
          POSTGRES_PASSWORD: postgres
        options: >-
          --health-cmd pg_isready
          --health-interval 5s
          --health-timeout 5s
          --health-retries 5
    steps:
      - name: Query the service
        env:
          PGHOST: postgres
          PGUSER: postgres
          PGPASSWORD: postgres
        run: |
          psql -tAc "select 'server ' || current_setting('server_version')"
          psql -tAc "create table orders(id int, total numeric); insert into orders values (1, 22.95); select sum(total) from orders"
```

Подробности — в [базовой теории](basics.ru.md).

## Когда нужно и когда нет

| Задача | Решение |
|---|---|
| Приложение поставляется образом | сборка и публикация в CI |
| Тестам нужна база, брокер, кэш | service containers |
| Тестам нужна целая связка сервисов | Docker Compose в шаге (`docker compose up --wait`) |
| Нужен образ под arm64 | `platforms` с QEMU или arm-раннер |
| Сборка только для проверки Dockerfile | без `push`, на каждом PR |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | сборка образа, теги, публикация в GHCR, service containers для тестов |
| [2. Продвинутая теория](advanced.ru.md) | кэш сборки `type=gha`, контекст Git и путь, job-контейнер, несколько платформ |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn cicd 08-containers-in-ci level 5` |
| 6. Тесты | пока не создан — `/learn cicd 08-containers-in-ci level 6` |

## Связанные материалы

- Раньше: [07 · Переиспользование](../07-reusable-workflows-and-actions/overview.ru.md), [04 · Сборка и тесты в CI](../04-build-and-test/overview.ru.md)
- Реестры и теги: [Docker: реестры и CI](../../../docker/modules/11-registries-and-ci/overview.ru.md)
- BuildKit и кэш: [Docker: многоэтапная сборка и BuildKit](../../../docker/modules/07-multi-stage-and-buildkit/overview.ru.md)
- Версии и релизы: [10 · Релизы и версии](../10-releases-and-versioning/overview.ru.md)
- [Образ Docker в GHCR](../../recipes/docker-image-to-ghcr/overview.ru.md)
- [Preview-окружение для pull request](../../recipes/preview-environments/overview.ru.md)
