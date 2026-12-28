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
updated: 2026-12-28
---

# Images and registries: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

Builds on [module 01](../01-containers-and-docker/basics.en.md). Output is from real runs (Docker Engine 29.6, containerd image store).

## What this module is about

[Module 01](../01-containers-and-docker/basics.en.md) started containers from ready-made images without explaining where they come from and how versions differ. For the shop it matters to know exactly which version of an application is running and to be able to deliver it to another server. By the end of the module the reader can:

- explain what a layer, a tag, a digest and a registry are;
- name an image with a full name and give it a second name;
- publish an image to a local registry and find it there;
- explain why a tag cannot be considered immutable while a digest can.

## The model: an image is a stack of layers with names

A **layer** is a set of file system changes; an image is a stack of layers plus metadata such as the start command. A **tag** is a readable name of a version (`1.0`, `3.20`) that points to an image and can be redirected to another. A **digest** is a hash of the image content of the form `sha256:…`: it determines the image unambiguously. A **registry** is a server where images are stored and from where they are downloaded; a registry itself is an HTTP API `/v2/…`.

An analogy: an image is a book, layers are chapters, a tag is the edition title on the cover, a digest is the ISBN. A publisher may release another book under the same title "1.0" while every book has its own ISBN.

```mermaid
flowchart LR
  L1[layer 1: base files] --> IMG[image]
  L2[layer 2: app files] --> IMG
  IMG --> D[digest sha256: content hash]
  T1[tag 1.0] -.-> IMG
  T2[tag latest] -.-> IMG
  IMG -->|push| R[(registry: localhost:15000)]
  R -->|pull| H[another host]
```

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

## A scenario: release 1.0 and a moved tag

The script publishes the shop image to a local registry under the tag `1.0`, remembers its digest, then publishes different content under the same tag (the role of a new build is played by `alpine:3.22`) and compares what is obtained by the tag and by the digest:

`tags.sh`:

```bash
#!/usr/bin/env bash
# A tag can move, a digest cannot: publish two "releases" under one tag and pin the first by digest.
set -u
docker rm -f learn-reg >/dev/null 2>&1
docker run -d --name learn-reg -p 15000:5000 registry:2 >/dev/null
sleep 2
R=localhost:15000/learn/shop
docker tag alpine:3.20 $R:1.0 && docker push -q $R:1.0 >/dev/null
D1=$(docker image inspect alpine:3.20 --format '{{index .RepoDigests 0}}' | cut -d@ -f2)
echo "release 1.0 -> $(echo $D1 | cut -c1-19)..."
docker tag alpine:3.22 $R:1.0 && docker push -q $R:1.0 >/dev/null        # the same tag, other content
curl -s http://localhost:15000/v2/learn/shop/tags/list
echo
echo "tag 1.0 now points to alpine 3.22: $(docker run --rm $R:1.0 cat /etc/alpine-release)"
echo "digest D1 still has the old one:   $(docker run --rm alpine@$D1 cat /etc/alpine-release)"
docker rm -f learn-reg >/dev/null
docker rmi $R:1.0 >/dev/null
```

```text
release 1.0 -> sha256:d9e853e87e55...
{"name":"learn/shop","tags":["1.0"]}

tag 1.0 now points to alpine 3.22: 3.22.8
digest D1 still has the old one:   3.20.10
```

### Walkthrough

- The first line remembers the digest of the original image: a hash of the content.
- The registry tag list after the second publication contains one `1.0`: the tag was overwritten and not added.
- Running by the tag `1.0` now gives Alpine 3.22.8 — another image under the same name.
- Running by the digest gives the former Alpine 3.20.10: content by hash cannot be changed.
- That is why reproducible deployments pin an image by a digest or by an immutable tag and do not use `latest`.

## When to use what

| Way to refer | Suits | Does not suit, better |
|---|---|---|
| tag `latest` | quick experiments on your machine | any deployment: the content is unknown |
| an exact tag (`1.4.2`) | readable releases with the convention "tags are not overwritten" | if the registry allows overwriting: a digest |
| a digest (`@sha256:…`) | reproducible deployment, security checks | manual work: unclear which version it is |
| `docker commit` | quickly save a state for an investigation | delivery: the image cannot be reproduced, a Dockerfile is needed ([module 03](../03-dockerfile/basics.en.md)) |

Comparison with analogues: npm and pip packages have versions and checksums and an image is the same for a whole file system. Registries are public (Docker Hub), cloud and your own; the safety of publishing is in [module 11](../11-registries-and-ci/basics.en.md).

## Try it yourself

1. Give a second name with `docker tag alpine:3.20 learn/alpine:custom` and remove it with `docker rmi learn/alpine:custom`. Will `alpine:3.20` stay?
2. Run `docker push learn/alpine:custom` without a registry address. Where does the image go and what does the server answer?
3. How to get the digest of a local image to pin it in `docker run`?

<details>
<summary>Answers</summary>

1. Yes: `rmi` removes only the name (`Untagged: learn/alpine:custom`) and the image with its other name `alpine:3.20` stays.
2. A name without an address means Docker Hub: the answer is `push access denied, repository does not exist or may require authorization`. For your own registry its address is needed in the name.
3. `docker image inspect alpine:3.20 --format '{{index .RepoDigests 0}}'` as in the scenario; then `docker run alpine@sha256:…`.

</details>

## Common beginner mistakes

- ❌ Treating a tag as immutable → ✅ a tag can be redirected; to pin strictly use a digest.
- ❌ Pushing without the registry address in the name → ✅ `docker tag` with the registry prefix, then `push`.
- ❌ Relying on `latest` → ✅ an exact tag.
- ❌ Building images with `commit` → ✅ a Dockerfile.

## Summary

- An image is a stack of layers and metadata; a container is a running image.
- A tag is a redirectable name, a digest is a content hash and does not change.
- An image is published to a registry under a name with the registry address; a registry itself is an HTTP API.
- `latest` and overwritable tags do not suit reproducible deployments.
- `docker commit` suits investigations and not delivery.

**Next:** how to describe the build of an image with a file so it can be repeated — in [module 03](../03-dockerfile/basics.en.md).

## Related materials

- Next: [advanced theory](advanced.en.md), [03 · Dockerfile](../03-dockerfile/overview.en.md)
- Before: [01 · Containers and Docker](../01-containers-and-docker/basics.en.md)

## Sources

- [What is an image? — Docker Docs](https://docs.docker.com/get-started/docker-concepts/the-basics/what-is-an-image/)
- [docker image tag — Docker Docs](https://docs.docker.com/reference/cli/docker/image/tag/)
- [Deploy a registry server — Docker Docs](https://docs.docker.com/registry/deploying/)
