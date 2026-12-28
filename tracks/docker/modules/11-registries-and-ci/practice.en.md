---
title: "Practicum: registries and CI"
lang: en
track: docker
kind: module
doc: practice
slug: 11-registries-and-ci
part: 2
tags: [docker,registry,image-tags,semver,build-cache,ci,github-actions,ghcr]
versions: "Docker Engine 29.6, Buildx, Distribution registry 2"
status: draft
updated: 2026-12-28
---

# Practicum: registries and CI

🌐 [Русский](practice.ru.md) · **English**

Release tags, pushing to a local registry, the digest, the build cache in a registry and deleting a manifest. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

A local registry on port 15000 stands in for a real one.

```bash
docker pull -q alpine:3.20
docker run -d --name learn-reg -p 15000:5000 -e REGISTRY_STORAGE_DELETE_ENABLED=true registry:2
mkdir -p /tmp/docker11 && cd /tmp/docker11
```

```text
docker.io/library/alpine:3.20
<id>
```

## Part 1. Release tags

```bash
printf 'FROM alpine:3.20\nARG VERSION=dev\nRUN echo "$VERSION" > version\nCMD ["cat", "version"]\n' > Dockerfile
R=localhost:15000/learn/app
docker build -q --build-arg VERSION=1.0.0 -t $R:1.0.0 -t $R:1 -t $R:latest .       # one image, three tags
docker push -q --all-tags $R
curl -s http://localhost:15000/v2/learn/app/tags/list
docker run --rm $R:1.0.0
```

```text
sha256:<id>
localhost:15000/learn/app
{"name":"learn/app","tags":["1.0.0","1","latest"]}
1.0.0
```

## Part 2. The digest

```bash
digest() { curl -sI -H "Accept: application/vnd.oci.image.index.v1+json, application/vnd.oci.image.manifest.v1+json, application/vnd.docker.distribution.manifest.v2+json, application/vnd.docker.distribution.manifest.list.v2+json" http://localhost:15000/v2/learn/app/manifests/$1 | tr -d '\r' | awk 'tolower($1)=="docker-content-digest:"{print $2}'; }
digest 1.0.0 | cut -c1-19
test "$(digest 1.0.0)" = "$(digest latest)" && echo "1.0.0 and latest: same digest"
```

```text
sha256:cd1b5339ae58
1.0.0 and latest: same digest
```

**Check:** one image under different tags has one digest.

## Part 3. The build cache in a registry

The cache metadata goes into the image itself. A clean CI machine has no local cache and `--cache-from` takes the layers from the registry.

```bash
docker build -q --build-arg VERSION=1.0.1 --build-arg BUILDKIT_INLINE_CACHE=1 -t $R:cache .
docker push -q $R:cache
docker build --progress=plain --cache-from $R:cache --build-arg VERSION=1.0.1 -t $R:cache2 . 2>&1 | grep -E 'CACHED|importing cache' | head -4
```

```text
sha256:<id>
localhost:15000/learn/app:cache
#5 importing cache manifest from localhost:15000/learn/app:cache
#6 CACHED
```

## Part 4. Deleting from the registry

```bash
curl -s -o /dev/null -w '%{http_code}\n' -X DELETE http://localhost:15000/v2/learn/app/manifests/$(digest 1.0.0)   # 202: accepted
curl -s http://localhost:15000/v2/learn/app/tags/list
MSYS_NO_PATHCONV=1 docker exec learn-reg registry garbage-collect /etc/docker/registry/config.yml 2>&1 | tail -2
```

```text
202
{"name":"learn/app","tags":["cache"]}
blob eligible for deletion: sha256:<id>
time="2026-12-28T16:27:28.745053733Z" level=info msg="Deleting blob: /docker/registry/v2/blobs/sha256/cd/<id>" go.version=go1.20.8 instance.id=1fff54b3-439c-...
```

## Cleaning up

```bash
docker rm -f learn-reg
docker rmi $R:1.0.0 $R:1 $R:latest $R:cache $R:cache2 > /dev/null && echo removed
cd ~ && rm -rf /tmp/docker11
```

```text
learn-reg
removed
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
