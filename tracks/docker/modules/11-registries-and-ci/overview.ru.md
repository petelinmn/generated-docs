---
title: "Реестры и CI"
lang: ru
track: docker
kind: module
doc: overview
slug: 11-registries-and-ci
part: 2
levels: [1, 2, 3, 4]
tags: [docker,registry,image-tags,semver,build-cache,ci,github-actions,ghcr]
versions: "Docker Engine 29.6, Buildx, Distribution registry 2"
status: draft
updated: 2026-12-28
---

# Реестры и CI

🌐 **Русский** · [English](overview.en.md)

> В CI образ собирают автоматически, помечают понятными тегами и отправляют в реестр, откуда его забирает среда развёртывания.

## Коротко

Конвейер непрерывной интеграции (CI) собирает образ на каждый коммит, помечает его **тегами** (версия, хеш коммита), отправляет в **реестр** и использует **кэш сборки** из реестра или CI, чтобы не собирать всё заново. Теги — подвижные указатели, дайджест — неизменяемый идентификатор: развёртывают по дайджесту или неизменяемому тегу.

## Ключевые идеи

- **Стратегия тегов:** `1.0.0`, `1`, `latest` и хеш коммита; один образ — несколько тегов.
- **Дайджест:** у `1.0.0` и `latest` один и тот же дайджест, если они указывают на один образ.
- **Кэш сборки в реестре:** `--cache-to/--cache-from type=registry`.
- **CI:** вход в реестр, сборка, отправка; секреты — из хранилища CI.
- **Неизменяемость:** не перезаписывайте релизные теги.
- **Права:** минимально необходимые для публикации.

## Минимальный пример

```console
$ docker build -t localhost:15000/learn/app:1.0.0 -t localhost:15000/learn/app:1 -t localhost:15000/learn/app:latest .
$ docker push --all-tags localhost:15000/learn/app
$ curl -s http://localhost:15000/v2/learn/app/tags/list
{"name":"learn/app","tags":["latest","1.0.0","1"]}
$ curl -sI -H "Accept: application/vnd.oci.image.index.v1+json, …" http://localhost:15000/v2/learn/app/manifests/1.0.0   # Docker-Content-Digest
sha256:50b37e2178bb...
1.0.0 and latest: same digest
```

Подробности — в [базовой теории](basics.ru.md).

## Когда нужно и когда нет

| Ситуация | Что использовать |
|---|---|
| Команда собирает образы автоматически | CI + реестр |
| Быстрая пересборка в CI | кэш сборки в реестре/CI |
| Закрытая сеть | локальный реестр |
| Одна машина | достаточно локального образа |

- ❌ Не развёртывайте по `latest`: он меняется со временем.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | теги, push нескольких тегов, дайджест, API реестра |
| [2. Продвинутая теория](advanced.ru.md) | кэш сборки в реестре, CI-конвейер, права и очистка |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn docker 11-registries-and-ci level 5` |
| 6. Тесты | пока не создан — `/learn docker 11-registries-and-ci level 6` |

## Связанные материалы

- Раньше: [02 · Образы и реестры](../02-images-and-registries/overview.ru.md), [07 · Многоэтапная сборка и BuildKit](../07-multi-stage-and-buildkit/overview.ru.md)
- Дальше: [12 · Внутреннее устройство](../12-internals/overview.ru.md)
- В Kubernetes: [GitOps](../../../kubernetes/modules/20-gitops/overview.ru.md)
- Дальше: [15](../15-multi-platform-and-supply-chain/overview.ru.md)
- Весь CI/CD: [трек CI/CD](../../../cicd/overview.ru.md)
- Синтаксис workflow: [CI/CD: основы GitHub Actions](../../../cicd/modules/03-github-actions-basics/overview.ru.md)
- Кэш и артефакты в CI: [CI/CD · 04 Сборка и тесты в CI](../../../cicd/modules/04-build-and-test/overview.ru.md)
