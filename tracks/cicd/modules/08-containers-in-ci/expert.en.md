---
title: "Containers in CI: expert"
lang: en
track: cicd
kind: module
doc: expert
slug: 08-containers-in-ci
part: 2
tags: [ci,docker,github-actions,buildx,ghcr,service-containers,container-registry]
versions: "GitHub Actions, docker/build-push-action@v7, setup-buildx-action@v4, login-action@v4, metadata-action@v6, act 0.2.99, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Containers in CI: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). The workflows were checked with actionlint 1.7.12 and run locally with act 0.2.99 (`act -P ubuntu-latest=catthehacker/ubuntu:act-latest`). The output shows act log lines (`[Workflow/job] | …`): on GitHub the log looks different, but the same steps run. Long paths are shortened to `…`.

## Reference

### Docker actions (current major versions)

| Action | Version | Purpose |
|---|---|---|
| `docker/setup-buildx-action` | v4 | set up Buildx and a builder (`driver`: `docker-container` by default, `docker`, `kubernetes`, `remote`) |
| `docker/setup-qemu-action` | v4 | emulation of other architectures |
| `docker/login-action` | v4 | registry login (`registry`, `username`, `password`) |
| `docker/metadata-action` | v6 | tags and OCI labels from the event |
| `docker/build-push-action` | v7 | building and publishing |

### `build-push-action` inputs

| Input | Meaning |
|---|---|
| `context` | the Git context by default; `.` — a path |
| `file` | the Dockerfile path |
| `push`, `load` | send to a registry / load into Docker; both `false` by default |
| `tags`, `labels` | tags and labels (usually from metadata-action) |
| `platforms` | a list of platforms |
| `build-args`, `target` | build arguments, the target stage |
| `secrets`, `secret-files`, `ssh` | BuildKit build secrets (they do not end up in layers) |
| `cache-from`, `cache-to` | the cache (`type=gha`, `type=registry`, `type=local`) |
| `provenance`, `sbom` | provenance and composition attestations ([15 · Supply chain](../15-supply-chain/advanced.en.md)) |
| outputs `imageid`, `digest`, `metadata` | the build result |

### `services` and `container`

| Key | Meaning |
|---|---|
| `image` | the service image |
| `env` | container variables |
| `ports` | port mapping to the runner host (needed when the job is not in a container) |
| `volumes` | volumes |
| `options` | `docker create` flags (`--health-cmd`, `--health-interval`, …) |
| `credentials` | `username`/`password` for a private registry |
| `command`, `entrypoint` | overriding the command and entry point |
| Platform | Linux runners only |

### The service host name

| Job | Service address |
|---|---|
| in a container (`container:`) | the service label (`postgres:5432`), no ports needed |
| directly on the runner | `localhost:<port from ports>` |

## Internals

1. **Buildx** is a BuildKit client. The `docker` driver builds inside the runner's Docker daemon (as in the example), `docker-container` runs a separate BuildKit container — it supports all cache exporters and multi-platform builds.
2. **Git context:** BuildKit fetches the sources by the repository URL and the commit SHA; the action passes the token for a private repository itself.
3. **`type=gha`** talks to the GitHub Actions cache service by the URL and token the action takes from the runner environment; each layer is a separate cache entry.
4. **Service containers:** the runner creates a Docker network, starts the services with the labels as network aliases, waits for health checks, then runs the steps (in a job container on the same network). After the job the containers and the network are removed.
5. The action uploads the build record as an artifact and shows it in the run summary — in the act log these are the `Uploading … .dockerbuild as an artifact` lines.

## Gotchas

### Changes before the build did not reach the image

A step wrote `version.txt`, but the image was built with the old version: by default the action uses the Git context, which ignores changes in the working folder. The fix is `context: .`.

### One scope for several images

Two `build-push-action` steps in one repository with `cache-to: type=gha` without `scope` write to the same `buildkit` key and evict each other's cache: every build is cold again. Set `scope=<image name>`.

### Case in the image name

`ghcr.io/${{ github.repository }}` for the repository `Acme/Shop` gives a name with capital letters, and the push fails: registry names are lower case only. Use `docker/metadata-action` (it lowercases the name) or `${GITHUB_REPOSITORY,,}` in bash.

### `latest` on every branch

A `latest` tag set on every push to any branch points to a random most recently built image. By default metadata-action sets `latest` only for tags and semver.

### A service port is busy on a self-hosted runner

`ports: - 5432:5432` on a self-hosted runner conflicts with an already running database. Use a job container (no ports needed) or a dynamic port: `- 5432` and the address from `job.services.postgres.ports['5432']`.

### `localhost` in a job container

Inside `container:` `localhost` is the job container itself. The service is reachable by the label name.

## Trade-offs and alternatives

