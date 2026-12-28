---
title: "GitOps в конвейере"
lang: ru
track: cicd
kind: module
doc: overview
slug: 13-gitops
part: 3
levels: [1, 2, 3, 4]
tags: [cd,gitops,argocd,flux,kustomize,promotion,config-repository]
versions: "GitHub Actions, kustomize 5.8 (kubectl 1.36), Argo CD 3.6, Flux 2.10, actionlint 1.7.12"
status: draft
updated: 2026-12-28
---

# GitOps в конвейере

🌐 **Русский** · [English](overview.en.md)

> Как CI и GitOps делят работу: CI собирает образ и меняет одну строку в репозитории конфигурации, агент в кластере сам приводит кластер к этому состоянию.

## Коротко

**GitOps** — желаемое состояние системы хранится в Git, а агент в кластере (Argo CD, Flux) непрерывно применяет его. Для CI это значит: вместо `kubectl apply` из пайплайна — коммит с новым тегом образа в **репозиторий конфигурации**. Окружения — каталоги (kustomize overlays), продвижение — изменение тега в каталоге следующего окружения, откат — `git revert`. Сам Argo CD подробно разобран в [Kubernetes: GitOps](../../../kubernetes/modules/20-gitops/overview.ru.md); здесь — сторона конвейера.

## Ключевые идеи

- Pull вместо push: у CI нет доступа к кластеру, только к Git.
- Код и конфигурация — в разных репозиториях с разными правами.
- Окружения — каталоги на одной ветке, а не ветки.
- CI меняет тег образа; агент синхронизирует.
- Продвижение в production — PR с ревью.
- Неизменяемые теги (версия, SHA, дайджест), никогда `latest`.

## Минимальный пример

```yaml
# shop-config/overlays/staging/kustomization.yaml
apiVersion: kustomize.config.k8s.io/v1beta1
kind: Kustomization
namespace: shop-staging
resources:
- ../../base
images:
- name: ghcr.io/example/shop
  newTag: 1.4.2
```

CI после сборки меняет `newTag` и коммитит — Argo CD или Flux выкатывают.

## Когда нужно и когда нет

| Ситуация | Подход |
|---|---|
| Kubernetes, несколько окружений и кластеров | GitOps (Argo CD, Flux) |
| Аудит «кто, что и когда выкатил» обязателен | GitOps: история — это Git |
| Один сервер или PaaS без Kubernetes | push из CI проще |
| Выкладка чаще, чем можно ревьюить PR | GitOps с автоматическим обновлением тега в staging |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | pull против push, репозиторий конфигурации, окружения как overlays, CI обновляет тег |
| [2. Продвинутая теория](advanced.ru.md) | продвижение через PR, гонки пайплайнов, токены для чужого репозитория, Flux image automation и Argo CD Image Updater |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn cicd 13-gitops level 5` |
| 6. Тесты | пока не создан — `/learn cicd 13-gitops level 6` |

## Связанные материалы

- Argo CD подробно: [Kubernetes: GitOps](../../../kubernetes/modules/20-gitops/overview.ru.md), overlays: [Kubernetes: Kustomize](../../../kubernetes/modules/14-kustomize/overview.ru.md)
- Раньше: [11 · Стратегии развёртывания](../11-deployment-strategies/overview.ru.md), [08 · Контейнеры в CI](../08-containers-in-ci/overview.ru.md)
- Дальше: [14 · Безопасность конвейера](../14-pipeline-security/overview.ru.md)
- [Развёртывание в Kubernetes](../../recipes/deploy-to-kubernetes/overview.ru.md)
- [Облака: инфраструктура как код](../../../cloud/modules/10-infrastructure-as-code/overview.ru.md)
