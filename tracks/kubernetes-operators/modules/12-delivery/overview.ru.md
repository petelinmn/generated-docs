---
title: "12 · Поставка и обновление"
lang: ru
track: kubernetes-operators
kind: module
doc: overview
slug: 12-delivery
part: 3
levels: [1, 2, 3, 4]
tags: [kubernetes, operator, helm, kustomize, crd-versioning, release]
versions: "Go 1.27, Kubebuilder 4.16, Helm 4.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 12 · Поставка и обновление

🌐 **Русский** · [English](overview.en.md)

> Поставка оператора — это образ, манифесты с правами и CRD. Труднее всего обновлять CRD: по ним уже созданы чужие объекты.

## Коротко

Модуль разбирает сборку образа, манифесты через kustomize, чарт Helm и безопасное обновление CRD.

## Ключевые идеи

- Образ содержит один статический файл и ничего лишнего.
- `dist/install.yaml` — установка одной командой, чарт — установка с настройками.
- CRD обновляют раньше оператора.
- Удаление CRD удаляет все его объекты.
- Старую версию убирают из CRD только после перезаписи объектов.

## Минимальный пример

```bash
cd config/manager && kustomize edit set image controller=registry.example.com/teashop-operator:1.0.0 && cd ../..
kustomize build config/default > dist/install.yaml
grep '^kind:' dist/install.yaml | sort | uniq -c
grep 'teashop-operator' dist/install.yaml
```

```text
      6 kind: ClusterRole
      2 kind: ClusterRoleBinding
      1 kind: CustomResourceDefinition
      1 kind: Deployment
      1 kind: Namespace
      1 kind: Role
      1 kind: RoleBinding
      1 kind: Service
      1 kind: ServiceAccount
        image: registry.example.com/teashop-operator:1.0.0
```

## Когда использовать и когда нет

| Способ | Когда |
|---|---|
| один файл манифестов | внутренний оператор, GitOps |
| чарт Helm | много установок с разными настройками |
| OLM | каталог операторов, OpenShift |
| `make deploy` | только разработка |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | образ, файл установки, чарт, обновление CRD |
| [2. Продвинутая теория](advanced.ru.md) | безопасные изменения схемы, проверка обновления |
| [3. Экспертная теория](expert.ru.md) | Helm и CRD, поля версий, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn kubernetes-operators 12-delivery level 5` |
| 6. Тесты | пока не создан — `/learn kubernetes-operators 12-delivery level 6` |

## Связанные материалы

- [Вебхуки и версии API](../10-webhooks/overview.ru.md)
- [Права и безопасность](../08-rbac-and-security/overview.ru.md)
- [Helm](../../../kubernetes/modules/13-helm/overview.ru.md)
- [Kustomize](../../../kubernetes/modules/14-kustomize/overview.ru.md)
- [GitOps](../../../kubernetes/modules/20-gitops/overview.ru.md)
