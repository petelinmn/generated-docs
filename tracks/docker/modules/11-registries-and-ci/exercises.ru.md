---
title: "Упражнения: Реестры и CI"
lang: ru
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

# Упражнения: Реестры и CI

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Используйте имена с префиксом `learn-` и свободные порты; чужие контейнеры не трогайте.

## 1. 🟢 Три тега

**Задача:** соберите образ с тегами `1.0.0`, `1` и `latest` и отправьте в локальный реестр `registry:2` на порту 15000.

**Ожидаемый результат:** список тегов `latest`, `1.0.0`, `1`.

<details><summary>Подсказка</summary>

`-t` три раза; `push --all-tags`.

</details>

<details><summary>Решение</summary>

```bash
docker run -d --name learn-reg -p 15000:5000 registry:2; sleep 3
mkdir learn-r && cd learn-r && printf 'FROM alpine:3.20\nCMD ["echo","hi"]\n' > Dockerfile
docker build -q -t localhost:15000/learn/app:1.0.0 -t localhost:15000/learn/app:1 -t localhost:15000/learn/app:latest . >/dev/null
docker push -q --all-tags localhost:15000/learn/app >/dev/null
curl -s http://localhost:15000/v2/learn/app/tags/list
cd .. && rm -rf learn-r
```

</details>

## 2. 🟡 Один дайджест

**Задача:** убедитесь, что у `1.0.0` и `latest` совпадает `Docker-Content-Digest`.

**Ожидаемый результат:** два одинаковых значения.

<details><summary>Подсказка</summary>

`curl -sI` с заголовком `Accept`.

</details>

<details><summary>Решение</summary>

```bash
A='Accept: application/vnd.oci.image.index.v1+json, application/vnd.oci.image.manifest.v1+json, application/vnd.docker.distribution.manifest.v2+json'
for t in 1.0.0 latest; do
  curl -sI -H "$A" http://localhost:15000/v2/learn/app/manifests/$t | grep -i docker-content-digest
done
```

</details>

## 3. 🔴 Кэш в реестре

**Задача:** выполните сборку с `--cache-to`/`--cache-from type=registry` и убедитесь, что в каталоге появился репозиторий кэша.

**Ожидаемый результат:** `learn/cache` в `_catalog`.

<details><summary>Подсказка</summary>

Репозиторий кэша — отдельный от образа. В Dockerfile нужен хотя бы один шаг `RUN`: без шагов сборки кэшировать нечего.

</details>

<details><summary>Решение</summary>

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
