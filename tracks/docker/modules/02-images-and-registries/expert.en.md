---
title: "Images and registries: expert"
lang: en
track: docker
kind: module
doc: expert
slug: 02-images-and-registries
part: 1
tags: [docker,images,layers,tags,digest,registry,docker-pull,docker-push]
versions: "Docker Engine 29.6 (containerd image store), Docker Registry 2"
status: draft
updated: 2026-12-03
---

# Images and registries: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md) and [advanced theory](advanced.en.md). Versions: Docker Engine 29.6, the OCI Image and Distribution specifications.

## Reference

| Command | Purpose |
|---|---|
| `docker pull` / `push` | download / upload an image |
| `docker image ls` | list local images |
| `docker image inspect` | metadata: layers, configuration, digests |
| `docker history` | instructions that created the layers |
| `docker tag` | add a name to an image |
| `docker rmi` / `image rm` | remove a name or an image |
| `docker save` / `load` | export/import an image as tar |
| `docker export` / `import` | export a container file system (no history or metadata) |
| `docker commit` | an image from a container |
| `docker image prune` | remove unused images |

| Name part | If omitted |
|---|---|
| registry | Docker Hub (`docker.io`) |
| user/organization | `library` for official images |
| tag | `latest` |

## Internals

- **Format:** an image per the OCI specification — a manifest (the list of layers and the configuration, each with its own digest), a configuration (JSON with the command, environment, history) and layers (tar archives of changes).
- **A layer as a diff:** a layer holds added and modified files and "whiteout" markers for deleted ones; a container stacks them through a union file system (overlayfs) and adds a writable layer on top.
- **Content addressing:** layers and manifests are named by the hash of their content, so identical layers of different images are stored and downloaded once.
- **Multi-architecture images:** a tag may point to a manifest *index* (one manifest per platform); Docker picks the manifest for your architecture (in our environment `linux/amd64`).
- **A registry:** implements the OCI distribution HTTP API (`/v2/`): images are manifests and blobs addressed by digest; tags are pointers to a manifest.
- **Image store:** Our environment (Docker Engine 29.6) uses the containerd image store; the image identifier in it matched the digest of the manifest/index.

## Gotchas

### 1. `latest` does not mean "the newest"

It is an ordinary tag. It may stay unchanged for years or be redirected to another image.

### 2. A secret in a layer stays in the image

A file added and then deleted in the next layer still lies in the earlier layer and can be read through `docker save`.

### 3. `docker rmi` by tag does not always delete data

If the image has other tags or containers run from it, the data stays.

### 4. `export` is not `save`

`docker export` writes the flat file system of a container, losing layers, history and configuration; `docker save` keeps the whole image.

### 5. `push` without a registry prefix

`docker push alpine:3.20` tries to write to `docker.io/library/alpine` and is refused.

## Trade-offs and alternatives

- **A tag or a digest:** readability against strict immutability.
- **Docker Hub, GHCR, cloud registries or your own `registry:2`:** availability and features (scanning, signing) against control and cost.
- **One layer or many:** more layers give better cache and reuse, but each layer has overhead.
- **An image from `commit` or from a Dockerfile:** speed of an experiment against reproducibility.

## Interview questions

<details><summary>1. What does an image consist of?</summary>

An ordered set of read-only file-system layers and a configuration (command, environment variables, ports, user).

→ [Basics](basics.en.md#layers)

</details>

<details><summary>2. How does a tag differ from a digest?</summary>

A tag is a mutable label that can be redirected to another image. A digest is a content hash and never changes.

→ [Advanced](advanced.en.md#pinning-by-digest)

</details>

<details><summary>3. Does `docker tag` copy data?</summary>

No. It creates one more name for the same image; the identifier stays the same.

→ [Basics](basics.en.md#names-tags-and-digests)

</details>

<details><summary>4. What is `latest`?</summary>

The default tag when no tag is given. It is an ordinary name, not 'the newest version': it points to whatever the author published under that tag.

→ [Basics](basics.en.md#names-tags-and-digests)

</details>

<details><summary>5. How to push an image to a local registry?</summary>

Retag it with the registry address (`docker tag img localhost:15000/ns/img:1`) and run `docker push` with that name.

→ [Basics](basics.en.md#a-local-registry-push-and-pull)

</details>

<details><summary>6. Gotcha: an image cannot be pushed as `alpine:3.20`. Why?</summary>

The name has no address of your registry: Docker assumes Docker Hub and the `library/alpine` repository, where you have no rights.

→ [Basics](basics.en.md#a-local-registry-push-and-pull)

</details>

<details><summary>7. What is wrong with `docker commit`?</summary>

The image cannot be reproduced from a description: it is unclear what was changed and why. For delivery, images are built from a Dockerfile.

→ [Basics](basics.en.md#creating-an-image-from-a-container)

</details>

<details><summary>8. How to move an image without a registry?</summary>

`docker save -o file.tar image` and `docker load -i file.tar` on the other machine.

→ [Advanced](advanced.en.md#moving-images-without-a-registry)

</details>

<details><summary>9. What happens on `docker rmi` of an image with several tags by one of them?</summary>

Only that tag is removed; the image is deleted when no tags and no containers remain.

→ [Advanced](advanced.en.md#removing-names-and-images)

</details>

<details><summary>10. Why pin a base image by digest?</summary>

For reproducibility: a tag may start to point to another image, a digest cannot.

→ [Advanced](advanced.en.md#pinning-by-digest)

</details>

<details><summary>11. Can you get a registry's tag list without Docker?</summary>

Yes: a registry serves an HTTP API, for example `GET /v2/<name>/tags/list`.

→ [Basics](basics.en.md#a-local-registry-push-and-pull)

</details>

<details><summary>12. What is stored in a layer?</summary>

A set of file-system changes (added, modified, deleted files) relative to the previous layer, as an archive.

→ [Expert](expert.en.md#internals)

</details>

## Related materials

- Before: [basics](basics.en.md), [advanced theory](advanced.en.md)
- Next: [03 · Dockerfile](../03-dockerfile/overview.en.md)
- In Kubernetes: [Containers](../../../kubernetes/modules/01-containers/overview.en.md)

## Sources

- [OCI Image Format Specification](https://github.com/opencontainers/image-spec/blob/main/spec.md)
- [OCI Distribution Specification](https://github.com/opencontainers/distribution-spec/blob/main/spec.md)
- [containerd image store — Docker Docs](https://docs.docker.com/engine/storage/containerd/)
- [docker image history — Docker Docs](https://docs.docker.com/reference/cli/docker/image/history/)
