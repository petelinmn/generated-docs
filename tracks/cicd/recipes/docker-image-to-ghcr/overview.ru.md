---
title: "Образ Docker в GHCR"
lang: ru
track: cicd
kind: recipe
doc: overview
slug: docker-image-to-ghcr
part: 2
levels: [1, 2, 3, 4]
tags: [cicd, docker, ghcr, container-registry, supply-chain, buildkit]
versions: "Docker 29.6.1 (BuildKit 0.31), docker/metadata-action 6, actionlint 1.7.12"
status: draft
updated: 2026-12-04
---

# Образ Docker в GHCR

🌐 **Русский** · [English](overview.en.md)

> Конвейер собирает образ приложения, помечает его тегами из git и публикует в GitHub Container Registry.

## Коротко

Для GHCR не нужны сторонние секреты: достаточно `GITHUB_TOKEN` с правом `packages: write`. Production-версия добавляет теги и метки из `docker/metadata-action`, кэш BuildKit и аттестацию происхождения. Команды Docker выполнены с локальным registry вместо GHCR, код `metadata-action` запускался отдельно в контейнере, workflow проверены actionlint; на GitHub ничего не публиковалось.

## Ключевые идеи

- Тег — изменяемая ссылка, дайджест — неизменяемая.
- Теги вычисляются из события git, а не пишутся руками.
- В pull request образ собирается, но не публикуется.
- Секреты сборки передаются через `--secret`, а не `ARG`.
- Развёртывают тот образ, который проверили: по дайджесту.

## Минимальный пример

```bash
echo "$TOKEN" | docker login ghcr.io -u USER --password-stdin
docker build -t ghcr.io/owner/app:1.0.0 .
docker push ghcr.io/owner/app:1.0.0
```

## Когда использовать и когда нет

| Ситуация | Решение |
|---|---|
| Код и образы на GitHub | GHCR и `GITHUB_TOKEN` |
| Развёртывание в облаке провайдера | его registry с входом по OIDC |
| Только библиотека | пакет, а не образ |
| Образ нужен кластеру | затем выкатка в Kubernetes |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | вход, сборка и публикация по push |
| [2. Продвинутая теория](advanced.ru.md) | теги из git, кэш, метки, публикация по тегу, дайджесты |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn cicd docker-image-to-ghcr level 5` |
| 6. Тесты | пока не создан — `/learn cicd docker-image-to-ghcr level 6` |

## Связанные материалы

- [08 · Контейнеры в CI](../../modules/08-containers-in-ci/overview.ru.md)
- [15 · Цепочка поставок](../../modules/15-supply-chain/overview.ru.md)
- [Образы и registry](../../../docker/modules/02-images-and-registries/overview.ru.md)
- [Multi-stage и BuildKit](../../../docker/modules/07-multi-stage-and-buildkit/overview.ru.md)
- [Registry и CI](../../../docker/modules/11-registries-and-ci/overview.ru.md)
- [Облака: контейнеры в Azure](../../../cloud/modules/09-containers/overview.ru.md)
