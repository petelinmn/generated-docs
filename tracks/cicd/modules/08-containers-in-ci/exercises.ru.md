---
title: "Упражнения: Контейнеры в CI"
lang: ru
track: cicd
kind: module
doc: exercises
slug: 08-containers-in-ci
part: 2
tags: [ci,docker,github-actions,buildx,ghcr,service-containers,container-registry]
versions: "GitHub Actions, docker/build-push-action@v7, setup-buildx-action@v4, login-action@v4, metadata-action@v6, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Упражнения: Контейнеры в CI

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Workflow запускайте в своём тестовом репозитории или локально через act.

## 1. 🟢 Собрать и запустить образ

**Задача:** соберите образ проекта `shop` и запустите его следующим шагом того же job, ничего не публикуя.

**Ожидаемый результат:** `22.95` в выводе `docker run`.

<details><summary>Подсказка</summary>

`load: true`, `push: false`.

</details>

<details><summary>Решение</summary>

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

</details>

## 2. 🟡 Тест с PostgreSQL

**Задача:** job в контейнере `postgres:17-alpine` подключается к сервису PostgreSQL, создаёт таблицу и считает сумму.

**Ожидаемый результат:** `server 17.x` и `22.95`.

<details><summary>Подсказка</summary>

`services` с health check, `PGHOST: postgres`.

</details>

<details><summary>Решение</summary>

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

</details>

## 3. 🟡 Публикация в GHCR

**Задача:** на `main` и тегах `v*` публикуйте образ в GHCR с тегами ветки, semver и `sha`; на PR — только сборка.

**Ожидаемый результат:** actionlint без замечаний; на PR нет входа в реестр и `push` равен `false`.

<details><summary>Подсказка</summary>

`permissions: packages: write`, metadata-action, `push: ${{ github.event_name != 'pull_request' }}`.

</details>

<details><summary>Решение</summary>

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

</details>

## 4. 🔴 Два образа, два кэша

**Задача:** в репозитории два Dockerfile (`api.Dockerfile`, `worker.Dockerfile`); соберите оба матрицей так, чтобы их кэши `type=gha` не мешали друг другу, а сбой экспорта кэша не валил сборку.

**Ожидаемый результат:** actionlint без замечаний; `scope` равен имени образа.

<details><summary>Подсказка</summary>

`scope=${{ matrix.image }}`, `ignore-error=true`.

</details>

<details><summary>Решение</summary>

```yaml
name: Two images
on:
  push:
    branches: [main]
jobs:
  build:
    runs-on: ubuntu-latest
    strategy:
      matrix:
        image: [api, worker]
    steps:
      - uses: docker/setup-buildx-action@v4
      - uses: docker/build-push-action@v7
        with:
          file: ${{ matrix.image }}.Dockerfile
          push: false
          cache-from: type=gha,scope=${{ matrix.image }}
          cache-to: type=gha,scope=${{ matrix.image }},mode=max,ignore-error=true
```

Git context не требует checkout; у каждого образа свой `scope`, и сборки не вытесняют кэш друг друга.

</details>
