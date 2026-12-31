---
title: "12 · Поставка и обновление: продвинутая теория"
lang: ru
track: kubernetes-operators
kind: module
doc: advanced
slug: 12-delivery
part: 3
tags: [kubernetes, operator, helm, kustomize, crd-versioning, release]
versions: "Go 1.27, Kubebuilder 4.16, Helm 4.3, Kubernetes 1.38"
status: draft
updated: 2026-12-31
---

# 12 · Поставка и обновление: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~40 мин

## Какие изменения схемы безопасны

| Изменение | В той же версии |
|---|---|
| новое необязательное поле | можно |
| новое поле с `default` | можно; старые объекты получат значение при чтении |
| ослабить ограничение | можно |
| новое обязательное поле | нельзя |
| ужесточить ограничение | осторожно, см. ниже |
| переименовать поле, сменить тип | нельзя: нужна новая версия |

Что бывает, если добавить обязательное поле `price`, когда объекты уже есть:

```bash
kubectl patch crd menus.shop.example.com --type=json -p '[{"op":"add","path":"/spec/versions/0/schema/openAPIV3Schema/properties/spec/required","value":["price"]},{"op":"add","path":"/spec/versions/0/schema/openAPIV3Schema/properties/spec/properties/price","value":{"type":"integer"}}]'
sleep 2
kubectl label menus.v2.shop.example.com summer season=summer || true
kubectl patch menus.v2.shop.example.com summer --type=merge -p '{"spec":{"tea":"gyokuro"}}' || true
```

```text
customresourcedefinition.apiextensions.k8s.io/menus.shop.example.com patched
menu.shop.example.com/summer labeled
The Menu "summer" is invalid: spec.price: Required value
```

Метку добавить удалось: сервер прощает нарушения в неизменённых частях объекта (validation ratcheting). Но первое же изменение `spec` отклонено, хотя пользователь правил только сорт чая. Для него обновление оператора выглядит как поломка.

## Проверка обновления

До выпуска прогоните в отдельном кластере:

1. установить прошлую версию и создать объекты с граничными значениями;
2. обновить CRD и оператор;
3. убедиться, что дочерние объекты не пересозданы: `uid` и число перезапусков Pod прежние;
4. откатить оператор и проверить, что старая версия работает с новым CRD.

Шаг 3 ловит самую дорогую ошибку: новая версия иначе заполняет шаблон Pod, и при обновлении разом перезапускаются все магазины. Такие изменения раскатывайте постепенно или только при смене `spec`.

## Совместимость

| Что указать | Где |
|---|---|
| поддерживаемые версии Kubernetes | README и `kubeVersion` в `Chart.yaml` |
| с какой версии можно обновляться | заметки к выпуску |
| устаревшие версии API | `+kubebuilder:deprecatedversion:warning="…"`: `kubectl` покажет предупреждение |

## Доверие к образу

- Ссылка по отпечатку `image@sha256:…` не изменится, даже если тег перепишут.
- Подпись и список компонентов: `cosign sign`, SBOM; проверка [Trivy](../../../kubernetes/tools/trivy/overview.ru.md) в CI.
- Сборка для `amd64` и `arm64`: `make docker-buildx`.

## Связанные материалы

- [Вебхуки и версии API](../10-webhooks/overview.ru.md)
- [Права и безопасность](../08-rbac-and-security/overview.ru.md)
- [Helm](../../../kubernetes/modules/13-helm/overview.ru.md)
- [Kustomize](../../../kubernetes/modules/14-kustomize/overview.ru.md)
- [GitOps](../../../kubernetes/modules/20-gitops/overview.ru.md)

## Источники

- [CRD validation ratcheting](https://kubernetes.io/docs/tasks/extend-kubernetes/custom-resources/custom-resource-definitions/#validation-ratcheting)
- [API changes](https://github.com/kubernetes/community/blob/master/contributors/devel/sig-architecture/api_changes.md)
- [Helm plugin of Kubebuilder](https://book.kubebuilder.io/plugins/available/helm-v2-alpha.html)
