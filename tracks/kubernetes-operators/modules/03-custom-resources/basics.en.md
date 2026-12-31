---
title: "03 · Custom resources: basics"
lang: en
track: kubernetes-operators
kind: module
doc: basics
slug: 03-custom-resources
part: 1
tags: [kubernetes, crd, openapi-schema, cel, api-versioning]
versions: "Kubernetes 1.38"
status: draft
updated: 2026-12-30
---

# 03 · Custom resources: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 01](../01-api-and-controllers/basics.en.md), [CRDs in the Kubernetes track](../../../kubernetes/modules/19-crd-and-operators/basics.en.md) · **Time:** ~1.5 h

## What this module is about

The "Tea Stall" operator needs its own type: a user should describe a shop with one object rather than a set of Deployments and Services. By the end of the module the reader can:

- describe a CRD with a schema;
- set defaults and constraints;
- enable `status`.

## Model: an application form

A CRD is a blank form: which boxes exist, which are mandatory, what may be written in them. A **custom resource** (CR) is a filled form. The reception (API server) does not accept one filled with errors, and the executor (controller) works only with accepted ones.

```mermaid
flowchart LR
  CRD["CRD: schema"] --> API["API server"]
  CR["TeaShop object"] -->|"validate, default"| API
  API --> E["etcd"]
  API --> C["operator"]
```

## Setup

The API server from [module 01](../01-api-and-controllers/basics.en.md) and `kubectl`. The outputs were obtained on Kubernetes 1.38.

## The first type

Save into `crd.yaml`:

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

And an object into `shop.yaml`:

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

Walkthrough:

- The CRD name is `<plural>.<group>`.
- `Established` means the server has started serving the new path.
- `replicas` and `tier` were not set: the server filled in the defaults.
- `shortNames` allow writing `ts`.

## Schema checks

```yaml
apiVersion: shop.example.com/v1
kind: TeaShop
metadata:
  name: bad
spec:
  replicas: 50
  tier: gold
```

```bash
kubectl apply -f bad.yaml
```

```text
The TeaShop "bad" is invalid: 
* spec.replicas: Invalid value: 50: spec.replicas in body should be less than or equal to 10
* spec.tier: Unsupported value: "gold": supported values: "free", "paid"
* spec.image: Required value
```

All three errors are returned at once and the object is not stored: the controller will not see invalid data.

## Unknown fields

```bash
printf 'apiVersion: shop.example.com/v1\nkind: TeaShop\nmetadata:\n  name: typo\nspec:\n  image: x\n  replica: 3\n' > typo.yaml
kubectl apply -f typo.yaml 2>&1 | grep -o 'unknown field "[^"]*"'
kubectl apply -f typo.yaml --validate=ignore
kubectl get ts typo -o jsonpath='{.spec}{"\n"}'
```

```text
unknown field "spec.replica"
teashop.shop.example.com/typo created
{"image":"x","replicas":2,"tier":"free"}
```

The typo `replica` was noticed by the `kubectl` client-side validation; with it turned off the server silently **prunes** the field, and the default remains.

## Status

```bash
kubectl patch ts main --type=merge -p '{"status":{"ready":2}}'
kubectl get ts main -o jsonpath='status={.status}{"\n"}'
kubectl patch ts main --type=merge --subresource=status -p '{"status":{"ready":2}}'
kubectl get ts main -o jsonpath='status={.status} generation={.metadata.generation}{"\n"}'
```

```text
teashop.shop.example.com/main patched (no change)
status=
teashop.shop.example.com/main patched
status={"ready":2} generation=1
```

With the `status` subresource enabled, an ordinary change of the status is ignored; it is written separately, and `generation` does not grow.

## When to use

**A CRD fits** when an object describes a desired state and a controller watches it.

**It does not fit** as a database: object size is limited, and the load falls on etcd.

| Way | Validation | Rights and watch |
|---|---|---|
| ConfigMap | none | common to all ConfigMaps |
| CRD | a schema on the server | a separate type |
| Aggregated API | arbitrary, your own server | own type and storage |

## Try it yourself

<details>
<summary>Remove `required: [spec]` and create an object without `spec`. What is stored?</summary>


An object without `spec`: defaults inside a missing object are not applied until `spec` itself has `default: {}`.


</details>

<details>
<summary>What does `kubectl explain teashop.spec` return?</summary>


The field descriptions from the schema: the server publishes it in OpenAPI.


</details>

## Beginner mistakes

- ❌ A type without constraints → ✅ `required`, `enum`, `minimum`.
- ❌ Writing status with an ordinary update → ✅ the subresource.
- ❌ Expecting an error for a typo always → ✅ remember pruning.
- ❌ Creating a CR right after the CRD → ✅ wait for `Established`.

## Summary

- A CRD creates a new type in the API.
- The schema validates and completes objects.
- Unknown fields are pruned.
- `status` is separate.

**Next:** writing a controller for your own type by hand takes long. Kubebuilder creates a project, the CRD from Go types and a skeleton — [module 04](../04-first-operator/overview.en.md).

## Related materials

- [The API and the reconciliation loop](../01-api-and-controllers/overview.en.md)
- [client-go](../02-client-go/overview.en.md)
- [CRDs and operators](../../../kubernetes/modules/19-crd-and-operators/overview.en.md)
- [Namespaces and RBAC](../../../kubernetes/modules/10-namespaces-and-rbac/overview.en.md)

## Sources

- [Extend the Kubernetes API with CRDs](https://kubernetes.io/docs/tasks/extend-kubernetes/custom-resources/custom-resource-definitions/)
- [Custom resources](https://kubernetes.io/docs/concepts/extend-kubernetes/api-extension/custom-resources/)
- [Structural schemas](https://kubernetes.io/docs/tasks/extend-kubernetes/custom-resources/custom-resource-definitions/#specifying-a-structural-schema)