- **`type=gha` or a registry cache:** `gha` needs no registry but is limited by the 10 GB repository cache and the branch rules; a registry scales and is shared by all branches and machines but needs write permissions.
- **QEMU or native arm runners:** QEMU — one job and simplicity, native runners — many times faster for compilation.
- **services or Docker Compose in a step:** services are simpler and visible in the workflow YAML; Compose repeats the developer's local environment.
- **GHCR or Docker Hub / a cloud registry:** GHCR is integrated with GitHub permissions and `GITHUB_TOKEN`; a cloud registry is closer to where you deploy.

## Interview questions

<details><summary>1. Why are images built in CI with `docker/build-push-action` rather than `docker build`?</summary>

The action gives BuildKit through Buildx: a cache (`type=gha`, a registry), multiple platforms, labels and attestations, unified `push`/`load`/`tags` inputs. `docker build` in `run` works too, but all of this has to be set up by hand.

→ [basics](basics.en.md#building-an-image)

</details>

<details><summary>2. What do `push` and `load` mean and what are their defaults?</summary>

`push: true` sends the image to a registry, `load: true` loads it into the runner's local Docker (for `docker run` in later steps). Both default to `false`: the image is only built.

→ [basics](basics.en.md#building-an-image)

</details>

<details><summary>3. Which permissions are needed to publish to GHCR with `GITHUB_TOKEN`?</summary>

`packages: write` (and `contents: read` for checkout). Login — `docker/login-action` with `registry: ghcr.io`, `username: ${{ github.actor }}`, `password: ${{ secrets.GITHUB_TOKEN }}`.

→ [basics](basics.en.md#publishing-to-ghcr)

</details>

<details><summary>4. Why is the image built but not published on a PR?</summary>

PRs from forks have no secrets or write permissions, and unchecked code must not reach the registry. A build on a PR checks the Dockerfile, publishing happens on `main` and tags.

→ [basics](basics.en.md#publishing-to-ghcr)

</details>

<details><summary>5. How does `mode=min` differ from `mode=max` for a cache?</summary>

`min` (the default) caches only the layers of the final image, `max` — all layers, including intermediate multi-stage stages. `max` is bigger but gets hits more often.

→ [advanced](advanced.en.md#the-typegha-build-cache)

</details>

<details><summary>6. Why `scope` on `type=gha`?</summary>

It is the cache entry key, `buildkit` by default. Several images in one repository without different `scope` values overwrite each other's cache.

→ [expert](expert.en.md#one-scope-for-several-images)

</details>

<details><summary>7. What is the Git context of `build-push-action`?</summary>

By default the action fetches the code from Git by the commit reference itself, no checkout is needed. File changes in previous steps are then ignored; they need `context: .` and a checkout.

→ [advanced](advanced.en.md#git-context-and-a-path)

</details>

<details><summary>8. How to reach a service container from a job?</summary>

If the job runs in a container (`container:`), the host name is the service label (`postgres`), no ports need to be published. If the job runs directly on the runner — `localhost` and a `ports` mapping.

→ [basics](basics.en.md#service-containers-for-tests)

</details>

<details><summary>9. How to wait until a database in a service container is ready?</summary>

With a health check in `options` (`--health-cmd pg_isready` and intervals): the runner waits until the service is healthy before running the steps.

→ [basics](basics.en.md#service-containers-for-tests)

</details>

<details><summary>10. Can service containers be used on Windows or macOS runners?</summary>

No: service containers, job containers and Docker actions require a Linux runner.

→ [expert](expert.en.md#reference)

</details>

<details><summary>11. How to build an arm64 image on an x64 runner?</summary>

`docker/setup-qemu-action` for emulation and `platforms: linux/amd64,linux/arm64`; faster — separate jobs on `ubuntu-24.04-arm` and merging the manifests.

→ [advanced](advanced.en.md#multiple-platforms)

</details>

<details><summary>12. Why can `ghcr.io/${{ github.repository }}` fail?</summary>

An image name in a registry must be lower case, while `github.repository` keeps the case of the owner and repository (`Acme/Shop`). `docker/metadata-action` lowercases the name.

→ [expert](expert.en.md#case-in-the-image-name)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)
- The cache and its rules: [04 · Build and test in CI](../04-build-and-test/expert.en.md)
- Image security: [Docker: image optimization and security](../../../docker/modules/08-image-optimization-and-security/overview.en.md)

## Sources

- [docker/build-push-action — inputs](https://github.com/docker/build-push-action#inputs)
- [docker/metadata-action — tags input](https://github.com/docker/metadata-action#tags-input)
- [Docker Docs: GitHub Actions cache backend](https://docs.docker.com/build/cache/backends/gha/)
- [GitHub Docs: Use Docker service containers](https://docs.github.com/en/actions/tutorials/use-containerized-services/use-docker-service-containers)
- [GitHub Docs: Working with the Container registry](https://docs.github.com/en/packages/working-with-a-github-packages-registry/working-with-the-container-registry)
