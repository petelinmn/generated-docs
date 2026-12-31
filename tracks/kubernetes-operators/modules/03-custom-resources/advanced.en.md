---
title: "03 · Custom resources: advanced"
lang: en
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

# 03 · Custom resources: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~1.5 h

## CEL, scale and columns

Rules in the CEL language (`x-kubernetes-validations`) check what the schema cannot express.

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

- A rule on an object compares fields with each other.
- `oldSelf` makes a rule a **transition** rule: it runs only on update, so the field becomes immutable.
- The `scale` subresource enables `kubectl scale` and the HorizontalPodAutoscaler.
- `additionalPrinterColumns` sets the columns of `kubectl get`.

## Versions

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

- An object created as `v1alpha1` is read as `v1`.
- Only the version with `storage: true` is stored.
- `strategy: None` changes only `apiVersion`: fine while the schemas are compatible. Otherwise a conversion webhook is needed.
- `deprecated` and `deprecationWarning` warn clients.
- A version is removed from a CRD only after all objects are re-saved and it is removed from `status.storedVersions`.

## Rights

A CRD gives a separate resource for RBAC: `teashops`, `teashops/status`, `teashops/scale`. The operator needs rights on the status, users usually do not.

## Go types

An operator describes a resource with structs with `json` tags. Being mandatory and a zero value are told apart with a pointer.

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

Without a pointer an absent value turns into `0`, and the server will not apply its `default`.

## Related materials

- [The API and the reconciliation loop](../01-api-and-controllers/overview.en.md)
- [client-go](../02-client-go/overview.en.md)
- [CRDs and operators](../../../kubernetes/modules/19-crd-and-operators/overview.en.md)
- [Namespaces and RBAC](../../../kubernetes/modules/10-namespaces-and-rbac/overview.en.md)

## Sources

- [Validation rules](https://kubernetes.io/docs/tasks/extend-kubernetes/custom-resources/custom-resource-definitions/#validation-rules)
- [Versions in CRDs](https://kubernetes.io/docs/tasks/extend-kubernetes/custom-resources/custom-resource-definition-versioning/)
- [CEL in Kubernetes](https://kubernetes.io/docs/reference/using-api/cel/)
