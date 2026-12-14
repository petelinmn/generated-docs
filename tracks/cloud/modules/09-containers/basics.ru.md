---
title: "09 · Контейнеры в Azure: базовая теория"
lang: ru
track: cloud
kind: module
doc: basics
slug: 09-containers
part: 2
tags: [containers, container-registry, container-apps, aks, health-checks]
versions: "Azure Container Registry; Azure Container Apps; AKS; Docker; .NET 11"
status: draft
updated: 2026-12-08
---

# 09 · Контейнеры в Azure: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Где хранить образы и где их запускать.

## Container Registry

| SKU | Включённое хранилище | Особенности |
|---|---|---|
| Basic | 10 ГиБ | для обучения и малых проектов |
| Standard | 100 ГиБ | те же возможности, больше объём и пропускная способность |
| Premium | 500 ГиБ | geo-репликация, private link, ключи шифрования клиента |

Образ можно собрать прямо в Azure, без локального Docker:

```console
$ az acr build --help
    az acr build : Queues a quick build, providing streaming logs for an Azure Container Registry.
```

ACR Tasks умеют и запускаться автоматически: по коммиту, по обновлению базового образа или по расписанию.

## Теги и digest

Локальный реестр показывает общее свойство всех реестров, включая ACR:

```console
$ docker tag alpine:3.20 127.0.0.1:5055/learn/app:v1
$ docker push 127.0.0.1:5055/learn/app:v1
v1 -> digest sha256:c64c687cbea9…

$ docker tag alpine:3.22 127.0.0.1:5055/learn/app:v1
$ docker push 127.0.0.1:5055/learn/app:v1
v1 -> digest sha256:9db293488671…
```

Из вывода `docker push` здесь оставлен только digest. Один и тот же тег `v1` теперь указывает на другое содержимое. Поэтому используйте уникальные теги (версия, хэш коммита) или ссылку по digest (`image@sha256:…`) — иначе «та же версия» может оказаться другим кодом.

## Где запускать

| | Container Instances | Container Apps | App Service | AKS |
|---|---|---|---|---|
| Что это | один «pod» по требованию | serverless-платформа для микросервисов и jobs | веб-хостинг | управляемый Kubernetes |
| Масштабирование | нет | по трафику и событиям, до нуля | по плану | средствами Kubernetes |
| Kubernetes API | нет | нет | нет | да |

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [02 · Идентичность и доступ](../../modules/02-identity-and-access/overview.ru.md)
- [03 · Вычисления](../../modules/03-compute/overview.ru.md)
- [Образы и registry в Docker](../../../docker/modules/02-images-and-registries/overview.ru.md)
- [Пробы и ресурсы в Kubernetes](../../../kubernetes/modules/11-probes-and-resources/overview.ru.md)
- [Публикация образа в CI](../../../cicd/recipes/docker-image-to-ghcr/overview.ru.md)

## Источники

- [Registry SKUs](https://learn.microsoft.com/en-us/azure/container-registry/container-registry-skus)
- [ACR Tasks](https://learn.microsoft.com/en-us/azure/container-registry/container-registry-tasks-overview)
- [Container Apps revisions](https://learn.microsoft.com/en-us/azure/container-apps/revisions)
- [Container options comparison](https://learn.microsoft.com/en-us/azure/container-apps/compare-options)
- [AKS core concepts](https://learn.microsoft.com/en-us/azure/aks/core-aks-concepts)
- [AKS workload identity](https://learn.microsoft.com/en-us/azure/aks/workload-identity-overview)
