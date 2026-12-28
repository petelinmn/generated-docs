---
title: "Практикум: несколько платформ и цепочка поставки"
lang: ru
track: docker
kind: module
doc: practice
slug: 15-multi-platform-and-supply-chain
part: 3
tags: [docker,multi-platform,buildx,qemu,sbom,provenance,attestation,supply-chain,manifest-list]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2), buildx"
status: draft
updated: 2026-12-28
---

# Практикум: несколько платформ и цепочка поставки

🌐 **Русский** · [English](practice.en.md)

Запуск и сборка образа под amd64 и arm64, один тег на две платформы, SBOM и provenance. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужны Docker Desktop или Docker Engine с containerd image store и эмуляцией QEMU.

```bash
docker pull -q --platform linux/amd64 alpine:3.20
docker run -d --name learn-reg -p 15000:5000 registry:2
mkdir -p /tmp/docker15 && cd /tmp/docker15
docker buildx version | cut -c1-40
```

```text
docker.io/library/alpine:3.20
<id>
github.com/docker/buildx v0.30.1-desktop
```

## Часть 1. Чужая архитектура

```bash
docker run --rm --platform linux/arm64 alpine:3.20 uname -m     # emulated
docker run --rm --platform linux/amd64 alpine:3.20 uname -m
```

```text
aarch64
x86_64
```

## Часть 2. Сборка под две платформы

```bash
printf 'FROM alpine:3.20\nRUN uname -m > built-on\nCMD ["sh", "-c", "echo built on $(cat built-on), running on $(uname -m)"]\n' > Dockerfile
R=localhost:15000/learn/multi-arch:1
docker build -q --platform linux/amd64,linux/arm64 -t $R .
docker push -q $R
docker buildx imagetools inspect $R | grep -E 'Platform'
docker run --rm --platform linux/arm64 $R
docker run --rm --platform linux/amd64 $R
```

```text
sha256:<id>
localhost:15000/learn/multi-arch:1
  Platform:    linux/amd64
  Platform:    linux/arm64
  Platform:    unknown/unknown
  Platform:    unknown/unknown
built on aarch64, running on aarch64
built on x86_64, running on x86_64
```

**Проверка:** один тег, а каждая платформа получает свой образ.

## Часть 3. SBOM и provenance

```bash
docker build -q --sbom=true --provenance=mode=max -t localhost:15000/learn/attest:1 .
docker push -q localhost:15000/learn/attest:1
docker buildx imagetools inspect localhost:15000/learn/attest:1 --format '{{if .SBOM}}SBOM present{{else}}no SBOM{{end}}'
docker buildx imagetools inspect localhost:15000/learn/attest:1 --format '{{json .Provenance}}' | grep -oE '"buildType": *"[^"]+"' | head -1
```

```text
sha256:<id>
localhost:15000/learn/attest:1
SBOM present"buildType": "https://mobyproject.org/buildkit@v1"
```

## Убрать за собой

```bash
docker rm -f learn-reg
docker rmi localhost:15000/learn/multi-arch:1 localhost:15000/learn/attest:1 > /dev/null && echo removed
cd ~ && rm -rf /tmp/docker15
```

```text
learn-reg
removed
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
