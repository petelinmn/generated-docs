---
title: "Развёртывание в Kubernetes"
lang: ru
track: cicd
kind: recipe
doc: overview
slug: deploy-to-kubernetes
part: 2
levels: [1, 2, 3, 4]
tags: [cicd, deployment, kubernetes, kustomize, rollback, github-actions]
versions: "Kubernetes 1.37 (kind 0.33.0), kubectl 1.36.1, actionlint 1.7.12"
status: draft
updated: 2026-12-07
---

# Развёртывание в Kubernetes

🌐 **Русский** · [English](overview.en.md)

> Конвейер выкатывает готовый образ в кластер, дожидается результата и возвращает прошлую версию при неудаче.

## Коротко

Минимум — `kubectl apply` и обязательный `rollout status`. Production-версия разделяет окружения через Kustomize, откатывается при провале и работает с узкими правами. Все команды `kubectl` выполнены в кластере kind (Kubernetes 1.37), образы `learn/web` заранее загружены в узел, тега `v3` намеренно нет. Workflow проверены actionlint, на GitHub не запускались.

## Ключевые идеи

- `apply` лишь записывает желаемое состояние; результат даёт `rollout status`.
- `maxUnavailable: 0` и readiness-проба сохраняют старую версию, пока новая не готова.
- Один набор манифестов, отличия окружений — в overlays.
- Откат в кластере не меняет git: его тоже нужно исправить.
- Конвейеру нужны права только на свой namespace.

## Минимальный пример

```bash
kubectl apply -k k8s/overlays/staging
kubectl -n staging rollout status deployment/web --timeout=120s
```

## Когда использовать и когда нет

| Ситуация | Решение |
|---|---|
| Несколько сервисов, один кластер | push из конвейера, этот рецепт |
| Много кластеров, аудит, drift | [GitOps](../../modules/13-gitops/overview.ru.md) |
| Сложная параметризация, чужие чарты | Helm |
| Постепенный трафик, canary | [стратегии развёртывания](../../modules/11-deployment-strategies/overview.ru.md) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | манифест, kubectl apply и rollout status |
| [2. Продвинутая теория](advanced.ru.md) | окружения через Kustomize, откат, проверки, права конвейера |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn cicd deploy-to-kubernetes level 5` |
| 6. Тесты | пока не создан — `/learn cicd deploy-to-kubernetes level 6` |

## Связанные материалы

- [11 · Стратегии развёртывания](../../modules/11-deployment-strategies/overview.ru.md)
- [13 · GitOps](../../modules/13-gitops/overview.ru.md)
- [06 · Секреты и окружения](../../modules/06-secrets-and-environments/overview.ru.md)
- [Deployment в Kubernetes](../../../kubernetes/modules/05-deployments/overview.ru.md)
- [Namespaces и RBAC](../../../kubernetes/modules/10-namespaces-and-rbac/overview.ru.md)
- [Образ в GHCR](../../recipes/docker-image-to-ghcr/overview.ru.md)
