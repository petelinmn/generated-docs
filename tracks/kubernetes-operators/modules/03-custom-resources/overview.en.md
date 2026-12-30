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
updated: 2026-12-30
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

{{crd.yaml:code}}

{{shop.yaml:code}}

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

## Related materials

- [The API and the reconciliation loop](../01-api-and-controllers/overview.en.md)
- [client-go](../02-client-go/overview.en.md)
- [CRDs and operators](../../../kubernetes/modules/19-crd-and-operators/overview.en.md)
- [Namespaces and RBAC](../../../kubernetes/modules/10-namespaces-and-rbac/overview.en.md)
