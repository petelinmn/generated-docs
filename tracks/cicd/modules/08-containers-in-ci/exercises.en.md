---
title: "Exercises: Containers in CI"
lang: en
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

# Exercises: Containers in CI

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Run workflows in your own test repository or locally with act.

## 1. 🟢 Build and run an image

**Task:** build an image of the `shop` project and run it in the next step of the same job, publishing nothing.

**Expected result:** `22.95` in the `docker run` output.

<details><summary>Hint</summary>

`load: true`, `push: false`.

</details>

<details><summary>Solution</summary>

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

## 2. 🟡 A test with PostgreSQL

**Task:** a job in a `postgres:17-alpine` container connects to a PostgreSQL service, creates a table and computes a sum.

**Expected result:** `server 17.x` and `22.95`.

<details><summary>Hint</summary>

`services` with a health check, `PGHOST: postgres`.

</details>

<details><summary>Solution</summary>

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

## 3. 🟡 Publishing to GHCR

**Task:** on `main` and `v*` tags publish the image to GHCR with branch, semver and `sha` tags; on a PR — only a build.

**Expected result:** no actionlint findings; on a PR there is no registry login and `push` is `false`.

<details><summary>Hint</summary>

`permissions: packages: write`, metadata-action, `push: ${{ github.event_name != 'pull_request' }}`.

</details>

<details><summary>Solution</summary>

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

## 4. 🔴 Two images, two caches

**Task:** the repository has two Dockerfiles (`api.Dockerfile`, `worker.Dockerfile`); build both with a matrix so that their `type=gha` caches do not interfere and a cache export failure does not fail the build.

**Expected result:** no actionlint findings; `scope` equals the image name.

<details><summary>Hint</summary>

`scope=${{ matrix.image }}`, `ignore-error=true`.

</details>

<details><summary>Solution</summary>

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

The Git context needs no checkout; each image has its own `scope`, and the builds do not evict each other's cache.

</details>
