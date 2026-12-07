---
title: "Образы и реестры"
lang: ru
track: docker
kind: module
doc: overview
slug: 02-images-and-registries
part: 1
levels: [1, 2, 3, 4]
tags: [docker,images,layers,tags,digest,registry,docker-pull,docker-push]
versions: "Docker Engine 29.6 (containerd image store), Docker Registry 2"
status: draft
updated: 2026-12-04
---

# Образы и реестры

🌐 **Русский** · [English](overview.en.md)

> Образ — неизменяемый набор слоёв и метаданных, из которого создаются контейнеры; реестр — сервер, где образы хранят и откуда их скачивают.

## Коротко

**Образ** (image) состоит из слоёв файловой системы только для чтения и конфигурации (команда по умолчанию, переменные окружения, порты). У образа есть **имя** (`репозиторий:тег`) и **дайджест** (`sha256:…`) — хеш содержимого. **Реестр** (registry) — HTTP-сервис, куда образы отправляют (`push`) и откуда скачивают (`pull`): Docker Hub, GitHub Container Registry, локальный `registry:2`.

## Ключевые идеи

- **Слои:** образ — стопка слоёв; одинаковые слои хранятся и скачиваются один раз.
- **Тег — подвижная метка:** `alpine:3.20` может начать указывать на другой образ; дайджест неизменен.
- **Один образ — много тегов:** `docker tag` не копирует данные.
- **Имя образа:** `[реестр/][пользователь/]репозиторий[:тег]`; без реестра — Docker Hub, без тега — `latest`.
- **`docker commit`** снимает слой изменений контейнера, но воспроизводимые образы собирают из Dockerfile (модуль 03).
- **Реестр говорит по HTTP API:** список репозиториев и тегов можно получить обычным `curl`.

## Минимальный пример

```console
$ docker image inspect alpine:3.20 --format 'layers={{len .RootFS.Layers}} os={{.Os}} arch={{.Architecture}}'
layers=1 os=linux arch=amd64
```

В образе `alpine:3.20` один слой. Подробности — в [базовой теории](basics.ru.md).

## Когда нужно и когда нет

| Ситуация | Что делать |
|---|---|
| Нужно воспроизводимо доставить приложение | образ + реестр |
| Закрепить версию без сюрпризов | дайджест или точный тег |
| Быстрый эксперимент | `docker commit` допустим, но не для поставки |

- ❌ Не используйте `latest` в production: он указывает на разные образы в разное время.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | слои, теги, дайджесты, `pull`, `push`, локальный реестр |
| [2. Продвинутая теория](advanced.ru.md) | закрепление по дайджесту, `save`/`load`, `commit`, очистка |
| [3. Экспертная теория](expert.ru.md) | формат образа, manifest, справочник, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn docker 02-images-and-registries level 5` |
| 6. Тесты | пока не создан — `/learn docker 02-images-and-registries level 6` |

## Связанные материалы

- Раньше: [01 · Контейнеры и Docker](../01-containers-and-docker/overview.ru.md)
- Дальше: [03 · Dockerfile](../03-dockerfile/overview.ru.md)
- Оркестрация: [Kubernetes · Контейнеры](../../../kubernetes/modules/01-containers/overview.ru.md)
- Глубже: [11 · Реестры и CI](../11-registries-and-ci/overview.ru.md)
- [Облака: контейнеры в Azure](../../../cloud/modules/09-containers/overview.ru.md)
