---
title: "Images and registries: basics"
lang: en
track: docker
kind: module
doc: basics
slug: 02-images-and-registries
part: 1
tags: [docker,images,layers,tags,digest,registry,docker-pull,docker-push]
versions: "Docker Engine 29.6 (containerd image store), Docker Registry 2"
status: draft
updated: 2026-12-03
---

# Images and registries: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on [module 01](../01-containers-and-docker/basics.en.md). Output is from real runs (Docker Engine 29.6, containerd image store).

## Layers

```console
$ docker image inspect alpine:3.20 --format 'layers={{len .RootFS.Layers}} os={{.Os}} arch={{.Architecture}}'
layers=1 os=linux arch=amd64
$ docker history alpine:3.20 --no-trunc --format '{{.CreatedBy}}' | cut -c1-60
CMD ["/bin/sh"]
ADD alpine-minirootfs-3.20.10-x86_64.tar.gz / # buildkit
```

Each build instruction (except metadata ones) creates a layer. `alpine:3.20` has one layer with the file system and a history entry for `CMD`, which creates no layer. The `nginx:1.27-alpine` image has 8 layers.

## Names, tags and digests

```console
$ docker tag alpine:3.20 learn/alpine:custom
$ docker image ls learn/alpine --format '{{.Repository}}:{{.Tag}}'
learn/alpine:custom
# both tags point to the same image id:
same id: yes
# the image id is a content hash:
sha256:d9e853e87e55
```

- `docker tag` creates a second name for the same image: no data is copied, the identifier is the same.
- The image identifier is a content hash: if the content changes, the identifier changes.
- A full name: `registry.example.com:5000/team/app:1.4`. Without a tag Docker uses `latest`.

## A local registry: push and pull

```console
$ docker run -d --name learn-reg -p 15000:5000 registry:2
<container id>
$ docker tag alpine:3.20 localhost:15000/learn/alpine:1
$ docker push -q localhost:15000/learn/alpine:1
localhost:15000/learn/alpine:1
$ curl -s http://localhost:15000/v2/_catalog
{"repositories":["learn/alpine"]}
$ curl -s http://localhost:15000/v2/learn/alpine/tags/list
{"name":"learn/alpine","tags":["1"]}
```

To push an image to a registry, its name must contain the registry address (`localhost:15000/…`). A registry is just an HTTP API `/v2/…`: the catalog and the tag list are visible through `curl`. For `localhost` Docker allows plain HTTP without TLS.

## Creating an image from a container

```console
$ docker run --name learn-commit alpine:3.20 sh -c 'echo data > /note.txt'
$ docker diff learn-commit
A /note.txt
$ docker commit learn-commit learn/committed:1
sha256:<id>
$ docker image inspect learn/committed:1 --format 'layers={{len .RootFS.Layers}}'
layers=2
```

`docker diff` shows the changes (`A` — a file was added), `commit` turns them into a new layer: now 2 layers instead of 1. Such an image cannot be reproduced from a description — for delivery use a [Dockerfile](../03-dockerfile/basics.en.md).

## Common beginner mistakes

- ❌ Treating a tag as immutable → ✅ a tag can be redirected; to pin strictly use a digest.
- ❌ Pushing without the registry address in the name → ✅ `docker tag` with the registry prefix, then `push`.
- ❌ Relying on `latest` → ✅ an exact tag.
- ❌ Building images with `commit` → ✅ a Dockerfile.

## Related materials

- Next: [advanced theory](advanced.en.md), [03 · Dockerfile](../03-dockerfile/overview.en.md)
- Before: [01 · Containers and Docker](../01-containers-and-docker/basics.en.md)

## Sources

- [What is an image? — Docker Docs](https://docs.docker.com/get-started/docker-concepts/the-basics/what-is-an-image/)
- [docker image tag — Docker Docs](https://docs.docker.com/reference/cli/docker/image/tag/)
- [Deploy a registry server — Docker Docs](https://docs.docker.com/registry/deploying/)
