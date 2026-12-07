---
title: "09 · Контейнеры в Azure"
lang: ru
track: cloud
kind: module
doc: overview
slug: 09-containers
part: 2
levels: [1, 2, 3, 4]
tags: [containers, container-registry, container-apps, aks, health-checks]
versions: "Azure Container Registry; Azure Container Apps; AKS; Docker; .NET 11"
status: draft
updated: 2026-12-04
---

# 09 · Контейнеры в Azure

🌐 **Русский** · [English](overview.en.md)

> Контейнеры в Azure: реестр образов (Container Registry) и несколько мест запуска — от одиночного контейнера до полноценного Kubernetes.

## Коротко

Предполагается, что вы знаете [Docker](../../../docker/modules/01-containers-and-docker/overview.ru.md). Здесь — что добавляет облако. Поведение тегов проверено на локальном реестре, сервисы Azure описаны по документации.

## Ключевые идеи

- Тег можно переназначить, digest — нет: деплойте по неизменяемой ссылке.
- Container Apps — контейнеры без управления Kubernetes.
- AKS — когда нужен сам Kubernetes и вы готовы его обслуживать.
- Liveness и readiness отвечают на разные вопросы.
- Под получает доступ к Azure через workload identity, а не секреты.

## Минимальный пример

```console
$ az acr build --registry learnacr --image shop/api:1.4.2 .
$ az containerapp update --name api --resource-group learn --image learnacr.azurecr.io/shop/api:1.4.2
```

## Когда использовать и когда нет

| Нужно | Сервис |
|---|---|
| HTTP-сервис или воркер без Kubernetes | Container Apps |
| Веб-приложение из одного контейнера | App Service |
| Разовый запуск контейнера | Container Instances |
| Kubernetes API, операторы, сложные топологии | AKS |
| Обработчик событий в контейнере | Functions или Container Apps jobs |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | реестр, где запускать контейнеры, сборка в облаке |
| [2. Продвинутая теория](advanced.ru.md) | ревизии и трафик, проверки здоровья, AKS и workload identity |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn cloud 09-containers level 5` |
| 6. Тесты | пока не создан — `/learn cloud 09-containers level 6` |

## Связанные материалы

- [02 · Идентичность и доступ](../../modules/02-identity-and-access/overview.ru.md)
- [03 · Вычисления](../../modules/03-compute/overview.ru.md)
- [Образы и registry в Docker](../../../docker/modules/02-images-and-registries/overview.ru.md)
- [Пробы и ресурсы в Kubernetes](../../../kubernetes/modules/11-probes-and-resources/overview.ru.md)
- [Публикация образа в CI](../../../cicd/recipes/docker-image-to-ghcr/overview.ru.md)
- [Облака: мультиоблако и миграция](../17-multicloud-and-migration/overview.ru.md)
