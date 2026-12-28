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
updated: 2026-12-28
---

# Containers in CI: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on [04 · Build and test in CI](../04-build-and-test/basics.en.md) and [Docker: Dockerfile](../../../docker/modules/03-dockerfile/overview.en.md). The workflows were checked with actionlint 1.7.12 and run locally with act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). The output shows act log lines (`[Workflow/job] | …`): on GitHub the log looks different, but the same steps run. Long paths are shortened to `…`. In act the image is built in your machine's Docker, so the example uses the `docker` driver and a tag with the `learn/` prefix; the image was removed after the check.

## What this module is about

The artifact of a modern application is often a container image: it is built in CI, labeled with tags and published to a registry from which environments take it. Without a thought-out order of instructions the build wastes minutes on reinstalling dependencies and without a tag system it is unclear which image is deployed. The module explains image building, layers and a cache, tags, publishing to GitHub Container Registry (GHCR) and service containers for tests; the through scenario models a layer cache and tag computation in Python. It builds on [module 07](../07-reusable-workflows-and-actions/basics.en.md) (reuse of build steps) and on the [Docker](../../../docker/overview.en.md) track: an image, a layer, a Dockerfile.

By the end of the module the reader can:

- arrange Dockerfile instructions so that the layer cache works;
- choose image tags for a branch, a commit and a release;
- explain how an image is published to GHCR;
- name the purpose of service containers.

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

## An analogy: a layer cake

An image is a layer cake: each layer is baked on top of the previous one. If the top layer changed the lower ones remain ready; but if a lower one changed all layers above it have to be baked again. That is why what changes rarely (dependencies) goes at the bottom and what changes often (source code) at the top. The label on the box (a tag) says what is inside: a release number, a date, a commit.

```mermaid
flowchart TD
  F[FROM python:3.13-slim] --> R[COPY requirements.txt]
  R --> P[RUN pip install]
  P --> S[COPY source]
  S --> C[CMD]
  S -.changes often.-> X[only these layers rebuild]
```

## A scenario: a layer cache and tags

The function `build` models the Docker layer cache: the key of each instruction is a hash of the previous key, the text of the instruction and the content of copied files so a change resets the cache of this and all following instructions. Two Dockerfiles differ in order: `bad` copies the whole code before installing dependencies and `good` first copies only `requirements.txt`. The function `tags` repeats in a simplified way the rules of `docker/metadata-action`. The script `image.py` uses only the standard library (Python 3.13):

```python
import hashlib

def h(*parts):
    return hashlib.sha256("|".join(parts).encode()).hexdigest()[:6]

def build(dockerfile, files, cache):
    """Each instruction's cache key = hash(previous key, text, content of copied files)."""
    key, rebuilt = "base", []
    for instr in dockerfile:
        content = ""
        if instr.startswith("COPY"):
            src = instr.split()[1]
            content = "".join(files[f] for f in sorted(files) if src == "." or f == src)
        key = h(key, instr, content)
        if key not in cache:
            cache.add(key)
            rebuilt.append(instr)
    return rebuilt

bad  = ["FROM python:3.13-slim", "COPY . /app", "RUN pip install -r requirements.txt", "CMD python app.py"]
good = ["FROM python:3.13-slim", "COPY requirements.txt /app/", "RUN pip install -r requirements.txt", "COPY . /app", "CMD python app.py"]
files = {"requirements.txt": "flask==3.0\n", "app.py": "print('v1')\n"}

for name, df in (("copy-all-first", bad), ("deps-first", good)):
    cache = set()
    first = build(df, files, cache)
    files["app.py"] = "print('v2')\n"                       # only source code changes
    second = build(df, files, cache)
    files["app.py"] = "print('v1')\n"
    print(f"{name}: first build {len(first)} layers, after code change {len(second)} rebuilt -> {second}")

# Tags in the style of docker/metadata-action (simplified).
def tags(ref, sha, default_branch="main"):
    out = [f"sha-{sha[:7]}"]
    if ref.startswith("refs/tags/v"):
        v = ref.removeprefix("refs/tags/v")
        major, minor, _ = v.split(".")
        out += [v, f"{major}.{minor}", major, "latest"]
    elif ref == f"refs/heads/{default_branch}":
        out.append("main")
    elif ref.startswith("refs/heads/"):
        out.append(ref.removeprefix("refs/heads/").replace("/", "-"))
    return out
sha = "3f2a9c1d77e0b5"
for ref in ("refs/heads/main", "refs/heads/feature/login", "refs/tags/v1.4.2"):
    print(ref, "->", tags(ref, sha))
```

