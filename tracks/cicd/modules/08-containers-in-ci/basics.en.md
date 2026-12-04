---
title: "Containers in CI: basics"
lang: en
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

# Containers in CI: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [04 · Build and test in CI](../04-build-and-test/basics.en.md) and [Docker: Dockerfile](../../../docker/modules/03-dockerfile/overview.en.md). The workflows were checked with actionlint 1.7.12 and run locally with act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). The output shows act log lines (`[Workflow/job] | …`): on GitHub the log looks different, but the same steps run. Long paths are shortened to `…`. In act the image is built in your machine's Docker, so the example uses the `docker` driver and a tag with the `learn/` prefix; the image was removed after the check.

## Building an image

The project is `price.py` from [module 04](../04-build-and-test/basics.en.md#the-example-project) and a Dockerfile:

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

| Step | Why |
|---|---|
| `docker/setup-buildx-action@v4` | sets up Buildx; by default it creates a builder with the `docker-container` driver, here — `docker`, to build straight into the runner's Docker |
| `docker/build-push-action@v7` | a BuildKit build; `context: .` — the folder after checkout |
| `load: true` | the image goes into the local Docker and is available to `docker run` |
| `push: false` | send nothing to a registry (the default) |

## Tags

`docker/metadata-action@v6` builds tags and OCI labels from the event. Examples from its documentation:

| Event | `type=ref,event=branch`, `type=ref,event=pr`, `type=semver` (`{{version}}`, `{{major}}.{{minor}}`) |
|---|---|
| a push to `main` | `main` |
| the tag `v1.2.3` | `1.2.3`, `1.2`, `latest` |
| PR #2 | `pr-2` |

- `type=sha` adds a `sha-<short hash>` tag — it always tells which commit the image came from.
- `latest` is generated automatically for tags and semver; not for branches.
- Without `tags` metadata-action uses its default rules: branch, tag, PR and `schedule`.

## Publishing to GHCR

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

- `permissions: packages: write` — the `GITHUB_TOKEN` permission to write to GitHub Packages; no personal token is needed.
- `docker/login-action` with `ghcr.io`, `github.actor` and `GITHUB_TOKEN`.
- On a PR the login is skipped and `push` evaluates to `false`: the image is only built.
- `cache-from`/`cache-to: type=gha` — the layer cache in the GitHub Actions cache ([advanced theory](advanced.en.md#the-typegha-build-cache)).

The workflow was checked with actionlint; publishing to the registry was not run in act — check it in your own test repository.

## Service containers for tests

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

- `services.<label>` is a container the runner starts before the steps and stops after the job.
- `options` are `docker create` flags; a health check makes the runner wait until the service is healthy.
- The job runs in a container (`container:`), so the service is reachable by the label name `postgres`, and no ports need to be published.
- If the job runs directly on the runner, the port is mapped and `localhost` is used:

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

## Common beginner mistakes

- ❌ Expecting the built image to be visible to `docker run` → ✅ `load: true` (or `push` and `docker pull`).
- ❌ Publishing an image on every PR → ✅ `push` only on `main` and tags.
- ❌ A personal token for GHCR → ✅ `GITHUB_TOKEN` and `packages: write`.
- ❌ Tests start before the database is ready → ✅ a health check in `options`.
- ❌ `localhost` in a job container → ✅ the service label name.

## Related materials

- Next: [advanced theory](advanced.en.md)
- Registries and image tags: [Docker: registries and CI](../../../docker/modules/11-registries-and-ci/overview.en.md)
- `GITHUB_TOKEN` permissions: [06 · Secrets and environments](../06-secrets-and-environments/advanced.en.md#github_token-permissions)

## Sources

- [docker/build-push-action](https://github.com/docker/build-push-action)
- [docker/metadata-action](https://github.com/docker/metadata-action)
- [GitHub Docs: Publishing and installing a package with GitHub Actions](https://docs.github.com/en/packages/managing-github-packages-using-github-actions-workflows/publishing-and-installing-a-package-with-github-actions)
- [GitHub Docs: Creating PostgreSQL service containers](https://docs.github.com/en/actions/tutorials/use-containerized-services/create-postgresql-service-containers)
