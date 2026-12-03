---
title: "Exercises: Images and registries"
lang: en
track: docker
kind: module
doc: exercises
slug: 02-images-and-registries
part: 1
tags: [docker,images,layers,tags,digest,registry,docker-pull,docker-push]
versions: "Docker Engine 29.6 (containerd image store), Docker Registry 2"
status: draft
updated: 2026-12-03
---

# Exercises: Images and registries

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. Use names with the `learn-` prefix and free ports; do not touch other containers.

## 1. 🟢 Two names

**Task:** give `alpine:3.20` a second name `learn/alpine:custom` and check that the identifiers match.

**Expected result:** `same id: yes`.

<details><summary>Hint</summary>

`docker image inspect --format '{{.Id}}'` for both names.

</details>

<details><summary>Solution</summary>

```bash
docker tag alpine:3.20 learn/alpine:custom
a=$(docker image inspect alpine:3.20 --format '{{.Id}}')
b=$(docker image inspect learn/alpine:custom --format '{{.Id}}')
[ "$a" = "$b" ] && echo "same id: yes" || echo "same id: no"
docker rmi learn/alpine:custom
```

</details>

## 2. 🟢 Layers

**Task:** print the number of layers of `nginx:1.27-alpine`.

**Expected result:** `8 layers`.

<details><summary>Hint</summary>

The `.RootFS.Layers` field.

</details>

<details><summary>Solution</summary>

```bash
docker image inspect nginx:1.27-alpine --format '{{len .RootFS.Layers}} layers'
# 8 layers
```

</details>

## 3. 🟡 An image from a container

**Task:** create a container that writes `/note.txt`, look at `diff`, run `commit` and check that there are now 2 layers.

**Expected result:** `A /note.txt` and `layers=2`.

<details><summary>Hint</summary>

`docker run --name`, `diff`, `commit`, `image inspect`.

</details>

<details><summary>Solution</summary>

```bash
docker run --name learn-commit alpine:3.20 sh -c 'echo data > /note.txt'
docker diff learn-commit
docker commit learn-commit learn/committed:1
docker image inspect learn/committed:1 --format 'layers={{len .RootFS.Layers}}'
docker rm learn-commit
docker rmi learn/committed:1
```

</details>

## 4. 🔴 Your own registry

**Task:** start `registry:2` on port 15000, push `alpine:3.20` there as `learn/alpine:1` and show the catalog through `curl`.

**Expected result:** `{"repositories":["learn/alpine"]}`.

<details><summary>Hint</summary>

Tag with the `localhost:15000/` prefix; do not forget to remove the container.

</details>

<details><summary>Solution</summary>

```bash
docker run -d --name learn-reg -p 15000:5000 registry:2
docker tag alpine:3.20 localhost:15000/learn/alpine:1
docker push -q localhost:15000/learn/alpine:1
curl -s http://localhost:15000/v2/_catalog
docker rm -f learn-reg
docker rmi localhost:15000/learn/alpine:1
```

</details>
