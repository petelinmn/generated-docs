---
title: "03 · Custom resources: expert"
lang: en
track: kubernetes-operators
kind: module
doc: expert
slug: 03-custom-resources
part: 1
tags: [kubernetes, crd, openapi-schema, cel, api-versioning]
versions: "Kubernetes 1.38"
status: draft
updated: 2026-12-30
---

# 03 · Custom resources: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## Schema abilities

| Key | Effect |
|---|---|
| `required`, `enum`, `minimum`, `maxLength`, `pattern` | constraints |
| `default` | value when absent |
| `nullable` | allow `null` |
| `x-kubernetes-preserve-unknown-fields` | do not prune fields in this node |
| `x-kubernetes-int-or-string` | a number or a string |
| `x-kubernetes-list-type`, `x-kubernetes-list-map-keys` | how to merge lists on apply |
| `x-kubernetes-validations` | CEL rules |

## Pruning and strict validation

The server prunes fields not described in the structural schema. Separately, a write has a field validation mode (`fieldValidation`: `Strict`, `Warn`, `Ignore`), used by `kubectl --validate`. A client-go client is not strict by default: a typo in a manifest written by a program disappears.

## Version conversion

```mermaid
flowchart LR
  C1["client v1alpha1"] --> API["API server"]
  API <--> W["conversion webhook"]
  API --> E["etcd: storage version"]
```

Conversion must be reversible without loss: fields missing in the other version are kept, for example, in an annotation.

## Gotchas

- Deleting a CRD deletes all its objects.
- A new rule does not check already stored objects until they are changed; unchanged invalid fields may pass an update thanks to ratcheting.
- CEL rules are limited by computational cost: set `maxItems` and `maxLength` for lists and strings.
- `default` is applied when reading old objects too.
- Tightening a schema is an incompatible API change.

## Interview questions

<details>
<summary>What are a CRD and a CR?</summary>


A type description and an object of that type.


</details>

<details>
<summary>What is a structural schema?</summary>


A schema where every field has a type; it is needed for pruning and defaults.


</details>

<details>
<summary>What happens to an unknown field?</summary>


It is pruned or causes an error in strict mode.


</details>

<details>
<summary>Why a `status` subresource?</summary>


Different rights and independent updates.


</details>

<details>
<summary>How to make a field immutable?</summary>


The rule `self == oldSelf`.


</details>

<details>
<summary>What is the storage version?</summary>


The version objects are stored in etcd as.


</details>

<details>
<summary>When is a conversion webhook needed?</summary>


When version schemas differ structurally.


</details>

<details>
<summary>What is deleted together with a CRD?</summary>


All objects of that type.


</details>

<details>
<summary>CEL or a validating webhook?</summary>


CEL for rules within an object; a webhook for external data.


</details>

<details>
<summary>How to enable `kubectl scale`?</summary>


The `scale` subresource.


</details>

## Code review checklist

- The schema is complete: types, constraints, `required`.
- Defaults are set on the server.
- Version changes are compatible.
- Lists and strings are limited.
- Rights on `status` are separate from rights on the object.

## Related materials

- [The API and the reconciliation loop](../01-api-and-controllers/overview.en.md)
- [client-go](../02-client-go/overview.en.md)
- [CRDs and operators](../../../kubernetes/modules/19-crd-and-operators/overview.en.md)
- [Namespaces and RBAC](../../../kubernetes/modules/10-namespaces-and-rbac/overview.en.md)

## Sources

- [Field validation](https://kubernetes.io/docs/reference/using-api/api-concepts/#field-validation)
- [CRD validation ratcheting](https://kubernetes.io/docs/tasks/extend-kubernetes/custom-resources/custom-resource-definitions/#validation-ratcheting)
- [API change guidelines](https://github.com/kubernetes/community/blob/main/contributors/devel/sig-architecture/api_changes.md)
