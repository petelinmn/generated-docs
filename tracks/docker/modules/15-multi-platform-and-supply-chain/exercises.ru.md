---
title: "Упражнения: Мультиплатформенность и цепочка поставки"
lang: ru
track: docker
kind: module
doc: exercises
slug: 15-multi-platform-and-supply-chain
part: 3
tags: [docker,multi-platform,buildx,qemu,sbom,provenance,attestation,supply-chain,manifest-list]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2), buildx"
status: draft
updated: 2026-12-03
---

# Упражнения: Мультиплатформенность и цепочка поставки

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Используйте имена с префиксом `learn-` и свободные порты; чужие контейнеры не трогайте.

## 1. 🟢 Чужая архитектура

**Задача:** запустите `alpine:3.20` для `linux/arm64` и `linux/amd64` и выведите `uname -m`.

**Ожидаемый результат:** `aarch64` и `x86_64`.

<details><summary>Подсказка</summary>

`--platform`.

</details>

<details><summary>Решение</summary>

```bash
docker run --rm --platform linux/arm64 alpine:3.20 uname -m
docker run --rm --platform linux/amd64 alpine:3.20 uname -m
```

</details>

## 2. 🟡 Мультиплатформенная публикация

**Задача:** поднимите локальный реестр, соберите образ для двух платформ с `--push` и проверьте индекс.

**Ожидаемый результат:** платформы `linux/amd64` и `linux/arm64`.

<details><summary>Подсказка</summary>

`registry:2` на порту 15000; builder `docker-container` с `--driver-opt network=host`.

</details>

<details><summary>Решение</summary>

```bash
docker run -d --name learn-reg -p 15000:5000 registry:2
mkdir learn-mp && cd learn-mp
printf 'FROM alpine:3.20\nRUN uname -m > /arch\nCMD ["cat","/arch"]\n' > Dockerfile
docker buildx create --name learn-bx --driver docker-container --driver-opt network=host
docker buildx build --builder learn-bx --platform linux/amd64,linux/arm64 -t localhost:15000/learn/mp:1 --push .
docker buildx imagetools inspect localhost:15000/learn/mp:1 | grep Platform
docker buildx rm learn-bx
docker rm -f learn-reg
```

</details>

## 3. 🟡 Аттестации

**Задача:** добавьте SBOM и provenance при сборке и найдите аттестации в индексе.

**Ожидаемый результат:** запись `vnd.docker.reference.type: attestation-manifest`.

<details><summary>Подсказка</summary>

`--sbom=true --provenance=mode=max --push`.

</details>

<details><summary>Решение</summary>

```bash
docker run -d --name learn-reg -p 15000:5000 registry:2
mkdir learn-att && cd learn-att
printf 'FROM alpine:3.20\nRUN echo hi\n' > Dockerfile
docker buildx create --name learn-bx --driver docker-container --driver-opt network=host
docker buildx build --builder learn-bx --sbom=true --provenance=mode=max -t localhost:15000/learn/att:1 --push .
docker buildx imagetools inspect localhost:15000/learn/att:1 | grep -E 'Platform|vnd.docker'
docker buildx rm learn-bx
docker rm -f learn-reg
```

</details>
