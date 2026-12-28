---
title: "Images and registries"
lang: en
track: docker
kind: module
doc: overview
slug: 02-images-and-registries
part: 1
levels: [1, 2, 3, 4]
tags: [docker,images,layers,tags,digest,registry,docker-pull,docker-push]
versions: "Docker Engine 29.6 (containerd image store), Docker Registry 2"
status: draft
updated: 2026-12-28
---

# Images and registries

🌐 [Русский](overview.ru.md) · **English**

> An image is an immutable set of layers and metadata from which containers are created; a registry is a server where images are stored and from where they are downloaded.

## In short

An **image** consists of read-only file-system layers and a configuration (the default command, environment variables, ports). An image has a **name** (`repository:tag`) and a **digest** (`sha256:…`) — a hash of its content. A **registry** is an HTTP service to which images are sent (`push`) and from which they are downloaded (`pull`): Docker Hub, GitHub Container Registry, a local `registry:2`.

## Key ideas

- **Layers:** an image is a stack of layers; identical layers are stored and downloaded once.
- **A tag is a movable label:** `alpine:3.20` may start to point to another image; a digest never changes.
- **One image, many tags:** `docker tag` does not copy data.
- **Image name:** `[registry/][user/]repository[:tag]`; without a registry — Docker Hub, without a tag — `latest`.
- **`docker commit`** captures the changes of a container as a layer, but reproducible images are built from a Dockerfile (module 03).
- **A registry speaks an HTTP API:** the list of repositories and tags can be fetched with a plain `curl`.

## Minimal example

```console
$ docker image inspect alpine:3.20 --format 'layers={{len .RootFS.Layers}} os={{.Os}} arch={{.Architecture}}'
layers=1 os=linux arch=amd64
```

The `alpine:3.20` image has one layer. Details are in the [basic theory](basics.en.md).

## When it is needed and when not

| Situation | What to do |
|---|---|
| The app must be delivered reproducibly | an image + a registry |
| Pin a version without surprises | a digest or an exact tag |
| A quick experiment | `docker commit` is fine, but not for delivery |

- ❌ Do not use `latest` in production: it points to different images at different times.

## Material levels

| Level | What is inside |
|---|---|
| [Practicum](practice.en.md) | all commands of the module in order with comments: from an empty terminal to cleaning up |
| [1. Basic theory](basics.en.md) | layers, tags, digests, `pull`, `push`, a local registry |
| [2. Advanced theory](advanced.en.md) | pinning by digest, `save`/`load`, `commit`, cleanup |
| [3. Expert theory](expert.en.md) | image format, manifest, reference, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn docker 02-images-and-registries level 5` |
| 6. Tests | not created yet — `/learn docker 02-images-and-registries level 6` |

## Related materials

- Before: [01 · Containers and Docker](../01-containers-and-docker/overview.en.md)
- Next: [03 · Dockerfile](../03-dockerfile/overview.en.md)
- Orchestration: [Kubernetes · Containers](../../../kubernetes/modules/01-containers/overview.en.md)
- Deeper: [11 · Registries and CI](../11-registries-and-ci/overview.en.md)
- [Cloud: containers in Azure](../../../cloud/modules/09-containers/overview.en.md)
