---
title: "03 · Свои ресурсы: продвинутая теория"
lang: ru
track: kubernetes-operators
kind: module
doc: advanced
slug: 03-custom-resources
part: 1
tags: [kubernetes, crd, openapi-schema, cel, api-versioning]
versions: "Kubernetes 1.38"
status: draft
updated: 2026-12-30
---

# 03 · Свои ресурсы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~1,5 ч

## CEL, scale и столбцы

Правила на языке CEL (`x-kubernetes-validations`) проверяют то, что схема выразить не может.

```yaml
apiVersion: apiextensions.k8s.io/v1
kind: CustomResourceDefinition
metadata:
  name: brews.shop.example.com
spec:
  group: shop.example.com
  scope: Namespaced
  names:
    kind: Brew
    plural: brews
    singular: brew
  versions:
    - name: v1
      served: true
      storage: true
      subresources:
        status: {}
        scale:
          specReplicasPath: .spec.replicas
          statusReplicasPath: .status.replicas
      additionalPrinterColumns:
        - name: Tea
          type: string
          jsonPath: .spec.tea
        - name: Replicas
          type: integer
          jsonPath: .spec.replicas
      schema:
        openAPIV3Schema:
          type: object
          properties:
            spec:
              type: object
              required: [tea, replicas, maxReplicas]
              x-kubernetes-validations:
                - rule: "self.replicas <= self.maxReplicas"
                  message: "replicas must not exceed maxReplicas"
              properties:
                tea:
                  type: string
                  x-kubernetes-validations:
                    - rule: "self == oldSelf"
                      message: "tea is immutable"
                replicas:
                  type: integer
                maxReplicas:
                  type: integer
            status:
              type: object
              properties:
                replicas:
                  type: integer
```

```bash
kubectl delete crd brews.shop.example.com --ignore-not-found > /dev/null
kubectl apply -f crd2.yaml > /dev/null
kubectl wait --for=condition=Established crd/brews.shop.example.com > /dev/null
printf 'apiVersion: shop.example.com/v1\nkind: Brew\nmetadata:\n  name: morning\nspec:\n  tea: sencha\n  replicas: 2\n  maxReplicas: 3\n' | kubectl apply -f -
kubectl patch brew morning --type=merge -p '{"spec":{"replicas":5}}' 2>&1 | grep -o 'replicas must .*'
kubectl patch brew morning --type=merge -p '{"spec":{"tea":"assam"}}' 2>&1 | grep -o 'tea is immutable'
kubectl scale brew morning --replicas=3
kubectl get brew morning
```

```text
brew.shop.example.com/morning created
replicas must not exceed maxReplicas
tea is immutable
brew.shop.example.com/morning scaled
NAME      TEA      REPLICAS
morning   sencha   3
```

- Правило на объекте сравнивает поля между собой.
- `oldSelf` делает правило **переходным**: оно выполняется только при обновлении, поэтому поле становится неизменяемым.
- Подресурс `scale` позволяет `kubectl scale` и HorizontalPodAutoscaler.
- `additionalPrinterColumns` задаёт столбцы `kubectl get`.

## Версии

```yaml
apiVersion: apiextensions.k8s.io/v1
kind: CustomResourceDefinition
metadata:
  name: notes.shop.example.com
spec:
  group: shop.example.com
  scope: Namespaced
  names:
    kind: Note
    plural: notes
    singular: note
  versions:
    - name: v1alpha1
      served: true
      storage: false
      deprecated: true
      deprecationWarning: "shop.example.com/v1alpha1 Note is deprecated; use v1"
      schema:
        openAPIV3Schema:
          type: object
          properties:
            text: {type: string}
    - name: v1
      served: true
      storage: true
      schema:
        openAPIV3Schema:
          type: object
          properties:
            text: {type: string}
  conversion:
    strategy: None
```

```bash
kubectl delete crd notes.shop.example.com --ignore-not-found > /dev/null
kubectl apply -f crdv.yaml > /dev/null
kubectl wait --for=condition=Established crd/notes.shop.example.com > /dev/null
printf 'apiVersion: shop.example.com/v1alpha1\nkind: Note\nmetadata:\n  name: first\ntext: hello\n' | kubectl apply -f -
kubectl get notes.v1.shop.example.com first -o jsonpath='{.apiVersion} {.text}{"\n"}'
kubectl get crd notes.shop.example.com -o jsonpath='stored: {.status.storedVersions}{"\n"}'
```

```text
Warning: shop.example.com/v1alpha1 Note is deprecated; use v1
note.shop.example.com/first created
shop.example.com/v1 hello
stored: ["v1"]
```

- Объект, созданный как `v1alpha1`, читается как `v1`.
- Сохраняется только версия с `storage: true`.
- `strategy: None` меняет лишь `apiVersion`: годится, пока схемы совместимы. Иначе нужен conversion webhook.
- `deprecated` и `deprecationWarning` предупреждают клиентов.
- Версию удаляют из CRD только после того, как все объекты пересохранены и она убрана из `status.storedVersions`.

## Права

CRD даёт отдельный ресурс для RBAC: `teashops`, `teashops/status`, `teashops/scale`. Оператору нужны права на статус, пользователям — обычно нет.

## Типы Go

Оператор описывает ресурс структурами с тегами `json`. Обязательность и нулевое значение различают указателем.

```go
package main

import (
	"encoding/json"
	"fmt"
)

type BrewSpec struct {
	Tea      string `json:"tea"`
	Replicas int32  `json:"replicas"`
}

type Optional struct {
	Tea      string `json:"tea"`
	Replicas *int32 `json:"replicas,omitempty"`
}

func main() {
	plain, _ := json.Marshal(BrewSpec{Tea: "sencha"})
	fmt.Println(string(plain))
	unset, _ := json.Marshal(Optional{Tea: "sencha"})
	fmt.Println(string(unset))
	zero := int32(0)
	explicit, _ := json.Marshal(Optional{Tea: "sencha", Replicas: &zero})
	fmt.Println(string(explicit))
}
```

```text
{"tea":"sencha","replicas":0}
{"tea":"sencha"}
{"tea":"sencha","replicas":0}
```

Без указателя отсутствующее значение превращается в `0`, и сервер не применит свой `default`.

## Связанные материалы

- [API и цикл согласования](../01-api-and-controllers/overview.ru.md)
- [client-go](../02-client-go/overview.ru.md)
- [CRD и операторы](../../../kubernetes/modules/19-crd-and-operators/overview.ru.md)
- [Namespaces и RBAC](../../../kubernetes/modules/10-namespaces-and-rbac/overview.ru.md)

## Источники

- [Validation rules](https://kubernetes.io/docs/tasks/extend-kubernetes/custom-resources/custom-resource-definitions/#validation-rules)
- [Versions in CRDs](https://kubernetes.io/docs/tasks/extend-kubernetes/custom-resources/custom-resource-definition-versioning/)
- [CEL in Kubernetes](https://kubernetes.io/docs/reference/using-api/cel/)
