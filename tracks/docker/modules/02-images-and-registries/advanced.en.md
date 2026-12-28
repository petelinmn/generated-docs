---
title: "Images and registries: advanced"
lang: en
track: docker
kind: module
doc: advanced
slug: 02-images-and-registries
part: 1
tags: [docker,images,layers,tags,digest,registry,docker-pull,docker-push]
versions: "Docker Engine 29.6 (containerd image store), Docker Registry 2"
status: draft
updated: 2026-12-28
---

# Images and registries: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on the [basics](basics.en.md). Output is from real runs.

## Pinning by digest

```console
$ docker image inspect alpine:3.20 --format '{{index .RepoDigests 0}}' | cut -c1-30
alpine@sha256:d9e853e87e55526f
$ docker run --rm alpine@sha256:<digest> echo pinned   # reference by digest
pinned
```

A `name@sha256:…` reference points to specific content: even if the `3.20` tag is redirected, you get the same image. In our environment (containerd image store) the image identifier matched the start of the digest. For reproducible builds and deployments pin base images by digest (sometimes together with the tag: `alpine:3.20@sha256:…`).

## Moving images without a registry

```console
$ docker save alpine:3.20 -o alpine.tar; tar -tf alpine.tar | head -4
blobs/
blobs/sha256/
blobs/sha256/<hash>
blobs/sha256/<hash>
```

`docker save` writes an image to a tar archive (OCI layout, layers in `blobs/sha256/`), `docker load` reads it back. This is a way to move an image into an air-gapped network.

## Removing names and images

```console
$ docker tag alpine:3.20 learn/alpine:old; docker rmi learn/alpine:old
Untagged: learn/alpine:old
```

`docker rmi` removes a tag. The image itself is deleted when it has no tags and no containers refer to it. An image with running containers cannot be removed without `-f`.

## A reference to a non-existent image

```console
$ docker run --rm learn/none:latest  # image absent locally and in registry
Unable to find image 'learn/none:latest' locally
docker: Error response from daemon: pull access denied for learn/none, repository does not exist or …
```

`docker run` first looks for the image locally, then tries to pull it. For a name without a registry address Docker Hub is used.

## Best practices

- Exact tags (`python:3.12-alpine`) instead of `latest`; in critical places — a digest.
- Do not keep secrets in images: layers can be read (`docker history`, `save`).
- Choose small base images (module 08 of this track).
- Tag application images with a version and/or a commit hash.

## Common mistakes

- ❌ Pushing to someone else's Docker Hub repository without `docker login` → ✅ log in and use your own namespace.
- ❌ Expecting `docker commit` to keep volumes → ✅ volumes are not part of the image.
- ❌ Removing an image while containers run from it → ✅ stop and remove the containers first.

## Related materials

- Before: [basics](basics.en.md)
- Next: [expert theory](expert.en.md), [03 · Dockerfile](../03-dockerfile/overview.en.md)

## Sources

- [docker image save — Docker Docs](https://docs.docker.com/reference/cli/docker/image/save/)
- [docker image rm — Docker Docs](https://docs.docker.com/reference/cli/docker/image/rm/)
- [Pin base image versions — Docker Docs](https://docs.docker.com/build/building/best-practices/#pin-base-image-versions)
