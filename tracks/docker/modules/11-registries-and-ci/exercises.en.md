---
title: "Exercises: Registries and CI"
lang: en
track: docker
kind: module
doc: exercises
slug: 11-registries-and-ci
part: 2
tags: [docker,registry,image-tags,semver,build-cache,ci,github-actions,ghcr]
versions: "Docker Engine 29.6, Buildx, Distribution registry 2"
status: draft
updated: 2026-12-03
---

# Exercises: Registries and CI

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Use names with the `learn-` prefix and free ports; do not touch other containers.

## 1. 🟢 Three tags

**Task:** build an image with tags `1.0.0`, `1` and `latest` and push it to a local `registry:2` on port 15000.

**Expected result:** a tag list with `latest`, `1.0.0`, `1`.

<details><summary>Hint</summary>

`-t` three times; `push --all-tags`.

</details>

<details><summary>Solution</summary>

```bash
docker run -d --name learn-reg -p 15000:5000 registry:2; sleep 3
mkdir learn-r && cd learn-r && printf 'FROM alpine:3.20\nCMD ["echo","hi"]\n' > Dockerfile
docker build -q -t localhost:15000/learn/app:1.0.0 -t localhost:15000/learn/app:1 -t localhost:15000/learn/app:latest . >/dev/null
docker push -q --all-tags localhost:15000/learn/app >/dev/null
curl -s http://localhost:15000/v2/learn/app/tags/list
cd .. && rm -rf learn-r
```

</details>

## 2. 🟡 One digest

**Task:** check that `1.0.0` and `latest` have the same `Docker-Content-Digest`.

**Expected result:** two identical values.

<details><summary>Hint</summary>

`curl -sI` with an `Accept` header.

</details>

<details><summary>Solution</summary>

```bash
A='Accept: application/vnd.oci.image.index.v1+json, application/vnd.oci.image.manifest.v1+json, application/vnd.docker.distribution.manifest.v2+json'
for t in 1.0.0 latest; do
  curl -sI -H "$A" http://localhost:15000/v2/learn/app/manifests/$t | grep -i docker-content-digest
done
```

</details>

## 3. 🔴 Cache in a registry

**Task:** run a build with `--cache-to`/`--cache-from type=registry` and check that a cache repository appears in the catalog.

**Expected result:** `learn/cache` in `_catalog`.

<details><summary>Hint</summary>

The cache repository is separate from the image. The Dockerfile needs at least one `RUN` step: with no build steps there is nothing to cache.

</details>

<details><summary>Solution</summary>

```bash
cd learn-r 2>/dev/null || { mkdir learn-r && cd learn-r && printf 'FROM alpine:3.20\nRUN echo built > /v.txt\nCMD ["cat","/v.txt"]\n' > Dockerfile; }
docker buildx build -q --cache-to type=registry,ref=localhost:15000/learn/cache:buildcache \
  --cache-from type=registry,ref=localhost:15000/learn/cache:buildcache \
  -t localhost:15000/learn/app:2.0.0 --push .
curl -s http://localhost:15000/v2/_catalog
cd .. && rm -rf learn-r
docker rm -f learn-reg
docker rmi localhost:15000/learn/app:1.0.0 localhost:15000/learn/app:1 localhost:15000/learn/app:latest localhost:15000/learn/app:2.0.0
```

</details>
