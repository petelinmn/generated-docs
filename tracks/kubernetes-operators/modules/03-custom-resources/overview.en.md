---
title: "03 · Custom resources"
lang: en
track: kubernetes-operators
kind: module
doc: overview
slug: 03-custom-resources
part: 1
levels: [1, 2, 3, 4]
tags: [kubernetes, crd, openapi-schema, cel, api-versioning]
versions: "Kubernetes 1.38"
status: draft
updated: 2027-01-02
---

# 03 · Custom resources

🌐 [Русский](overview.ru.md) · **English**

> A CustomResourceDefinition (CRD) adds a new type to the Kubernetes API. The schema in a CRD checks objects on the server before a controller ever sees them.

## In short

The module covers the CRD description, the structural schema, defaults, subresources, CEL rules and versions.

## Key ideas

- A CRD registers a type; a CR is an object of that type.
- The schema is mandatory, unknown fields are pruned.
- The API server performs validation and defaulting.
- `status` is enabled as a subresource.
- One version is stored, several can be served.

## Minimal example

```yaml
apiVersion: apiextensions.k8s.io/v1
kind: CustomResourceDefinition
metadata:
  name: teashops.shop.example.com
spec:
  group: shop.example.com
  scope: Namespaced
  names:
    kind: TeaShop
    plural: teashops
    singular: teashop
    shortNames: [ts]
  versions:
    - name: v1
      served: true
      storage: true
      subresources:
        status: {}
      schema:
        openAPIV3Schema:
          type: object
          required: [spec]
          properties:
            spec:
              type: object
              required: [image]
              properties:
                image:
                  type: string
                replicas:
                  type: integer
                  minimum: 0
                  maximum: 10
                  default: 2
                tier:
                  type: string
                  enum: [free, paid]
                  default: free
            status:
              type: object
              properties:
                ready:
                  type: integer
```

```yaml
apiVersion: shop.example.com/v1
kind: TeaShop
metadata:
  name: main
spec:
  image: tea-shop:1.0
```

```bash
kubectl delete crd teashops.shop.example.com --ignore-not-found > /dev/null
kubectl apply -f crd.yaml
kubectl wait --for=condition=Established crd/teashops.shop.example.com
kubectl apply -f shop.yaml
kubectl get ts main -o jsonpath='{.spec}{"\n"}'
```

```text
customresourcedefinition.apiextensions.k8s.io/teashops.shop.example.com created
customresourcedefinition.apiextensions.k8s.io/teashops.shop.example.com condition met
teashop.shop.example.com/main created
{"image":"tea-shop:1.0","replicas":2,"tier":"free"}
```

## When to use it and when not

| Task | Tool |
|---|---|
| A desired state carried out by a controller | a CRD |
| Simple application settings | ConfigMap |
| Large volumes of data, frequent writes | a database, not the Kubernetes API |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | CRD, schema, defaults, `status` |
| [2. Advanced](advanced.en.md) | CEL rules, immutable fields, `scale`, columns, versions |
| [3. Expert](expert.en.md) | pruning, version conversion, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn kubernetes-operators 03-custom-resources level 5` |
| 6. Tests | not created yet — `/learn kubernetes-operators 03-custom-resources level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [The API and the reconciliation loop](../01-api-and-controllers/overview.en.md)
- [client-go](../02-client-go/overview.en.md)
- [CRDs and operators](../../../kubernetes/modules/19-crd-and-operators/overview.en.md)
- [Namespaces and RBAC](../../../kubernetes/modules/10-namespaces-and-rbac/overview.en.md)
- [10 · Webhooks and API versions (Kubernetes operators)](../10-webhooks/overview.en.md)
