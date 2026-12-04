---
title: "Контейнеры в CI: базовая теория"
lang: ru
track: cicd
kind: module
doc: basics
slug: 08-containers-in-ci
part: 2
tags: [ci,docker,github-actions,buildx,ghcr,service-containers,container-registry]
versions: "GitHub Actions, docker/build-push-action@v7, setup-buildx-action@v4, login-action@v4, metadata-action@v6, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Контейнеры в CI: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [04 · Сборка и тесты в CI](../04-build-and-test/basics.ru.md) и [Docker: Dockerfile](../../../docker/modules/03-dockerfile/overview.ru.md). Workflow проверены actionlint 1.7.12 и запущены локально через act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). В выводе — строки лога act (`[Workflow/job] | …`): на GitHub лог оформлен иначе, но шаги выполняются те же. Длинные пути сокращены до `…`. В act образ собирается в Docker вашей машины, поэтому в примере выбран драйвер `docker` и тег с префиксом `learn/`; после проверки образ удалён.

## Сборка образа

Проект — `price.py` из [модуля 04](../04-build-and-test/basics.ru.md#проект-для-примеров) и Dockerfile:

```dockerfile
FROM python:3.12-alpine
WORKDIR /app
COPY price.py .
CMD ["python", "-c", "from price import total; print(total([(10.0, 2), (5.5, 1)], 0.1))"]
```

```yaml
name: Image
on: workflow_dispatch
jobs:
  build:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v7
      - uses: docker/setup-buildx-action@v4
        with:
          driver: docker
      - uses: docker/build-push-action@v7
        with:
          context: .
          load: true
          push: false
          tags: learn/shop:ci
      - run: docker run --rm learn/shop:ci
```

```console
$ act workflow_dispatch -W .github/workflows/image.yml
[Image/build]   | #5 [1/3] FROM docker.io/library/python:3.12-alpine@sha256:c5ba…
[Image/build]   | #6 [2/3] WORKDIR /app
[Image/build]   | #7 [3/3] COPY price.py .
[Image/build]   | #8 exporting to image
[Image/build]   | #8 naming to docker.io/learn/shop:ci
[Image/build]   ✅  Success - Main docker/build-push-action@v7
[Image/build]   | 22.95
[Image/build]   ✅  Success - Main docker run --rm learn/shop:ci
[Image/build] 🏁  Job succeeded
```

| Шаг | Зачем |
|---|---|
| `docker/setup-buildx-action@v4` | настраивает Buildx; по умолчанию создаёт сборщик с драйвером `docker-container`, здесь — `docker`, чтобы собрать прямо в Docker раннера |
| `docker/build-push-action@v7` | сборка BuildKit; `context: .` — папка после checkout |
| `load: true` | образ попадает в локальный Docker и доступен `docker run` |
| `push: false` | ничего не отправлять в реестр (значение по умолчанию) |

## Теги

`docker/metadata-action@v6` строит теги и OCI-метки из события. Примеры из его документации:

| Событие | `type=ref,event=branch`, `type=ref,event=pr`, `type=semver` (`{{version}}`, `{{major}}.{{minor}}`) |
|---|---|
| push в `main` | `main` |
| тег `v1.2.3` | `1.2.3`, `1.2`, `latest` |
| PR №2 | `pr-2` |

- `type=sha` добавляет тег `sha-<короткий хеш>` — по нему всегда понятно, из какого коммита образ.
- `latest` генерируется автоматически для тегов и semver; для веток — нет.
- Без `tags` у metadata-action действуют правила по умолчанию: ветка, тег, PR и `schedule`.

## Публикация в GHCR

```yaml
name: Publish
on:
  push:
    branches: [main]
    tags: ["v*"]
  pull_request:
jobs:
  image:
    runs-on: ubuntu-latest
    permissions:
      contents: read
      packages: write
    steps:
      - uses: actions/checkout@v7
      - id: meta
        uses: docker/metadata-action@v6
        with:
          images: ghcr.io/${{ github.repository }}
          tags: |
            type=ref,event=branch
            type=ref,event=pr
            type=semver,pattern={{version}}
            type=semver,pattern={{major}}.{{minor}}
            type=sha
      - if: github.event_name != 'pull_request'
        uses: docker/login-action@v4
        with:
          registry: ghcr.io
          username: ${{ github.actor }}
          password: ${{ secrets.GITHUB_TOKEN }}
      - uses: docker/setup-buildx-action@v4
      - uses: docker/build-push-action@v7
        with:
          context: .
          push: ${{ github.event_name != 'pull_request' }}
          tags: ${{ steps.meta.outputs.tags }}
          labels: ${{ steps.meta.outputs.labels }}
          cache-from: type=gha
          cache-to: type=gha,mode=max
```

- `permissions: packages: write` — право `GITHUB_TOKEN` на запись в GitHub Packages; личный токен не нужен.
- `docker/login-action` с `ghcr.io`, `github.actor` и `GITHUB_TOKEN`.
- На PR вход пропускается, а `push` вычисляется в `false`: образ только собирается.
- `cache-from`/`cache-to: type=gha` — кэш слоёв в кэше GitHub Actions ([продвинутая теория](advanced.ru.md#кэш-сборки-typegha)).

Workflow проверен actionlint; публикация в реестр в act не запускалась — её проверяют в своём тестовом репозитории.

## Service containers для тестов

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

```console
$ act workflow_dispatch -W .github/workflows/services.yml
[Services/db-test]   | server 17.11
[Services/db-test]   | CREATE TABLE
[Services/db-test]   | INSERT 0 1
[Services/db-test]   | 22.95
[Services/db-test] 🏁  Job succeeded
```

- `services.<метка>` — контейнер, который раннер запускает до шагов и останавливает после job.
- `options` — флаги `docker create`; health check заставляет раннер ждать, пока сервис станет healthy.
- Job выполняется в контейнере (`container:`), поэтому сервис доступен по имени метки `postgres`, а порты публиковать не нужно.
- Если job идёт прямо на раннере, порт пробрасывают и обращаются к `localhost`:

```yaml
jobs:
  db-test:
    runs-on: ubuntu-latest
    services:
      postgres:
        image: postgres:17-alpine
        env:
          POSTGRES_PASSWORD: postgres
        ports:
          - 5432:5432
        options: >-
          --health-cmd pg_isready
          --health-interval 5s
          --health-timeout 5s
          --health-retries 5
    steps:
      - run: pg_isready -h localhost -p 5432
```

## Типичные ошибки новичков

- ❌ Ждать, что собранный образ виден `docker run` → ✅ `load: true` (или `push` и `docker pull`).
- ❌ Публиковать образ на каждом PR → ✅ `push` только на `main` и тегах.
- ❌ Личный токен для GHCR → ✅ `GITHUB_TOKEN` и `packages: write`.
- ❌ Тесты стартуют раньше, чем база готова → ✅ health check в `options`.
- ❌ `localhost` в job-контейнере → ✅ имя метки сервиса.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Реестры и теги образов: [Docker: реестры и CI](../../../docker/modules/11-registries-and-ci/overview.ru.md)
- Права `GITHUB_TOKEN`: [06 · Секреты и окружения](../06-secrets-and-environments/advanced.ru.md#права-github_token)

## Источники

- [docker/build-push-action](https://github.com/docker/build-push-action)
- [docker/metadata-action](https://github.com/docker/metadata-action)
- [GitHub Docs: Publishing and installing a package with GitHub Actions](https://docs.github.com/en/packages/managing-github-packages-using-github-actions-workflows/publishing-and-installing-a-package-with-github-actions)
- [GitHub Docs: Creating PostgreSQL service containers](https://docs.github.com/en/actions/tutorials/use-containerized-services/create-postgresql-service-containers)
