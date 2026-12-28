---
title: "Мультиплатформенность: продвинутый уровень"
lang: ru
track: docker
kind: module
doc: advanced
slug: 15-multi-platform-and-supply-chain
part: 3
tags: [docker,multi-platform,buildx,qemu,sbom,provenance,attestation,supply-chain,manifest-list]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2), buildx"
status: draft
updated: 2026-12-28
---

# Мультиплатформенность: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

Опирается на [основы](basics.ru.md) и [реестры и CI](../11-registries-and-ci/advanced.ru.md). Вывод — из реальных запусков с локальным реестром `localhost:15000` (контейнер `registry:2`).

## Сборка и публикация

```console
$ docker buildx build --platform linux/amd64,linux/arm64 -t localhost:15000/learn/mp:1 --push .
pushed
$ docker buildx imagetools inspect localhost:15000/learn/mp:1 | grep Platform
  Platform:    linux/amd64
  Platform:    linux/arm64
  Platform:    unknown/unknown
  Platform:    unknown/unknown
$ docker run --rm --platform linux/arm64 localhost:15000/learn/mp:1
aarch64
$ docker run --rm --platform linux/amd64 localhost:15000/learn/mp:1
x86_64
```

- Одна команда собрала образы для двух платформ и отправила индекс в реестр.
- `imagetools inspect` показывает платформы: `linux/amd64`, `linux/arm64` и две записи `unknown/unknown` — это аттестации (по одной на платформу), которые buildx добавляет по умолчанию (provenance в режиме `min`).
- `docker run --platform …` подтянул нужный вариант: `aarch64` и `x86_64`.

## SBOM и provenance

```console
$ docker buildx build --sbom=true --provenance=mode=max -t localhost:15000/learn/att:1 --push .
pushed
$ docker buildx imagetools inspect localhost:15000/learn/att:1 | grep -E 'Platform|Attestation|vnd.docker'
MediaType: application/vnd.oci.image.index.v1+json
  MediaType:   application/vnd.oci.image.manifest.v1+json
  Platform:    linux/amd64
  MediaType:   application/vnd.oci.image.manifest.v1+json
  Platform:    unknown/unknown
    vnd.docker.reference.type:   attestation-manifest
```

- `--sbom=true` добавляет SBOM, `--provenance=mode=max` — подробное provenance.
- Аттестации лежат в индексе как манифесты с `vnd.docker.reference.type: attestation-manifest`.
- Вывод `grep` сокращён до платформы и типа; полный вывод длиннее.

## Лучшие практики

- Собирайте мультиплатформенные образы в CI на нативных узлах, когда возможно.
- Публикуйте SBOM и provenance; подписывайте образы.
- Проверяйте индекс после публикации (`imagetools inspect`).
- Фиксируйте базовые образы по digest.

## Частые ошибки

- ❌ `--load` для нескольких платформ в классическом хранилище → ✅ `--push` или containerd image store.
- ❌ Ожидать, что `unknown/unknown` — ошибка → ✅ это аттестации.
- ❌ Не фиксировать версии базовых образов → ✅ digest.

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)

## Источники

- [Multi-platform builds — Docker Docs](https://docs.docker.com/build/building/multi-platform/)
- [SBOM attestations — Docker Docs](https://docs.docker.com/build/metadata/attestations/sbom/)
- [Provenance attestations — Docker Docs](https://docs.docker.com/build/metadata/attestations/slsa-provenance/)
- [docker buildx imagetools inspect — Docker Docs](https://docs.docker.com/reference/cli/docker/buildx/imagetools/inspect/)
