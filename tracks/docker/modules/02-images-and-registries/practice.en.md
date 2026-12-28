---
title: "Practicum: images and registries"
lang: en
track: docker
kind: module
doc: practice
slug: 02-images-and-registries
part: 1
tags: [docker,images,layers,tags,digest,registry,docker-pull,docker-push]
versions: "Docker Engine 29.6 (containerd image store), Docker Registry 2"
status: draft
updated: 2026-12-28
---

# Practicum: images and registries

🌐 [Русский](practice.ru.md) · **English**

Image layers and tags, a local registry of your own, `commit`, digests and moving an image as a file. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

A running Docker and `curl` are needed, port 15000 must be free.

```bash
docker pull -q alpine:3.20
docker pull -q alpine:3.22
docker pull -q registry:2
mkdir -p /tmp/docker02 && cd /tmp/docker02
```

```text
docker.io/library/alpine:3.20
docker.io/library/alpine:3.22
docker.io/library/registry:2
```

## Part 1. Layers and the history of an image

```bash
docker image inspect alpine:3.20 --format 'layers={{len .RootFS.Layers}} os={{.Os}} arch={{.Architecture}}'
docker history alpine:3.20 --format '{{.Size}}  {{.CreatedBy}}' | cut -c1-70    # the newest step is on top
```

```text
layers=1 os=linux arch=amd64
0B  CMD ["/bin/sh"]
8.47MB  ADD alpine-minirootfs-3.20.10-x86_64.tar.gz …
```

## Part 2. Tags: several names of one image

```bash
docker tag alpine:3.20 learn/alpine:custom                                   # a second name, no copy
docker image ls learn/alpine --format '{{.Repository}}:{{.Tag}}'
test "$(docker image inspect -f '{{.Id}}' alpine:3.20)" = "$(docker image inspect -f '{{.Id}}' learn/alpine:custom)" && echo "same image id"
```

```text
learn/alpine:custom
same image id
```

## Part 3. A registry of your own

```bash
docker run -d --name learn-reg -p 15000:5000 registry:2                      # a registry in a container
sleep 2
docker tag alpine:3.20 localhost:15000/learn/alpine:1                        # the registry address is part of the name
docker push -q localhost:15000/learn/alpine:1
curl -s http://localhost:15000/v2/_catalog                                   # repositories of the registry
curl -s http://localhost:15000/v2/learn/alpine/tags/list
```

```text
<id>
localhost:15000/learn/alpine:1
{"repositories":["learn/alpine"]}
{"name":"learn/alpine","tags":["1"]}
```

**Check:** the catalogue contains `learn/alpine` with tag `1`.

## Part 4. A tag moves, a digest does not

```bash
docker image inspect -f '{{index .RepoDigests 0}}' alpine:3.20 | cut -d@ -f2 > digest.txt   # the digest of 3.20
docker tag alpine:3.22 localhost:15000/learn/alpine:1                        # the same tag, other content
docker push -q localhost:15000/learn/alpine:1
docker run --rm localhost:15000/learn/alpine:1 sh -c 'cat $(echo /etc/alpine-release)'     # the tag now gives 3.22
docker run --rm alpine@$(cat digest.txt) sh -c 'cat $(echo /etc/alpine-release)'           # the digest still gives 3.20
```

```text
localhost:15000/learn/alpine:1
3.22.8
3.20.10
```

**Check:** the same tag gave the new version, the digest the old one.

## Part 5. An image from a container

```bash
docker run --name learn-commit alpine:3.20 sh -c 'echo data > note.txt'      # change the file system
docker diff learn-commit                                                     # A = added
docker commit learn-commit learn/committed:1                                 # freeze it as a new layer
docker image inspect learn/committed:1 --format 'layers={{len .RootFS.Layers}}'
```

```text
A /note.txt
sha256:<id>
layers=2
```

`commit` is good for investigating; reproducible images are built from a Dockerfile.

## Part 6. Moving without a registry

```bash
docker save -o alpine.tar learn/alpine:custom                                # image -> file
docker rmi learn/alpine:custom                                               # removes the name only
docker load -i alpine.tar                                                    # file -> image
ls -lh alpine.tar | awk '{print $5}'
```

```text
Untagged: learn/alpine:custom
Loaded image: learn/alpine:custom
7.5M
```

## Cleaning up

```bash
docker rm -f learn-reg learn-commit
docker rmi learn/alpine:custom learn/committed:1 localhost:15000/learn/alpine:1
cd ~ && rm -rf /tmp/docker02
```

```text
learn-reg
learn-commit
Untagged: learn/alpine:custom
Untagged: learn/committed:1
Deleted: sha256:<id>
Untagged: localhost:15000/learn/alpine:1
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