```text
copy-all-first: first build 4 layers, after code change 3 rebuilt -> ['COPY . /app', 'RUN pip install -r requirements.txt', 'CMD python app.py']
deps-first: first build 5 layers, after code change 2 rebuilt -> ['COPY . /app', 'CMD python app.py']
refs/heads/main -> ['sha-3f2a9c1', 'main']
refs/heads/feature/login -> ['sha-3f2a9c1', 'feature-login']
refs/tags/v1.4.2 -> ['sha-3f2a9c1', '1.4.2', '1.4', '1', 'latest']
```

### Walkthrough

- The cache: after editing only `app.py` the variant `copy-all-first` rebuilds three layers including the long installation of dependencies and `deps-first` rebuilds two (`COPY . /app` and `CMD`) because the layer with `pip install` depends only on `requirements.txt` and comes from the cache. On a real project this is the difference between seconds and minutes.
- Tags: each build gets an immutable tag `sha-<7 characters>` which always allows finding the source commit. The branch `main` adds a moving tag `main`, a feature branch a safe name `feature-login` (the slash is replaced) and the Git tag `v1.4.2` gives `1.4.2`, `1.4`, `1` and `latest`. Moving tags are convenient but point at different images at different times so deployment refers to `sha-…` or to a digest.

## When to use what

| Technique | Suits | Does not suit, better |
|---|---|---|
| dependencies before code in a Dockerfile | any project with package installation | code and dependencies in one file without installation |
| the tag `sha-…` | deployment and rollback | a demo: `latest` suffices |
| a moving tag (`1`, `latest`) | consumers want the "latest" version | production deployment: reproducibility is needed |
| a service container | tests with a DB or a queue | pure unit tests: doubles |

Comparison: a multi-stage build reduces the final image and the layer cache speeds up building; in CI the cache can be stored in a registry or in the GitHub cache ([pipeline speed](../17-performance-and-monorepos/basics.en.md)). Image security is in the [supply chain](../15-supply-chain/basics.en.md).

## Try it yourself

1. Change `requirements.txt` in the `deps-first` variant. How many layers are rebuilt?
2. Which tags will `refs/tags/v2.0.0` get?
3. Why can `latest` not be used for rollbacks?

<details>
<summary>Answers</summary>

1. Four of five: `COPY requirements.txt` changed and the cache is reset for it and all following instructions; `FROM` stays in the cache. The order of layers is the order of dependence on changes.
2. `sha-…`, `2.0.0`, `2.0`, `2` and `latest`.
3. `latest` moves: after a new release it points at another image and "return the last working one" is impossible. A rollback requires an immutable tag or a digest.

</details>

## Summary

- Layers are cached in order: what changes rarely goes down and what changes often goes up.
- An image gets an immutable tag with a commit hash and moving tags for convenience.
- An image is published to a registry (GHCR) after successful checks.
- Service containers give tests real DBs and queues.

**Next:** the image is built and published; how to set a minimum level of quality below which a change is not accepted — linters and coverage thresholds — is in the module [Quality gates](../09-quality-gates/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md)
- Registries and image tags: [Docker: registries and CI](../../../docker/modules/11-registries-and-ci/overview.en.md)
- `GITHUB_TOKEN` permissions: [06 · Secrets and environments](../06-secrets-and-environments/advanced.en.md#github_token-permissions)

## Sources

- [docker/build-push-action](https://github.com/docker/build-push-action)
- [docker/metadata-action](https://github.com/docker/metadata-action)
- [GitHub Docs: Publishing and installing a package with GitHub Actions](https://docs.github.com/en/packages/managing-github-packages-using-github-actions-workflows/publishing-and-installing-a-package-with-github-actions)
- [GitHub Docs: Creating PostgreSQL service containers](https://docs.github.com/en/actions/tutorials/use-containerized-services/create-postgresql-service-containers)
