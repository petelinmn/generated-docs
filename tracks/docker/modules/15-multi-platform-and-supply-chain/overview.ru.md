---
title: "Мультиплатформенность и цепочка поставки"
lang: ru
track: docker
kind: module
doc: overview
slug: 15-multi-platform-and-supply-chain
part: 3
levels: [1, 2, 3, 4]
tags: [docker,multi-platform,buildx,qemu,sbom,provenance,attestation,supply-chain,manifest-list]
versions: "Docker Engine 29.6 (Docker Desktop, WSL2), buildx"
status: draft
updated: 2026-12-28
---

# Мультиплатформенность и цепочка поставки

🌐 **Русский** · [English](overview.en.md)

> Один тег образа может содержать сборки для нескольких архитектур, а рядом с ними — подписи происхождения и список компонентов (SBOM).

## Коротко

**Мультиплатформенный образ** — индекс (manifest list), который ссылается на отдельные образы для `linux/amd64`, `linux/arm64` и других платформ; клиент получает подходящий. Собирается `docker buildx build --platform …` (эмуляция QEMU или нативные узлы). **Аттестации** (SBOM и provenance) — дополнительные манифесты в том же индексе: они описывают состав образа и способ сборки.

## Ключевые идеи

- **Платформа** = ОС/архитектура: `linux/amd64`, `linux/arm64`.
- **Индекс манифестов** выбирает образ под платформу клиента.
- **Эмуляция** позволяет запускать и собирать чужую архитектуру, но медленно.
- **Мультиплатформенный образ нельзя загрузить в локальное хранилище старого типа** — его обычно отправляют в реестр (`--push`); с containerd image store локальное хранение возможно.
- **SBOM** — перечень компонентов; **provenance** — как, где и из чего собран образ.
- **Аттестации хранятся как манифесты** с платформой `unknown/unknown`.

## Минимальный пример

```console
$ docker run --rm --platform linux/arm64 alpine:3.20 uname -m   # emulated (QEMU)
aarch64
$ docker run --rm --platform linux/amd64 alpine:3.20 uname -m
x86_64
```

Подробности — в [базовой теории](basics.ru.md).

## Когда нужно и когда нет

| Ситуация | Решение |
|---|---|
| Разработка на Apple Silicon, прод на amd64 | мультиплатформенная сборка |
| Нужен аудит состава образа | SBOM |
| Требования к цепочке поставки | provenance, подпись |
| Образ только для одной машины | одна платформа |

- ❌ Не включайте эмуляцию для тяжёлых сборок в CI, если есть нативные узлы.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | платформы, `--platform`, эмуляция |
| [2. Продвинутая теория](advanced.ru.md) | сборка и публикация, индекс, аттестации |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn docker 15-multi-platform-and-supply-chain level 5` |
| 6. Тесты | пока не создан — `/learn docker 15-multi-platform-and-supply-chain level 6` |

## Связанные материалы

- Раньше: [02 · Образы и реестры](../02-images-and-registries/overview.ru.md), [07 · Multi-stage и BuildKit](../07-multi-stage-and-buildkit/overview.ru.md), [11 · Реестры и CI](../11-registries-and-ci/overview.ru.md), [13 · Безопасность](../13-security-deep-dive/overview.ru.md)
- Рядом: [14 · Диагностика](../14-troubleshooting/overview.ru.md)
- CI/CD: [15 · Цепочка поставок](../../../cicd/modules/15-supply-chain/overview.ru.md) — attestations, подпись cosign, SLSA
- Безопасность приложений: [Зависимости и цепочка поставок](../../../application-security/modules/10-supply-chain/overview.ru.md)
