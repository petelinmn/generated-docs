---
title: "Упражнения: Образы и реестры"
lang: ru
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

# Упражнения: Образы и реестры

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Используйте имена с префиксом `learn-` и свободные порты; чужие контейнеры не трогайте.

## 1. 🟢 Два имени

**Задача:** дайте образу `alpine:3.20` второе имя `learn/alpine:custom` и убедитесь, что идентификаторы совпадают.

**Ожидаемый результат:** `same id: yes`.

<details><summary>Подсказка</summary>

`docker image inspect --format '{{.Id}}'` для обоих имён.

</details>

<details><summary>Решение</summary>

```bash
docker tag alpine:3.20 learn/alpine:custom
a=$(docker image inspect alpine:3.20 --format '{{.Id}}')
b=$(docker image inspect learn/alpine:custom --format '{{.Id}}')
[ "$a" = "$b" ] && echo "same id: yes" || echo "same id: no"
docker rmi learn/alpine:custom
```

</details>

## 2. 🟢 Слои

**Задача:** выведите число слоёв образа `nginx:1.27-alpine`.

**Ожидаемый результат:** `8 layers`.

<details><summary>Подсказка</summary>

Поле `.RootFS.Layers`.

</details>

<details><summary>Решение</summary>

```bash
docker image inspect nginx:1.27-alpine --format '{{len .RootFS.Layers}} layers'
# 8 layers
```

</details>

## 3. 🟡 Образ из контейнера

**Задача:** создайте контейнер, записывающий `/note.txt`, посмотрите `diff`, сделайте `commit` и проверьте, что слоёв стало 2.

**Ожидаемый результат:** `A /note.txt` и `layers=2`.

<details><summary>Подсказка</summary>

`docker run --name`, `diff`, `commit`, `image inspect`.

</details>

<details><summary>Решение</summary>

```bash
docker run --name learn-commit alpine:3.20 sh -c 'echo data > /note.txt'
docker diff learn-commit
docker commit learn-commit learn/committed:1
docker image inspect learn/committed:1 --format 'layers={{len .RootFS.Layers}}'
docker rm learn-commit
docker rmi learn/committed:1
```

</details>

## 4. 🔴 Свой реестр

**Задача:** поднимите `registry:2` на порту 15000, отправьте туда `alpine:3.20` как `learn/alpine:1` и покажите каталог через `curl`.

**Ожидаемый результат:** `{"repositories":["learn/alpine"]}`.

<details><summary>Подсказка</summary>

Тег с префиксом `localhost:15000/`; не забудьте удалить контейнер.

</details>

<details><summary>Решение</summary>

```bash
docker run -d --name learn-reg -p 15000:5000 registry:2
docker tag alpine:3.20 localhost:15000/learn/alpine:1
docker push -q localhost:15000/learn/alpine:1
curl -s http://localhost:15000/v2/_catalog
docker rm -f learn-reg
docker rmi localhost:15000/learn/alpine:1
```

</details>
